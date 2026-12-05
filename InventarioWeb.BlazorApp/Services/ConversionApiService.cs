using System.Globalization;
using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IConversionApiService
{
    Task<ApiResponse<List<ConversionUnidad>>> GetConversionesAsync();
    Task<ApiResponse<List<ConversionUnidad>>> GetPorUnidadAsync(int unidadOrigenId);
    Task<ApiResponse<ConversionUnidad>> CreateConversionAsync(ConversionUnidadRequest request);
    Task<ApiResponse<object>> DeleteConversionAsync(int id);
    Task<ApiResponse<ConversionResultado>> ConvertirAsync(int unidadOrigenId, int unidadDestinoId, decimal cantidad);
    Task<ApiResponse<CargaConversionesResult>> CargarDesdeJsonAsync();
}

public class ConversionApiService : IConversionApiService
{
    private readonly ApiClient _api;

    public ConversionApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<ConversionUnidad>>> GetConversionesAsync() =>
        _api.GetAsync<List<ConversionUnidad>>("api/conversiones");

    public Task<ApiResponse<List<ConversionUnidad>>> GetPorUnidadAsync(int unidadOrigenId) =>
        _api.GetAsync<List<ConversionUnidad>>($"api/conversiones/por-unidad/{unidadOrigenId}");

    public Task<ApiResponse<ConversionUnidad>> CreateConversionAsync(ConversionUnidadRequest request) =>
        _api.PostAsync<ConversionUnidad>("api/conversiones", request);

    public Task<ApiResponse<object>> DeleteConversionAsync(int id) =>
        _api.DeleteAsync($"api/conversiones/{id}");

    public Task<ApiResponse<ConversionResultado>> ConvertirAsync(int unidadOrigenId, int unidadDestinoId, decimal cantidad)
    {
        var url = $"api/conversiones/convertir?unidadOrigenId={unidadOrigenId}" +
                  $"&unidadDestinoId={unidadDestinoId}" +
                  $"&cantidad={cantidad.ToString(CultureInfo.InvariantCulture)}";
        return _api.GetAsync<ConversionResultado>(url);
    }

    public Task<ApiResponse<CargaConversionesResult>> CargarDesdeJsonAsync() =>
        _api.PostAsync<CargaConversionesResult>("api/conversiones/cargar-json", new { });
}
