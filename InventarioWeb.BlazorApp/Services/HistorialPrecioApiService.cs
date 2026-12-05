using System.Globalization;
using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public class HistorialPrecioFiltro
{
    public string? Buscar { get; set; }
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public string? Usuario { get; set; }
    public int Pagina { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public interface IHistorialPrecioApiService
{
    Task<ApiResponse<HistorialPrecioPagina>> GetHistorialAsync(HistorialPrecioFiltro filtro);
}

public class HistorialPrecioApiService : IHistorialPrecioApiService
{
    private readonly ApiClient _api;

    public HistorialPrecioApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<HistorialPrecioPagina>> GetHistorialAsync(HistorialPrecioFiltro filtro)
    {
        var query = new List<string>
        {
            $"pagina={filtro.Pagina}",
            $"pageSize={filtro.PageSize}"
        };

        if (!string.IsNullOrWhiteSpace(filtro.Buscar))
            query.Add($"buscar={Uri.EscapeDataString(filtro.Buscar.Trim())}");

        if (filtro.Desde.HasValue)
            query.Add($"desde={filtro.Desde.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");

        if (filtro.Hasta.HasValue)
            query.Add($"hasta={filtro.Hasta.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");

        if (!string.IsNullOrWhiteSpace(filtro.Usuario))
            query.Add($"usuario={Uri.EscapeDataString(filtro.Usuario.Trim())}");

        return _api.GetAsync<HistorialPrecioPagina>($"api/historial-precios?{string.Join("&", query)}");
    }
}
