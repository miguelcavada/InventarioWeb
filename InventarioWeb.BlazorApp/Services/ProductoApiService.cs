using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IProductoApiService
{
    Task<ApiResponse<List<Producto>>> GetProductosAsync(string? buscar = null, string orden = "nombre");
    Task<ApiResponse<Producto>> GetProductoByIdAsync(int id);
    Task<ApiResponse<Producto>> CreateProductoAsync(Producto producto);
    Task<ApiResponse<Producto>> UpdateProductoAsync(int id, Producto producto);
    Task<ApiResponse<object>> DeleteProductoAsync(int id);
    Task<ApiResponse<List<HistorialPrecio>>> GetHistorialPreciosAsync(int productoId);
    Task<ApiResponse<object>> CambiarPrecioAsync(CambioPrecioRequest request);
}

public class ProductoApiService : IProductoApiService
{
    private readonly ApiClient _api;

    public ProductoApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<Producto>>> GetProductosAsync(string? buscar = null, string orden = "nombre")
    {
        var url = $"api/productos?orden={Uri.EscapeDataString(orden)}";
        if (!string.IsNullOrWhiteSpace(buscar))
            url += $"&buscar={Uri.EscapeDataString(buscar)}";

        return _api.GetAsync<List<Producto>>(url);
    }

    public Task<ApiResponse<Producto>> GetProductoByIdAsync(int id) =>
        _api.GetAsync<Producto>($"api/productos/{id}");

    public Task<ApiResponse<Producto>> CreateProductoAsync(Producto producto) =>
        _api.PostAsync<Producto>("api/productos", producto);

    public Task<ApiResponse<Producto>> UpdateProductoAsync(int id, Producto producto) =>
        _api.PutAsync<Producto>($"api/productos/{id}", producto);

    public Task<ApiResponse<object>> DeleteProductoAsync(int id) =>
        _api.DeleteAsync($"api/productos/{id}");

    public Task<ApiResponse<List<HistorialPrecio>>> GetHistorialPreciosAsync(int productoId) =>
        _api.GetAsync<List<HistorialPrecio>>($"api/productos/{productoId}/historial-precios");

    public Task<ApiResponse<object>> CambiarPrecioAsync(CambioPrecioRequest request) =>
        _api.PostAsync<object>("api/productos/cambiar-precio", request);
}
