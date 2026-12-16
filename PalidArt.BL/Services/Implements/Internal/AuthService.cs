using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PalidArt.BL.Common.Helpers;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Auth;
using PalidArt.BL.Exceptions.Common;
using PalidArt.BL.Extensions;
using PalidArt.BL.Services.Abstracts.External;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.Core.Entities.Identity;
using PalidArt.DAL.Context;
using System.Security.Cryptography;
using System.Text;

namespace PalidArt.BL.Services.Implements.Internal;

public class AuthService : IAuthService
{
    private readonly PalidArtDbContext _context;
    private readonly DbSet<User> _users;
    private readonly DbSet<UserOtp> _userOtps;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISmsService _smsService;
    private readonly IBasketService _basketService;

    public AuthService(
        PalidArtDbContext context,
        ISmsService smsService,
        IBasketService basketService,
        ITokenService tokenService,
        IEmailService emailService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _users = _context.Set<User>();
        _userOtps = _context.Set<UserOtp>();
        _tokenService = tokenService;
        _emailService = emailService;
        _smsService = smsService;
        _basketService = basketService;
        _currentUserService = currentUserService;
    }

    #region SendOtp
    public async Task<Response<string>> SendOtpAsync(SendOtpDTO sendOtpDTO)
    {
        if (string.IsNullOrWhiteSpace(sendOtpDTO.Identifier))
            throw new InvalidUserCredentialsException("Daxil edilən məlumatlar yanlışdır.");

        string identifier = NormalizeIdentifier(sendOtpDTO.Identifier);
        bool isEmail = identifier.Contains('@');
        var now = DateTime.UtcNow;

        // 1. Cooldown yoxlanışı (60 saniyə)
        var latestOtp = await _userOtps
            .Where(o => isEmail ? o.Email == identifier : o.PhoneNumber == identifier)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (latestOtp is not null && now - latestOtp.CreatedAt < TimeSpan.FromSeconds(60))
        {
            var remainingSeconds = 60 - (int)(now - latestOtp.CreatedAt).TotalSeconds;
            throw new TooManyRequestsException($"Zəhmət olmasa yeni kod üçün {remainingSeconds} saniyə gözləyin.");
        }

        // 2. Əvvəlki aktiv OTP-ləri ləğv et
        var activeOtps = await _userOtps
            .Where(o => (isEmail ? o.Email == identifier : o.PhoneNumber == identifier) && !o.IsUsed && o.ExpireAt > now)
            .ToListAsync();

        foreach (var activeOtp in activeOtps)
        {
            activeOtp.IsUsed = true;
        }

        // 3. 6 rəqəmli OTP yaradılması
        var plainCode = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString();
        var otp = new UserOtp
        {
            Email = isEmail ? identifier : null,
            PhoneNumber = !isEmail ? identifier : null,
            Code = ComputeCodeHash(plainCode),
            ExpireAt = now.AddMinutes(5),
            IsUsed = false,
            CreatedAt = now,
            AttemptCount = 0
        };

        await _userOtps.AddAsync(otp);

        int rows = await _context.SaveChangesAsync();
        if (rows == 0)
            throw new NoOperationExecutedException(ExceptionMessages.NoOperationExecuted("OTP", "Göndər"));

        // 4. Send Message (Email vs SMS)
        try
        {
            if (isEmail)
            {
                await _emailService.SendAsync(
                    identifier,
                    "PalidArt - Təsdiq Kodunuz",
                    $"<p>PalidArt hesabınıza daxil olmaq üçün təsdiq kodunuz: <strong>{plainCode}</strong>.</p><p>Bu kod 5 dəqiqə ərzində etibarlıdır.</p>");
            }
            else
            {
                // SMS Provider integreded
                await _smsService.SendSmsAsync(identifier, $"PalidArt təsdiq kodunuz: {plainCode}");


            }
        }
        catch
        {
            otp.IsUsed = true;
            await _context.SaveChangesAsync();
            throw;
        }

        // Kod yalnız email/SMS ilə gedir, API cavabında qaytarılmır
        return Response<string>.GetSuccessResponse(null, "Təsdiq kodu uğurla göndərildi.");
    }
    #endregion

    #region VerifyOtp & SignIn
    public async Task<Response<SignInResponseDTO>> VerifyOtpAsync(VerifyOtpDTO verifyOtpDTO)
    {
        if (string.IsNullOrWhiteSpace(verifyOtpDTO.Identifier) || string.IsNullOrWhiteSpace(verifyOtpDTO.Code))
            throw new InvalidUserCredentialsException("Daxil edilən məlumatlar yanlışdır.");

        string identifier = NormalizeIdentifier(verifyOtpDTO.Identifier);
        bool isEmail = identifier.Contains('@');
        var now = DateTime.UtcNow;

        // 1. Ən son aktiv OTP-ni tap
        var otp = await _userOtps
            .Where(o => (isEmail ? o.Email == identifier : o.PhoneNumber == identifier) && !o.IsUsed)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otp is null || otp.ExpireAt <= now)
        {
            if (otp is not null)
            {
                otp.IsUsed = true;
                await _context.SaveChangesAsync();
            }

            throw new InvalidUserCredentialsException("Təsdiq kodu yanlışdır və ya vaxtı bitib.");
        }

