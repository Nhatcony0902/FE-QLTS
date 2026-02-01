using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Text.Json;
using Blazored.SessionStorage;

namespace AssetManagement_FrontEnd.Auth;

public class JwtAuthStateProvider : AuthenticationStateProvider
{
    private readonly ISessionStorageService _sessionStorage;

    public JwtAuthStateProvider(ISessionStorageService sessionStorage) => _sessionStorage = sessionStorage;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _sessionStorage.GetItemAsync<string>("token");
        if (string.IsNullOrWhiteSpace(token))
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        var identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public void NotifyUserAuthentication(string token)
    {
        var identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");
        var authState = Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
        NotifyAuthenticationStateChanged(authState);
    }


    public void NotifyUserLogout()
    {
        var authState = Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
        NotifyAuthenticationStateChanged(authState);
    }

private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
{
    var payload = jwt.Split('.')[1];
    var jsonBytes = Convert.FromBase64String(
        payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=')
    );

    var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonBytes);
    var claims = new List<Claim>();

    foreach (var kvp in keyValuePairs!)
    {
        // Role
        if (kvp.Key.EndsWith("/role"))
        {
            claims.Add(new Claim(ClaimTypes.Role, kvp.Value.GetString()!));
            continue;
        }

        // Permission (array)
        if (kvp.Key == "Permission" && kvp.Value.ValueKind == JsonValueKind.Array)
        {
            foreach (var permission in kvp.Value.EnumerateArray())
            {
                claims.Add(new Claim("permission", permission.GetString()!));
            }
            continue;
        }

        // Default
        claims.Add(new Claim(kvp.Key, kvp.Value.ToString()));
    }

    return claims;
}

}
