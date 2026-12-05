using InventarioWeb.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventarioWeb.Api.Endpoints;

public static class GraficosEndpoints
{
    public static void MapGraficosEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/graficos")
            .RequireAuthorization()
            .WithTags("Gráficos")
            .WithOpenApi();

        // GET: api/graficos/resumen-inventario
        api.MapGet("/resumen-inventario", async ([FromServices] IGraficoService service) =>
        {
            var result = await service.GetResumenInventarioAsync();
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetResumenInventario")
        .WithDescription("Obtiene el resumen del inventario para los indicadores");

        // GET: api/graficos/productos-por-categoria
        api.MapGet("/productos-por-categoria", async ([FromServices] IGraficoService service) =>
        {
            var result = await service.GetProductosPorCategoriaAsync();
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetProductosPorCategoriaGrafico")
        .WithDescription("Obtiene la cantidad y el valor de productos por categoría");

        // GET: api/graficos/stock-por-almacen
        api.MapGet("/stock-por-almacen", async ([FromServices] IGraficoService service) =>
        {
            var result = await service.GetStockPorAlmacenAsync();
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetStockPorAlmacenGrafico")
        .WithDescription("Obtiene el stock total por almacén");

        // GET: api/graficos/movimientos-por-mes?anio=2026
        api.MapGet("/movimientos-por-mes", async (
            [FromServices] IGraficoService service,
            int? anio) =>
        {
            var result = await service.GetMovimientosPorMesAsync(anio ?? DateTime.Now.Year);
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetMovimientosPorMesGrafico")
        .WithDescription("Obtiene el valor de entradas y salidas por mes");

        // GET: api/graficos/top-productos?top=10
        api.MapGet("/top-productos", async (
            [FromServices] IGraficoService service,
            int? top) =>
        {
            var result = await service.GetTopProductosAsync(top ?? 10);
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetTopProductosMovidos")
        .WithDescription("Obtiene los productos con mayor cantidad movida");
    }
}
