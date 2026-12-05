using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IUsuarioApiService
{
    Task<ApiResponse<List<Usuario>>> GetUsuariosAsync();
    Task<ApiResponse<List<string>>> GetRolesAsync();
    Task<ApiResponse<Usuario>> CreateUsuarioAsync(UsuarioCreateRequest request);
    Task<ApiResponse<object>> UpdateUsuarioAsync(string id, UsuarioUpdateRequest request);
    Task<ApiResponse<object>> CambiarEstadoAsync(string id, bool activo);
    Task<ApiResponse<object>> CambiarPasswordAsync(string id, UsuarioPasswordRequest request);
}

public class UsuarioApiService : IUsuarioApiService
{
    private readonly ApiClient _api;

    public UsuarioApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<Usuario>>> GetUsuariosAsync() =>
        _api.GetAsync<List<Usuario>>("api/usuarios");

    public Task<ApiResponse<List<string>>> GetRolesAsync() =>
        _api.GetAsync<List<string>>("api/usuarios/roles");

    public Task<ApiResponse<Usuario>> CreateUsuarioAsync(UsuarioCreateRequest request) =>
        _api.PostAsync<Usuario>("api/usuarios", request);

    public Task<ApiResponse<object>> UpdateUsuarioAsync(string id, UsuarioUpdateRequest request) =>
        _api.PutAsync<object>($"api/usuarios/{id}", request);

    public Task<ApiResponse<object>> CambiarEstadoAsync(string id, bool activo) =>
        _api.PatchAsync<object>($"api/usuarios/{id}/estado", new { activo });

    public Task<ApiResponse<object>> CambiarPasswordAsync(string id, UsuarioPasswordRequest request) =>
        _api.PostAsync<object>($"api/usuarios/{id}/password", request);
}
