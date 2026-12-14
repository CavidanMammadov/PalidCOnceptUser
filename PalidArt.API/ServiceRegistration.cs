using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace PalidArt.API;

public static class ServiceRegistration
{
    public static IServiceCollection AddJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var securityKey = configuration.GetValue<string>("TokenOptions:SecurityKey");
        var issuer = configuration.GetValue<string>("TokenOptions:Issuer");
        var audience = configuration.GetValue<string>("TokenOptions:Audience");

        if (string.IsNullOrWhiteSpace(securityKey))
            throw new InvalidOperationException("TokenOptions:SecurityKey tapılmadı.");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey)),
                ClockSkew = TimeSpan.Zero 
            };
        });

        return services;
    }
}