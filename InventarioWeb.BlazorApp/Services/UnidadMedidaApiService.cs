using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IUnidadMedidaApiService
{
    Task<ApiResponse<List<UnidadMedida>>> GetUnidadesAsync();
    Task<ApiResponse<UnidadMedida>> GetUnidadByIdAsync(int id);
    Task<ApiResponse<UnidadMedida>> CreateUnidadAsync(UnidadMedida unidad);
    Task<ApiResponse<UnidadMedida>> UpdateUnidadAsync(int id, UnidadMedida unidad);
}

public class UnidadMedidaApiService : IUnidadMedidaApiService
{
    private readonly ApiClient _api;

    public UnidadMedidaApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<UnidadMedida>>> GetUnidadesAsync() =>
        _api.GetAsync<List<UnidadMedida>>("api/unidades-medida");

    public Task<ApiResponse<UnidadMedida>> GetUnidadByIdAsync(int id) =>
        _api.GetAsync<UnidadMedida>($"api/unidades-medida/{id}");

    public Task<ApiResponse<UnidadMedida>> CreateUnidadAsync(UnidadMedida unidad) =>
        _api.PostAsync<UnidadMedida>("api/unidades-medida", unidad);

    public Task<ApiResponse<UnidadMedida>> UpdateUnidadAsync(int id, UnidadMedida unidad) =>
        _api.PutAsync<UnidadMedida>($"api/unidades-medida/{id}", unidad);
}
