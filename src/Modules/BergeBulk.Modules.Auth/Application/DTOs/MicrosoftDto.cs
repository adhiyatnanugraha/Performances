using System.Text.Json.Serialization;

namespace BergeBulk.Modules.Auth.Application.DTOs
{
    public class MicrosoftCallbackDto
    {
        public string AccessToken { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string RefreshToken { get; set; }
    }

    public class MicrosoftRefreshTokenDto
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }


    public class GraphUserDto
    {
        public string DisplayName { get; set; }
        public string UserPrincipalName { get; set; }
        public string Mail { get; set; }
    }

    public class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("id_token")]
        public string IdToken { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        [JsonPropertyName("scope")]
        public string Scope { get; set; }
    }
}
