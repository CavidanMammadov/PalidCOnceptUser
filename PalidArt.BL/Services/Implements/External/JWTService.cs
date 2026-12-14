using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PalidArt.BL.DTOs.TokenDTO;
using PalidArt.BL.Services.Abstracts.External;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PalidArt.BL.Services.Implements.External;
public class JWTService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly TokenOptionDTO _tokenOptions;
    private readonly DateTime _expiresAt;
    public JWTService(IConfiguration configuration)
    {
        _configuration = configuration;
        _tokenOptions = _configuration.GetSection("TokenOptions").Get<TokenOptionDTO>() ?? new();
        _expiresAt = DateTime.UtcNow.AddDays(_tokenOptions.TokenExpiration);
    }

    public AccessTokenDTO CreateToken(List<Claim> claims)
    {
        JwtHeader jwtHeader = CreateJwtHeader();
        JwtPayload jwtPayload = CreateJwtPayload(claims);
        JwtSecurityToken jwtToken = new(jwtHeader, jwtPayload);

        return CreateAccessToken(jwtToken);

    }

    private AccessTokenDTO CreateAccessToken(JwtSecurityToken jwtToken)
    {
        JwtSecurityTokenHandler jwtSecurityTokenHandler = new();

        return new()
        {
            Token = jwtSecurityTokenHandler.WriteToken(jwtToken),
            ExpiredAt = _expiresAt,
            RefreshToken = GenerateRefreshToken(),
            RefreshTokenExpiredAt = _expiresAt.AddDays(_tokenOptions.TokenExpiration * 7)
        };

    }

    private JwtPayload CreateJwtPayload(List<Claim> claims)
    {
        return new(
            issuer: _tokenOptions.Issuer,
            audience: _tokenOptions.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: _expiresAt
            );
    }


    private JwtHeader CreateJwtHeader()
    {
        SecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenOptions.SecurityKey));
        SigningCredentials credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        return new JwtHeader(credentials);
    }


    private string GenerateRefreshToken()
    {
        return Guid.NewGuid().ToString();
    }
}