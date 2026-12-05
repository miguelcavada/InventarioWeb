using InventarioWeb.Application.Services;
using InventarioWeb.Core.Constants;
using InventarioWeb.Core.DTOs;
using InventarioWeb.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventarioWeb.Api.Endpoints;

public static class ConversionesEndpoints
{
    public static void MapConversionesEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/conversiones")
            .RequireAuthorization()
            .WithTags("Conversiones")
            .WithOpenApi();

        // GET: api/conversiones
        api.MapGet("/", async ([FromServices] IConversionService service) =>
        {
            var result = await service.GetAllAsync();
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetConversiones")
        .WithDescription("Obtiene todas las conversiones de unidades activas");

        // GET: api/conversiones/por-unidad/{unidadOrigenId}
        api.MapGet("/por-unidad/{unidadOrigenId:int}", async (
            [FromServices] IConversionService service,
            int unidadOrigenId) =>
        {
            var result = await service.GetPorUnidadAsync(unidadOrigenId);
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetConversionesPorUnidad")
        .WithDescription("Obtiene las conversiones que salen de una unidad de origen");

        // GET: api/conversiones/convertir?unidadOrigenId=&unidadDestinoId=&cantidad=
        api.MapGet("/convertir", async (
            [FromServices] IConversionService service,
            int unidadOrigenId,
            int unidadDestinoId,
            decimal cantidad) =>
        {
            var result = await service.ConvertirAsync(unidadOrigenId, unidadDestinoId, cantidad);
            if (!result.IsSuccess)
                return Results.BadRequest(new { success = false, error = result.ErrorMessage });

            return Results.Ok(new { success = true, data = result.Data });
        })
        .WithName("ConvertirUnidad")
        .WithDescription("Convierte una cantidad entre dos unidades de medida");

        // POST: api/conversiones
        api.MapPost("/", async (
            [FromServices] IConversionService service,
            [FromBody] ConversionUnidadDto dto) =>
        {
            var result = await service.CreateAsync(dto);
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data, message = result.SuccessMessage })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .RequireAuthorization(p => p.RequireRole(Roles.Admin, Roles.Gerente))
        .WithName("CreateConversion")
        .WithDescription("Crea una nueva conversión de unidad");

        // DELETE: api/conversiones/{id}
        api.MapDelete("/{id:int}", async (
            [FromServices] IConversionService service,
            int id) =>
        {
            var result = await service.DeleteAsync(id);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.SuccessMessage })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .RequireAuthorization(p => p.RequireRole(Roles.Admin, Roles.Gerente))
        .WithName("DeleteConversion")
        .WithDescription("Elimina una conversión de unidad");

        // POST: api/conversiones/cargar-json
        api.MapPost("/cargar-json", async (
            [FromServices] IConversionService service,
            [FromServices] IConversionLoaderService loader) =>
        {
            try
            {
                var antes = (await service.GetAllAsync()).Data?.Count ?? 0;
                await loader.CargarConversionesDesdeJsonAsync();
                var despues = (await service.GetAllAsync()).Data?.Count ?? 0;

                var data = new CargaConversionesResultDto
                {
                    Total = despues,
                    Creadas = Math.Max(0, despues - antes),
                    Omitidas = 0,
                    NoEncontradas = 0
                };

                return Results.Ok(new
                {
                    success = true,
                    data,
                    message = $"Conversiones cargadas. Nuevas: {data.Creadas}. Total: {data.Total}."
                });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { success = false, error = $"Error al cargar conversiones: {ex.Message}" });
            }
        })
        .RequireAuthorization(p => p.RequireRole(Roles.Admin, Roles.Gerente))
        .WithName("CargarConversionesJson")
        .WithDescription("Carga las conversiones predefinidas desde el archivo JSON sin duplicar");
    }
}
