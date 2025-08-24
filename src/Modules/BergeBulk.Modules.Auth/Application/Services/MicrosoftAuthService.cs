using BergeBulk.Modules.Auth.Application.DTOs;
using BergeBulk.Modules.Auth.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text.Json;

namespace BergeBulk.Modules.Auth.Application.Services
{
    public class MicrosoftAuthService : IMicrosoftAuthService
    {

        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<MicrosoftAuthService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MicrosoftAuthService(IConfiguration configuration, ILogger<MicrosoftAuthService> logger, IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public string GenerateAuthUrl()
        {
            try
            {
                var tenantId = _configuration["Authentication:Microsoft:TenantId"];
                var clientId = _configuration["Authentication:Microsoft:ClientId"];
                var redirectUri = _configuration["Authentication:Microsoft:RedirectUriFe"];
                var scopes = $"User.ReadBasic.All offline_access";

                var authUrl = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/authorize?" +
                              $"client_id={clientId}&response_type=code&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                              $"&response_mode=query&scope={Uri.EscapeDataString(scopes)}&state=12345";

                return authUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate Microsoft Auth URL.");
                throw new ApplicationException("Failed to generate Microsoft Auth URL", ex);
            }
        }

        public async Task<MicrosoftCallbackDto> HandleMicrosoftCallbackAsync(string code)
        {
            var tenantId = _configuration["Authentication:Microsoft:TenantId"];
            var clientId = _configuration["Authentication:Microsoft:ClientId"];
            var clientSecret = _configuration["Authentication:Microsoft:ClientSecret"];
            var redirectUri = _configuration["Authentication:Microsoft:RedirectUriFe"];

            var tokenEndpoint = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token";
            var httpClient = _httpClientFactory.CreateClient();
            var context = _httpContextAccessor.HttpContext;

            try
            {
                // STEP 1: Exchange authorization code to token for Microsoft Graph
                var parametersGraph = new Dictionary<string, string>
                {
                    { "client_id", clientId },
                    { "scope", "User.ReadBasic.All" },
                    { "code", code },
                    { "redirect_uri", redirectUri },
                    { "grant_type", "authorization_code" },
                    { "client_secret", clientSecret }
                };
                var responseGraph = await httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(parametersGraph));
                var graphContent = await responseGraph.Content.ReadAsStringAsync();

                if (!responseGraph.IsSuccessStatusCode)
                {
                    _logger.LogError("Token exchange for Microsoft Graph failed: {Content}", graphContent);
                    throw new ApplicationException("Failed to authenticate with Microsoft Graph.");
                }

                var graphToken = JsonSerializer.Deserialize<TokenResponse>(graphContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // STEP 2: Exchange refresh token to access token for API middleware
                var parametersApi = new Dictionary<string, string>
                {
                    { "client_id", clientId },
                    { "scope", $"api://{clientId}/access_as_user" },
                    { "refresh_token", graphToken.RefreshToken },
                    { "redirect_uri", redirectUri },
                    { "grant_type", "refresh_token" },
                    { "client_secret", clientSecret }
                };

                var responseApi = await httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(parametersApi));
                var apiContent = await responseApi.Content.ReadAsStringAsync();

                if (!responseApi.IsSuccessStatusCode)
                {
                    _logger.LogError("Token exchange for API failed: {Content}", apiContent);
                    throw new ApplicationException("Failed to authenticate with internal API.");
                }

                var apiToken = JsonSerializer.Deserialize<TokenResponse>(apiContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // Get user info from Graph
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", graphToken.AccessToken);
                var userResponse = await httpClient.GetAsync("https://graph.microsoft.com/v1.0/me");
                var userContent = await userResponse.Content.ReadAsStringAsync();

                var user = JsonSerializer.Deserialize<GraphUserDto>(userContent, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });                

                _logger.LogInformation("User successfully logged in to Microsoft Graph.");

                return (new MicrosoftCallbackDto
                {
                    AccessToken = apiToken.AccessToken,
                    Email = user?.Mail ?? user?.UserPrincipalName,
                    Name = user?.DisplayName,
                    RefreshToken = graphToken.RefreshToken
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "User failed to login to Microsoft Graph.");
                throw new ApplicationException("User failed to login to Microsoft Graph.", ex);
            }

        }
        public async Task<MicrosoftRefreshTokenDto> RefreshTokenFromCookie(string refreshToken)
        {
            var tenantId = _configuration["Authentication:Microsoft:TenantId"];
            var clientId = _configuration["Authentication:Microsoft:ClientId"];
            var clientSecret = _configuration["Authentication:Microsoft:ClientSecret"];
            var tokenEndpoint = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token";
            var httpClient = _httpClientFactory.CreateClient();

            try
            {
                if (string.IsNullOrEmpty(refreshToken))
                {
                    throw new ApplicationException("Missing session cookies. Please login again.");
                }

                // Exchange refresh token to new access token
                var parameters = new Dictionary<string, string>
                {
                    { "client_id", clientId },
                    { "scope", $"api://{clientId}/access_as_user" },
                    { "refresh_token", refreshToken },
                    { "grant_type", "refresh_token" },
                    { "client_secret", clientSecret }
                };

                var response = await httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(parameters));
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to refresh token: {Content}", responseContent);
                    throw new ApplicationException("Failed to refresh token.");
                }

                var tokenResult = JsonSerializer.Deserialize<TokenResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                _logger.LogInformation("User successfully logged in to Microsoft Graph.");

                return (new MicrosoftRefreshTokenDto
                {
                    AccessToken = tokenResult.AccessToken,
                    RefreshToken = tokenResult.RefreshToken
                });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "User failed to refresh token.");
                throw new ApplicationException("User failed to refresh token", ex);
            }

        }

        public string GenerateLogoutUrl()
        {
            try
            {
                var context = _httpContextAccessor.HttpContext;

                // remove token in cookies
                context.Response.Cookies.Delete("graph_token");

                // Redirect to Entra ID logout -> FE
                var tenantId = _configuration["Authentication:Microsoft:TenantId"];
                var postLogoutRedirectUri = _configuration["Authentication:Microsoft:RedirectUriLogout"];
                var logoutUrl = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/logout?post_logout_redirect_uri={Uri.EscapeDataString(postLogoutRedirectUri)}";

                return logoutUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate Microsoft logout URL.");
                throw new ApplicationException("Failed to generate Microsoft logout URL", ex);
            }
        }

    }
}
