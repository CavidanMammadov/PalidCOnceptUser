using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.DTOs.Auth;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("send-otp")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpDTO dto)
    {
        var response = await _authService.SendOtpAsync(dto);
        return Ok(response);
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDTO dto)
    {
        var response = await _authService.VerifyOtpAsync(dto);
        return Ok(response);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] string token)
    {
        var response = await _authService.SignInWithRefreshTokenAsync(token);
        return Ok(response);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var response = await _authService.LogoutAsync();
        return Ok(response);
    }
}