
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using BergeBulk.Shared.Helpers.Responses;
using BergeBulk.Modules.Auth.Application.Interfaces;
using Microsoft.Extensions.Logging;
using BergeBulk.Modules.Auth.Application.DTOs;

namespace BergeBulk.Modules.Auth.API.Controllers
{
    [ApiController]
    [Route("auth/microsoft")]
    public class MicrosoftAuthController : ControllerBase
    {
        private readonly IMicrosoftAuthService _authService;
        private readonly ILogger<MicrosoftAuthController> _logger;

        public MicrosoftAuthController(IMicrosoftAuthService authService, ILogger<MicrosoftAuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpGet("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var logoutUrl = _authService.GenerateLogoutUrl();
                var response = ApiResponse<string>.Success(logoutUrl, "Logout URL generated successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting Microsoft Logout URL.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to generate logout URL");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            try
            {
                var authUrl = _authService.GenerateAuthUrl();
                var response = ApiResponse<string>.Success(authUrl, "Auth URL generated successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting Microsoft Auth URL.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to generate auth URL");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string state)
        {
            try
            {
                var data = await _authService.HandleMicrosoftCallbackAsync(code);
                return Ok(ApiResponse<MicrosoftCallbackDto>.Success(data, "Successfully logged in via Microsoft"));
            }
            catch (MsalException ex)
            {
                _logger.LogError(ex, "Error handling callback Microsoft");
                return BadRequest(ApiResponse<string>.Fail(null, ex.Message));
            }
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        {
            try
            {
                MicrosoftRefreshTokenDto data = await _authService.RefreshTokenFromCookie(refreshToken);
                return Ok(ApiResponse<MicrosoftRefreshTokenDto>.Success(data, "Successfully refresh token"));
            }
            catch (MsalException ex)
            {
                _logger.LogError(ex, "Error handling refresh token Microsoft");
                return BadRequest(ApiResponse<string>.Fail(null, ex.Message));
            }
        }
    }
}
