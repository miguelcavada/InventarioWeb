using InventarioWeb.BlazorApp.Models;
using System.Net.Http.Json;

namespace InventarioWeb.BlazorApp.Services;

/// <summary>
/// Autenticación del cliente contra /api/auth/login.
/// </summary>
public class AuthApiService
{
    private readonly HttpClient _httpClient;
    private readonly TokenService _tokenService;
    private readonly JwtAuthenticationStateProvider _authStateProvider;

    public AuthApiService(
        HttpClient httpClient,
        TokenService tokenService,
        JwtAuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _tokenService = tokenService;
        _authStateProvider = authStateProvider;
    }

    public async Task<(bool Success, string? Error)> LoginAsync(string email, string password)
    {
        HttpResponseMessage response;

        try
        {
            response = await _httpClient.PostAsJsonAsync("api/auth/login", new { email, password });
        }
        catch (Exception ex)
        {
            return (false, $"No se pudo conectar con la API: {ex.Message}");
        }

        if (!response.IsSuccessStatusCode)
        {
            return (false, "Correo o contraseña incorrectos.");
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        if (result?.Success != true || string.IsNullOrWhiteSpace(result.Token))
        {
            return (false, "Correo o contraseña incorrectos.");
        }

        await _tokenService.SetTokenAsync(result.Token);
        _authStateProvider.NotifyChanged();
        return (true, null);
    }

    public async Task LogoutAsync()
    {
        await _tokenService.RemoveTokenAsync();
        _authStateProvider.NotifyChanged();
    }
}
