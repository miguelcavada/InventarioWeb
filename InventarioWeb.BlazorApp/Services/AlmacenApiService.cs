using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IAlmacenApiService
{
    Task<ApiResponse<List<Almacen>>> GetAlmacenesAsync();
    Task<ApiResponse<Almacen>> GetAlmacenByIdAsync(int id);
    Task<ApiResponse<List<StockAlmacen>>> GetInventarioAsync(int almacenId);
    Task<ApiResponse<Almacen>> CreateAlmacenAsync(Almacen almacen);
    Task<ApiResponse<Almacen>> UpdateAlmacenAsync(int id, Almacen almacen);
    Task<ApiResponse<object>> DeleteAlmacenAsync(int id);
}

public class AlmacenApiService : IAlmacenApiService
{
    private readonly ApiClient _api;

    public AlmacenApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<Almacen>>> GetAlmacenesAsync() =>
        _api.GetAsync<List<Almacen>>("api/almacenes");

    public Task<ApiResponse<Almacen>> GetAlmacenByIdAsync(int id) =>
        _api.GetAsync<Almacen>($"api/almacenes/{id}");

    public Task<ApiResponse<List<StockAlmacen>>> GetInventarioAsync(int almacenId) =>
        _api.GetAsync<List<StockAlmacen>>($"api/almacenes/{almacenId}/inventario");

    public Task<ApiResponse<Almacen>> CreateAlmacenAsync(Almacen almacen) =>
        _api.PostAsync<Almacen>("api/almacenes", almacen);

    public Task<ApiResponse<Almacen>> UpdateAlmacenAsync(int id, Almacen almacen) =>
        _api.PutAsync<Almacen>($"api/almacenes/{id}", almacen);

    public Task<ApiResponse<object>> DeleteAlmacenAsync(int id) =>
        _api.DeleteAsync($"api/almacenes/{id}");
}
