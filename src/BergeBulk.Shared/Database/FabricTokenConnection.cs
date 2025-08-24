using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.Text.Json;

namespace BergeBulk.Shared.Database
{
    public class FabricTokenConnection : IFabricTokenConnection
    {
        private string _accessToken;
        private DateTime _expiresAt;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public FabricTokenConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Fabric"); ;
            _configuration = configuration;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            if (_accessToken != null && DateTime.UtcNow < _expiresAt)
                return _accessToken;

            var tenantId = _configuration["Authentication:Microsoft:TenantId"];
            var clientId = _configuration["Authentication:Microsoft:ClientId"];
            var clientSecret = _configuration["Authentication:Microsoft:ClientSecret"];
            var scope = "https://database.windows.net/.default";

            using var http = new HttpClient();
            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string, string>("client_id", clientId),
            new KeyValuePair<string, string>("scope", scope),
            new KeyValuePair<string, string>("client_secret", clientSecret),
            new KeyValuePair<string, string>("grant_type", "client_credentials")
        });

            var response = await http.PostAsync($"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token", content);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to get token: " + body);

            var json = JsonDocument.Parse(body);
            _accessToken = json.RootElement.GetProperty("access_token").GetString();
            const int bufferSeconds = 120; // buffer 2 minute
            var expiresIn = json.RootElement.GetProperty("expires_in").GetInt32();
            _expiresAt = DateTime.UtcNow.AddSeconds(expiresIn - bufferSeconds); // set based exp token

            return _accessToken;
        }
        public async Task<SqlConnection> CreateOpenConnectionAsync()
        {
            var sqlConnection = new SqlConnection(_connectionString);
            var accessToken = await GetAccessTokenAsync();
            sqlConnection.AccessToken = accessToken;
            await sqlConnection.OpenAsync();
            return sqlConnection;
        }
    }
}
