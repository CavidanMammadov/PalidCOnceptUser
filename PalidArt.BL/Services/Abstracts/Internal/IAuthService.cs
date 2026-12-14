using Microsoft.AspNetCore.Http.HttpResults;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Auth;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface IAuthService
{
    Task<Response<string>> SendOtpAsync(SendOtpDTO sendOtpDTO);
    Task<Response<SignInResponseDTO>> VerifyOtpAsync(VerifyOtpDTO verifyOtpDTO);
    Task<Response<SignInResponseDTO>> SignInWithRefreshTokenAsync(string token);
    Task<Response<NoContent>> LogoutAsync();
}