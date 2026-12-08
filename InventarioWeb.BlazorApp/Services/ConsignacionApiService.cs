using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IConsignacionApiService
{
    Task<ApiResponse<List<Consignacion>>> GetConsignacionesAsync();
    Task<ApiResponse<Consignacion>> GetConsignacionByIdAsync(int id);
    Task<ApiResponse<Consignacion>> CreateConsignacionAsync(Consignacion consignacion);
    Task<ApiResponse<object>> RegistrarVentaAsync(RegistrarVentaRequest request);
    Task<ApiResponse<object>> RegistrarDevolucionAsync(RegistrarDevolucionRequest request);
    Task<ApiResponse<List<ProductoStock>>> GetProductosPorAlmacenAsync(int almacenId);
    Task<ApiResponse<PrecioProducto>> ObtenerPrecioProductoAsync(int productoId);
}

public class ConsignacionApiService : IConsignacionApiService
{
    private readonly ApiClient _api;

    public ConsignacionApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<Consignacion>>> GetConsignacionesAsync() =>
        _api.GetAsync<List<Consignacion>>("api/consignaciones");

    public Task<ApiResponse<Consignacion>> GetConsignacionByIdAsync(int id) =>
        _api.GetAsync<Consignacion>($"api/consignaciones/{id}");

    public Task<ApiResponse<Consignacion>> CreateConsignacionAsync(Consignacion consignacion) =>
        _api.PostAsync<Consignacion>("api/consignaciones", consignacion);

    public Task<ApiResponse<object>> RegistrarVentaAsync(RegistrarVentaRequest request) =>
        _api.PostAsync<object>("api/consignaciones/registrar-venta", request);

    public Task<ApiResponse<object>> RegistrarDevolucionAsync(RegistrarDevolucionRequest request) =>
        _api.PostAsync<object>("api/consignaciones/registrar-devolucion", request);

    public Task<ApiResponse<List<ProductoStock>>> GetProductosPorAlmacenAsync(int almacenId) =>
        _api.GetAsync<List<ProductoStock>>($"api/consignaciones/productos-por-almacen?almacenId={almacenId}");

    public Task<ApiResponse<PrecioProducto>> ObtenerPrecioProductoAsync(int productoId) =>
        _api.GetAsync<PrecioProducto>($"api/consignaciones/precio-producto?productoId={productoId}");
}
