using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IMovimientoApiService
{
    Task<ApiResponse<List<Movimiento>>> GetMovimientosAsync(string tipo = "TODOS", DateTime? desde = null, DateTime? hasta = null);
    Task<ApiResponse<Movimiento>> GetMovimientoByIdAsync(int id);
    Task<ApiResponse<Movimiento>> CreateMovimientoAsync(Movimiento movimiento);
    Task<ApiResponse<List<ProductoStock>>> GetProductosPorAlmacenAsync(int almacenId);
    Task<ApiResponse<PrecioProducto>> ObtenerPrecioProductoAsync(int productoId, string tipo, string tipoPrecio = "MINORISTA", string? motivo = null);
}

public class MovimientoApiService : IMovimientoApiService
{
    private readonly ApiClient _api;

    public MovimientoApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<Movimiento>>> GetMovimientosAsync(string tipo = "TODOS", DateTime? desde = null, DateTime? hasta = null)
    {
        var url = $"api/movimientos?tipo={Uri.EscapeDataString(tipo)}";
        if (desde.HasValue)
            url += $"&desde={desde.Value:yyyy-MM-dd}";
        if (hasta.HasValue)
            url += $"&hasta={hasta.Value:yyyy-MM-dd}";

        return _api.GetAsync<List<Movimiento>>(url);
    }

    public Task<ApiResponse<Movimiento>> GetMovimientoByIdAsync(int id) =>
        _api.GetAsync<Movimiento>($"api/movimientos/{id}");

    public Task<ApiResponse<Movimiento>> CreateMovimientoAsync(Movimiento movimiento) =>
        _api.PostAsync<Movimiento>("api/movimientos", movimiento);

    public Task<ApiResponse<List<ProductoStock>>> GetProductosPorAlmacenAsync(int almacenId) =>
        _api.GetAsync<List<ProductoStock>>($"api/movimientos/productos-por-almacen?almacenId={almacenId}");

    public Task<ApiResponse<PrecioProducto>> ObtenerPrecioProductoAsync(int productoId, string tipo, string tipoPrecio = "MINORISTA", string? motivo = null)
    {
        var url = $"api/movimientos/precio-producto?productoId={productoId}&tipo={Uri.EscapeDataString(tipo)}&tipoPrecio={Uri.EscapeDataString(tipoPrecio)}";
        if (!string.IsNullOrWhiteSpace(motivo))
            url += $"&motivo={Uri.EscapeDataString(motivo)}";

        return _api.GetAsync<PrecioProducto>(url);
    }
}
