using System.Net.Http.Json;
using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components.Authorization;
using AssetManagement_FrontEnd.Models;
using AssetManagement_FrontEnd.Auth;

namespace AssetManagement_FrontEnd.Services;

public class AuthService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly ISessionStorageService _sessionStorage;
    private readonly AuthenticationStateProvider _authState;

    public AuthService(
        IHttpClientFactory httpFactory, 
        ISessionStorageService sessionStorage, 
        AuthenticationStateProvider authState)
    {
        _httpFactory = httpFactory;
        _sessionStorage = sessionStorage;
        _authState = authState;
    }

    public async Task<bool> Login(string username, string password)
    {
        // Dùng AuthAPI client (không có interceptor)
        var http = _httpFactory.CreateClient("AuthAPI");
        var response = await http.PostAsJsonAsync("api/Auth/Login", new { username, password });
        
        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        
        if (string.IsNullOrEmpty(result?.AccessToken)) return false;

        // Lưu token và thông tin
        await _sessionStorage.SetItemAsync("token", result.AccessToken);
        await _sessionStorage.SetItemAsync("refreshToken", result.RefreshToken);
        await _sessionStorage.SetItemAsync("expiresIn", result.ExpiresIn);
        await _sessionStorage.SetItemAsync("loginTime", DateTime.UtcNow);

        ((JwtAuthStateProvider)_authState).NotifyUserAuthentication(result.AccessToken);
        
        return true;
    }

    public async Task Logout()
    {
        await _sessionStorage.RemoveItemAsync("token");
        await _sessionStorage.RemoveItemAsync("refreshToken");
        await _sessionStorage.RemoveItemAsync("expiresIn");
        await _sessionStorage.RemoveItemAsync("loginTime");

        ((JwtAuthStateProvider)_authState).NotifyUserLogout();
    }

    public async Task<List<User>> GetUsersAsync()
    {
        // Dùng API client (có interceptor)
        var http = _httpFactory.CreateClient("API");
        return await http.GetFromJsonAsync<List<User>>("api/Auth")
            ?? new List<User>();
    }

    public async Task<bool> RefreshTokenAsync()
    {
        var refreshToken = await _sessionStorage.GetItemAsync<string>("refreshToken");
        if (string.IsNullOrEmpty(refreshToken))
            return false;

        // Dùng AuthAPI client (không có interceptor)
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

        ((JwtAuthStateProvider)_authState)
            .NotifyUserAuthentication(result.AccessToken);

        return true;
    }

    public async Task<bool> IsTokenExpiredAsync()
    {
        var expiresIn = await _sessionStorage.GetItemAsync<int>("expiresIn");
        var loginTime = await _sessionStorage.GetItemAsync<DateTime>("loginTime");

        if (expiresIn == 0)
            return true;

        // Refresh trước khi hết hạn 60 giây
        var expireAt = loginTime.AddSeconds(expiresIn - 60);
        return DateTime.UtcNow >= expireAt;
    }

    public async Task EnsureValidTokenAsync()
    {
        if (await IsTokenExpiredAsync())
        {
            var refreshed = await RefreshTokenAsync();
            if (!refreshed)
                await Logout();
        }
    }
}