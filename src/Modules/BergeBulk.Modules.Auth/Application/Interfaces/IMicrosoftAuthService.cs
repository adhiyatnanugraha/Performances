using BergeBulk.Modules.Auth.Application.DTOs;

namespace BergeBulk.Modules.Auth.Application.Interfaces
{
    public interface IMicrosoftAuthService
    {
        string GenerateAuthUrl();
        string GenerateLogoutUrl();
        Task<MicrosoftCallbackDto> HandleMicrosoftCallbackAsync(string code);
        Task<MicrosoftRefreshTokenDto> RefreshTokenFromCookie(string refreshToken);
    }
}
