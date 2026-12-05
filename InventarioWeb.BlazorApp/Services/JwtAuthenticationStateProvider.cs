using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace InventarioWeb.BlazorApp.Services;

/// <summary>
/// Construye el estado de autenticación a partir de los claims del JWT guardado.
/// </summary>
public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());
    private readonly TokenService _tokenService;

    public JwtAuthenticationStateProvider(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _tokenService.GetTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
        {
            return new AuthenticationState(Anonymous);
        }

        var claims = ParseClaims(token);
        if (claims is null)
        {
            // Token inválido o expirado: se descarta para forzar un nuevo login.
            await _tokenService.RemoveTokenAsync();
            return new AuthenticationState(Anonymous);
        }

        var identity = new ClaimsIdentity(claims, "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    /// <summary>
    /// Notifica a Blazor que el token cambió (login/logout) para que reevalúe las rutas.
    /// </summary>
    public void NotifyChanged()
    {
        base.NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    private static IEnumerable<Claim>? ParseClaims(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return null;
        }

        var payload = parts[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            // Validar expiración antes de aceptar el token.
            if (root.TryGetProperty("exp", out var exp) && exp.TryGetInt64(out var expSeconds)
                && DateTimeOffset.FromUnixTimeSeconds(expSeconds) <= DateTimeOffset.UtcNow)
            {
                return null;
            }

            var claims = new List<Claim>();
            foreach (var property in root.EnumerateObject())
            {
                if (property.Name is "exp" or "nbf" or "iat" or "iss" or "aud")
                {
                    continue;
                }

                var claimType = MapClaimType(property.Name);
                if (property.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in property.Value.EnumerateArray())
                    {
                        claims.Add(new Claim(claimType, item.ToString()));
                    }
                }
                else
                {
                    claims.Add(new Claim(claimType, property.Value.ToString()));
                }
            }

            return claims;
        }
        catch
        {
            return null;
        }
    }

    private static string MapClaimType(string name) => name switch
    {
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" => ClaimTypes.NameIdentifier,
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress" => ClaimTypes.Email,
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name" => ClaimTypes.Name,
        "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" => ClaimTypes.Role,
        _ => name
    };
}
