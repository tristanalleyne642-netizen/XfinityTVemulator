using XfinityTVEmulator.Models;

namespace XfinityTVEmulator.Services
{
    public class AuthService
    {
        private const string BlueskyApiUrl = "https://bsky.social/xrpc";
        private HttpClient _httpClient;
        private User _currentUser;

        public AuthService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            try
            {
                var loginRequest = new
                {
                    identifier = username,
                    password = password
                };

                var content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(loginRequest),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync(
                    $"{BlueskyApiUrl}/com.atproto.server.createSession",
                    content
                );

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var jsonDoc = System.Text.Json.JsonDocument.Parse(responseContent);
                    var root = jsonDoc.RootElement;

                    _currentUser = new User
                    {
                        Username = username,
                        Token = root.GetProperty("accessJwt").GetString(),
                        LoginTime = DateTime.Now
                    };

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Auth error: {ex.Message}");
                return false;
            }
        }

        public User GetCurrentUser()
        {
            return _currentUser;
        }

        public void Logout()
        {
            _currentUser = null;
        }
    }
}