using System.Net.Http.Headers;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Services;
using System.Net.Http.Json;

public class JwtInterceptor : DelegatingHandler
{
    private readonly ISessionStorageService _sessionStorage;
    private readonly IHttpClientFactory _httpFactory;

    public JwtInterceptor(
        ISessionStorageService sessionStorage,
        IHttpClientFactory httpFactory)
    {
        _sessionStorage = sessionStorage;
        _httpFactory = httpFactory;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, 
        CancellationToken cancellationToken)
    {
        // Thêm header ngrok
        request.Headers.Add("ngrok-skip-browser-warning", "true");

        // Lấy và gắn token vào request
        var token = await _sessionStorage.GetItemAsync<string>("token");
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        // Gửi request
        var response = await base.SendAsync(request, cancellationToken);

        // Xử lý 401 Unauthorized - tự động refresh token
        var requestPath = request.RequestUri?.AbsolutePath ?? "";
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && 
            !requestPath.Contains("/Login") && 
            !requestPath.Contains("/Refresh"))
        {
            var refreshToken = await _sessionStorage.GetItemAsync<string>("refreshToken");
            if (!string.IsNullOrEmpty(refreshToken))
            {
                var refreshed = await RefreshTokenInternalAsync(refreshToken);
                if (refreshed)
                {
                    // Retry request với token mới
                    var newToken = await _sessionStorage.GetItemAsync<string>("token");
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                    response = await base.SendAsync(request, cancellationToken);
                }
            }
        }

        return response;
    }

    private async Task<bool> RefreshTokenInternalAsync(string refreshToken)
    {
        try
        {
            // Dùng AuthAPI client (không có interceptor) để tránh vòng lặp
            var http = _httpFactory.CreateClient("AuthAPI");
            var response = await http.PostAsJsonAsync(
                "api/Auth/Refresh",
                new { refreshToken }
            );

            if (!response.IsSuccessStatusCode) 
                return false;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result == null || string.IsNullOrEmpty(result.AccessToken))
                return false;

            // Lưu token mới
            await _sessionStorage.SetItemAsync("token", result.AccessToken);
            await _sessionStorage.SetItemAsync("refreshToken", result.RefreshToken);
            await _sessionStorage.SetItemAsync("expiresIn", result.ExpiresIn);
            await _sessionStorage.SetItemAsync("loginTime", DateTime.UtcNow);

            return true;
        }
        catch
        {
            return false;
        }
    }
}

// Model cho response
public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
}