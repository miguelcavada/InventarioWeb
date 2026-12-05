using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IProveedorApiService
{
    Task<ApiResponse<List<Proveedor>>> GetProveedoresAsync(string? buscar = null);
    Task<ApiResponse<Proveedor>> GetProveedorByIdAsync(int id);
    Task<ApiResponse<Proveedor>> CreateProveedorAsync(Proveedor proveedor);
    Task<ApiResponse<Proveedor>> UpdateProveedorAsync(int id, Proveedor proveedor);
    Task<ApiResponse<object>> DeleteProveedorAsync(int id);
}

public class ProveedorApiService : IProveedorApiService
{
    private readonly ApiClient _api;

    public ProveedorApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<Proveedor>>> GetProveedoresAsync(string? buscar = null)
    {
        var url = "api/proveedores";
        if (!string.IsNullOrWhiteSpace(buscar))
            url += $"?buscar={Uri.EscapeDataString(buscar)}";

        return _api.GetAsync<List<Proveedor>>(url);
    }

    public Task<ApiResponse<Proveedor>> GetProveedorByIdAsync(int id) =>
        _api.GetAsync<Proveedor>($"api/proveedores/{id}");

    public Task<ApiResponse<Proveedor>> CreateProveedorAsync(Proveedor proveedor) =>
        _api.PostAsync<Proveedor>("api/proveedores", proveedor);

    public Task<ApiResponse<Proveedor>> UpdateProveedorAsync(int id, Proveedor proveedor) =>
        _api.PutAsync<Proveedor>($"api/proveedores/{id}", proveedor);

    public Task<ApiResponse<object>> DeleteProveedorAsync(int id) =>
        _api.DeleteAsync($"api/proveedores/{id}");
}
