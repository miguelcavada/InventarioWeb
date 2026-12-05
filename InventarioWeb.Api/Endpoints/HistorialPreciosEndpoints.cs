using InventarioWeb.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventarioWeb.Api.Endpoints;

public static class HistorialPreciosEndpoints
{
    public static void MapHistorialPreciosEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/historial-precios")
            .RequireAuthorization()
            .WithTags("Historial de precios")
            .WithOpenApi();

        // GET: api/historial-precios?desde=&hasta=&usuario=&buscar=&pagina=&pageSize=
        api.MapGet("/", async (
            [FromServices] IHistorialPrecioService service,
            DateTime? desde,
            DateTime? hasta,
            string? usuario,
            string? buscar,
            int? pagina,
            int? pageSize) =>
        {
            var filtro = new HistorialPrecioFiltro
            {
                Desde = desde,
                Hasta = hasta,
                Usuario = usuario,
                Buscar = buscar,
                Pagina = pagina ?? 1,
                PageSize = pageSize ?? 20
            };

            var result = await service.GetHistorialAsync(filtro);
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetHistorialPreciosGlobal")
        .WithDescription("Obtiene el historial global de cambios de precios con filtros y paginación");
    }
}
