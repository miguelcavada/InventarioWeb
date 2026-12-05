using Microsoft.JSInterop;

namespace InventarioWeb.BlazorApp.Services;

/// <summary>
/// Guarda y recupera el JWT del almacenamiento local del navegador.
/// </summary>
public class TokenService
{
    private const string TokenKey = "inventario.jwt";
    private readonly IJSRuntime _js;

    public TokenService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<string?> GetTokenAsync()
    {
        try
        {
            return await _js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
        }
        catch
        {
            // localStorage no está disponible (por ejemplo, durante el arranque).
            return null;
        }
    }

    public async Task SetTokenAsync(string token)
    {
        await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
    }

    public async Task RemoveTokenAsync()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
    }
}