        // 2. Cəhd sayı yoxlanışı
        if (otp.AttemptCount >= 5)
        {
            otp.IsUsed = true;
            await _context.SaveChangesAsync();
            throw new TooManyRequestsException("Maksimum cəhd sayı aşıldı. Zəhmət olmasa yeni kod tələb edin.");
        }

        // 3. Hash müqayisəsi
        var suppliedHash = ComputeCodeHash(verifyOtpDTO.Code);
        if (!CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(otp.Code),
                Convert.FromHexString(suppliedHash)))
        {
            otp.AttemptCount++;
            if (otp.AttemptCount >= 5)
                otp.IsUsed = true;

            await _context.SaveChangesAsync();
            throw new InvalidUserCredentialsException("Təsdiq kodu yanlışdır.");
        }

        otp.IsUsed = true;

        // 4. User varmi? Yoxdursa avtomatik yarat
        var user = await _users.FirstOrDefaultAsync(u =>
            isEmail ? u.Email == identifier : u.PhoneNumber == identifier);

        if (user is null)
        {
            var defaultName = isEmail ? identifier.Split('@')[0] : identifier;
            user = new User
            {
                Email = isEmail ? identifier : null,
                PhoneNumber = !isEmail ? identifier : null,
                UserName = defaultName,
                FullName = defaultName,
                IsDeleted = false,
                CreatedBy = "System",
                CreatedAt = now
            };

            await _users.AddAsync(user);
        }

        if (user.IsDeleted)
            throw new UserIsNotActiveException("İstifadəçi deaktivdir.");

        #region AccessToken Generation
        var claims = user.GetUserClaims();
        var accessToken = _tokenService.CreateToken(claims);
        user.RefreshToken = accessToken.RefreshToken;
        user.RefreshTokenExpiredAt = accessToken.RefreshTokenExpiredAt;
        #endregion

        int rows = await _context.SaveChangesAsync();
        if (rows == 0)
            throw new NoOperationExecutedException(ExceptionMessages.NoOperationExecuted("İstifadəçi", "Daxil ol"));

        if (!string.IsNullOrEmpty(verifyOtpDTO.GuestId))
        {
            // _basketService DI (Dependency Injection) vasitəsilə konstruktora daxil edilməlidir
            await _basketService.MergeBasketsAsync(user.Id.ToString(), verifyOtpDTO.GuestId);
        }
        var signInResponseDTO = new SignInResponseDTO
        {
            Name = user.FullName ?? user.UserName ?? identifier,
            AccessToken = accessToken.Token,
            AccessTokenExpireAt = accessToken.ExpiredAt,
            RefreshToken = accessToken.RefreshToken
        };

        return Response<SignInResponseDTO>.GetSuccessResponse(signInResponseDTO, "İstifadəçi uğurla sistemə daxil oldu.");
    }
    #endregion

    #region RefreshToken
    public async Task<Response<SignInResponseDTO>> SignInWithRefreshTokenAsync(string token)
    {
        var user = await _users.FirstOrDefaultAsync(u =>
            u.RefreshToken == token && u.RefreshTokenExpiredAt > DateTime.UtcNow);

        if (user is null)
            throw new InvalidUserCredentialsException("Token yanlışdır və ya vaxtı bitib.");

        if (user.IsDeleted)
            throw new UserIsNotActiveException("İstifadəçi deaktivdir.");

        #region AccessToken Generation
        var claims = user.GetUserClaims();
        var accessToken = _tokenService.CreateToken(claims);
        user.RefreshToken = accessToken.RefreshToken;
        user.RefreshTokenExpiredAt = accessToken.RefreshTokenExpiredAt;
        #endregion

        int rows = await _context.SaveChangesAsync();
        if (rows == 0)
            throw new NoOperationExecutedException(ExceptionMessages.NoOperationExecuted("İstifadəçi", "Token ilə daxil ol"));

        var signInResponse = new SignInResponseDTO
        {
            Name = user.FullName ?? user.UserName ?? "Customer",
            AccessToken = accessToken.Token,
            AccessTokenExpireAt = accessToken.ExpiredAt,
            RefreshToken = accessToken.RefreshToken,
        };

        return Response<SignInResponseDTO>.GetSuccessResponse(signInResponse, "İstifadəçi uğurla sistemə daxil oldu.");
    }
    #endregion

    #region Logout
    public async Task<Response<NoContent>> LogoutAsync()
    {
        var subIdStr = _currentUserService.UserId;

        if (string.IsNullOrEmpty(subIdStr) || !Guid.TryParse(subIdStr, out var subId))
            throw new NotFoundException("İstifadəçi sessiyası tapılmadı.");

        var user = await _users.FirstOrDefaultAsync(u => u.Id == subId);
        if (user is null)
            throw new NotFoundException("İstifadəçi tapılmadı.");

        user.RefreshToken = null;
        user.RefreshTokenExpiredAt = null;

        int rows = await _context.SaveChangesAsync();
        if (rows == 0)
            throw new NoOperationExecutedException(ExceptionMessages.NoOperationExecuted("İstifadəçi", "Sistemdən çıxış"));

        return Response<NoContent>.GetSuccessResponse(default, "İstifadəçi uğurla sistemdən çıxış etdi.");
    }
    #endregion

    #region Helpers
    private static string NormalizeIdentifier(string input) => input.Trim().ToLowerInvariant();

    private static string ComputeCodeHash(string code)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
    }
    #endregion
}