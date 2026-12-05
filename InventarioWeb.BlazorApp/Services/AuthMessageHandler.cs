using System.Net.Http.Headers;

namespace InventarioWeb.BlazorApp.Services;

/// <summary>
/// Adjunta el JWT como "Authorization: Bearer" en cada llamada a la API.
/// </summary>
public class AuthMessageHandler : DelegatingHandler
{
    private readonly TokenService _tokenService;

    public AuthMessageHandler(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization is null)
        {
            var token = await _tokenService.GetTokenAsync();
            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
