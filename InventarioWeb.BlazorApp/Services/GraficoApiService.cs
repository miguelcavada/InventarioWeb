using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IGraficoApiService
{
    Task<ApiResponse<ResumenInventarioGrafico>> GetResumenInventarioAsync();
    Task<ApiResponse<List<CategoriaGrafico>>> GetProductosPorCategoriaAsync();
    Task<ApiResponse<List<AlmacenGrafico>>> GetStockPorAlmacenAsync();
    Task<ApiResponse<MovimientosMesGrafico>> GetMovimientosPorMesAsync(int anio);
    Task<ApiResponse<List<TopProductoGrafico>>> GetTopProductosAsync();
}

public class GraficoApiService : IGraficoApiService
{
    private readonly ApiClient _api;

    public GraficoApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<ResumenInventarioGrafico>> GetResumenInventarioAsync() =>
        _api.GetAsync<ResumenInventarioGrafico>("api/graficos/resumen-inventario");

    public Task<ApiResponse<List<CategoriaGrafico>>> GetProductosPorCategoriaAsync() =>
        _api.GetAsync<List<CategoriaGrafico>>("api/graficos/productos-por-categoria");

    public Task<ApiResponse<List<AlmacenGrafico>>> GetStockPorAlmacenAsync() =>
        _api.GetAsync<List<AlmacenGrafico>>("api/graficos/stock-por-almacen");

    public Task<ApiResponse<MovimientosMesGrafico>> GetMovimientosPorMesAsync(int anio) =>
        _api.GetAsync<MovimientosMesGrafico>($"api/graficos/movimientos-por-mes?anio={anio}");

    public Task<ApiResponse<List<TopProductoGrafico>>> GetTopProductosAsync() =>
        _api.GetAsync<List<TopProductoGrafico>>("api/graficos/top-productos?top=10");
}
