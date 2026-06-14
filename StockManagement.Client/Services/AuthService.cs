using Microsoft.AspNetCore.Components.Authorization;
using StockManagement.Shared.DTOs;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

namespace StockManagement.Client.Services;

public class AuthService : AuthenticationStateProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    private const string TokenKey = "authToken";

    public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _localStorage.GetItemAsync(TokenKey);

        if (string.IsNullOrWhiteSpace(token) || IsTokenExpired(token))
        {
            if (!string.IsNullOrWhiteSpace(token))
            {
                await _localStorage.RemoveItemAsync(TokenKey);
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt")));
    }

    private bool IsTokenExpired(string token)
    {
        try
        {
            var payload = token.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
            
            if (keyValuePairs != null && keyValuePairs.TryGetValue("exp", out object? expObj))
            {
                if (expObj != null)
                {
                    var expStr = expObj.ToString();
                    if (long.TryParse(expStr, out long expSeconds))
                    {
                        var expirationTime = DateTimeOffset.FromUnixTimeSeconds(expSeconds).UtcDateTime;
                        // Expired if current UTC time is past expiration (with 5 seconds buffer)
                        return expirationTime.AddSeconds(-5) < DateTime.UtcNow;
                    }
                }
            }
        }
        catch
        {
            return true; // If parsing fails, treat it as expired/invalid
        }
        return false;
    }

    public async Task<bool> Login(LoginRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result != null)
            {
                await _localStorage.SetItemAsync(TokenKey, result.Token);
                
                // Set the header immediately to avoid any asynchronous race conditions
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Token);
                
                NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(
                    new ClaimsPrincipal(new ClaimsIdentity(ParseClaimsFromJwt(result.Token), "jwt"))
                )));
                return true;
            }
        }
        return false;
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync(TokenKey);
        _httpClient.DefaultRequestHeaders.Authorization = null;
        
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(
            new ClaimsPrincipal(new ClaimsIdentity())
        )));
    }

    private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var claims = new List<Claim>();
        var payload = jwt.Split('.')[1];
        var jsonBytes = ParseBase64WithoutPadding(payload);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

        if (keyValuePairs != null)
        {
            // Extract and map roles to standard ClaimTypes.Role
            if (keyValuePairs.TryGetValue("role", out object? roleObj) || keyValuePairs.TryGetValue("roles", out roleObj) || keyValuePairs.TryGetValue(ClaimTypes.Role, out roleObj))
            {
                if (roleObj != null)
                {
                    var roleStr = roleObj.ToString()!.Trim();
                    if (roleStr.StartsWith("["))
                    {
                        var parsedRoles = JsonSerializer.Deserialize<string[]>(roleStr);
                        if (parsedRoles != null)
                        {
                            foreach (var parsedRole in parsedRoles)
                            {
                                claims.Add(new Claim(ClaimTypes.Role, parsedRole));
                            }
                        }
                    }
                    else
                    {
                        claims.Add(new Claim(ClaimTypes.Role, roleStr));
                    }
                }
                keyValuePairs.Remove("role");
                keyValuePairs.Remove("roles");
                keyValuePairs.Remove(ClaimTypes.Role);
            }

            // Extract and map name/subject to standard ClaimTypes.Name
            if (keyValuePairs.TryGetValue("unique_name", out object? nameObj) || keyValuePairs.TryGetValue("sub", out nameObj) || keyValuePairs.TryGetValue("name", out nameObj) || keyValuePairs.TryGetValue(ClaimTypes.Name, out nameObj))
            {
                if (nameObj != null)
                {
                    claims.Add(new Claim(ClaimTypes.Name, nameObj.ToString()!));
                }
                keyValuePairs.Remove("unique_name");
                keyValuePairs.Remove("sub");
                keyValuePairs.Remove("name");
                keyValuePairs.Remove(ClaimTypes.Name);
            }

            // Add remaining claims
            claims.AddRange(keyValuePairs.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString()!)));
        }

        return claims;
    }

    private byte[] ParseBase64WithoutPadding(string base64)
    {
        // Replace base64url characters with standard base64 characters
        base64 = base64.Replace('-', '+').Replace('_', '/');

        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}
