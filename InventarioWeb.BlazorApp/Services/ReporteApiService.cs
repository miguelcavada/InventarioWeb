using System.Net.Http.Json;
using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IReporteApiService
{
    Task<ApiResponse<InventarioAlmacenReporte>> GetInventarioAlmacenAsync(int almacenId);
    Task<ApiResponse<InventarioDiarioReporte>> GetInventarioDiarioAsync(int almacenId, DateTime fecha);
    Task<ApiResponse<List<ProductoVencimiento>>> GetVencimientosAsync(int? almacenId = null, int dias = 30);
    Task<ApiResponse<ArchivoDescarga>> DescargarAsync(string url, string nombrePorDefecto);
}

/// <summary>
/// Consume los endpoints de reportes. Los archivos Excel/PDF se reciben como
/// bytes para conservar el encabezado Authorization del HttpClient.
/// </summary>
public class ReporteApiService : IReporteApiService
{
    private readonly ApiClient _api;
    private readonly HttpClient _http;

    public ReporteApiService(ApiClient api, HttpClient http)
    {
        _api = api;
        _http = http;
    }

    public Task<ApiResponse<InventarioAlmacenReporte>> GetInventarioAlmacenAsync(int almacenId) =>
        _api.GetAsync<InventarioAlmacenReporte>($"api/reportes/inventario-almacen/{almacenId}");

    public Task<ApiResponse<InventarioDiarioReporte>> GetInventarioDiarioAsync(int almacenId, DateTime fecha) =>
        _api.GetAsync<InventarioDiarioReporte>(
            $"api/reportes/inventario-diario/{almacenId}?fecha={fecha:yyyy-MM-dd}");

    public Task<ApiResponse<List<ProductoVencimiento>>> GetVencimientosAsync(int? almacenId = null, int dias = 30)
    {
        var url = $"api/reportes/vencimientos?dias={dias}";
        if (almacenId.HasValue && almacenId.Value > 0)
            url += $"&almacenId={almacenId.Value}";

        return _api.GetAsync<List<ProductoVencimiento>>(url);
    }

    public async Task<ApiResponse<ArchivoDescarga>> DescargarAsync(string url, string nombrePorDefecto)
    {
        try
        {
            using var response = await _http.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                string? error = null;

                try
                {
                    var body = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
                    error = body?.Error;
                }
                catch
                {
                    // La respuesta de error no era JSON.
                }

                return new ApiResponse<ArchivoDescarga>
                {
                    Success = false,
                    Error = error ?? $"Error {(int)response.StatusCode} ({response.ReasonPhrase})"
                };
            }

            var contenido = await response.Content.ReadAsByteArrayAsync();
            var nombre = response.Content.Headers.ContentDisposition?.FileNameStar
                         ?? response.Content.Headers.ContentDisposition?.FileName
                         ?? nombrePorDefecto;

            return new ApiResponse<ArchivoDescarga>
            {
                Success = true,
                Data = new ArchivoDescarga
                {
                    Contenido = contenido,
                    Nombre = nombre.Trim('"'),
                    ContentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream"
                }
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<ArchivoDescarga>
            {
                Success = false,
                Error = $"No se pudo descargar el reporte: {ex.Message}"
            };
        }
    }
}
