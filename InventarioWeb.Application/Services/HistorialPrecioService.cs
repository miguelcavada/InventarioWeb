using InventarioWeb.Application.Common;
using InventarioWeb.Core.DTOs;
using InventarioWeb.Core.Mappings;

namespace InventarioWeb.Application.Services;

public class HistorialPrecioFiltro
{
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public string? Usuario { get; set; }
    public string? Buscar { get; set; }
    public int Pagina { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class HistorialPrecioPaginaDto
{
    public List<HistorialPrecioDto> Items { get; set; } = new();
    public int PaginaActual { get; set; } = 1;
    public int TotalPaginas { get; set; }
    public int TotalRegistros { get; set; }
    public int PageSize { get; set; } = 20;

    public int TotalCambios { get; set; }
    public int CambiosHoy { get; set; }
    public int CambiosMes { get; set; }
    public int Aumentos { get; set; }
    public int Disminuciones { get; set; }

    public List<string> Usuarios { get; set; } = new();
}

public interface IHistorialPrecioService
{
    Task<Result<HistorialPrecioPaginaDto>> GetHistorialAsync(HistorialPrecioFiltro filtro);
}

public class HistorialPrecioService : IHistorialPrecioService
{
    private readonly IUnitOfWork _unitOfWork;

    public HistorialPrecioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<HistorialPrecioPaginaDto>> GetHistorialAsync(HistorialPrecioFiltro filtro)
    {
        try
        {
            var historial = (await _unitOfWork.HistorialPrecios
                    .GetHistorialCompletoAsync(filtro.Desde, filtro.Hasta, filtro.Usuario))
                .Select(h => h.ToDto())
                .ToList();

            // Filtro de búsqueda por nombre o código de producto (igual que el MVC).
            if (!string.IsNullOrWhiteSpace(filtro.Buscar))
            {
                var buscar = filtro.Buscar.Trim();
                historial = historial
                    .Where(h =>
                        (h.ProductoNombre?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (h.ProductoCodigo?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();
            }

            // Usuarios distintos para el filtro (sobre todo el historial, sin filtros).
            var todos = (await _unitOfWork.HistorialPrecios.GetHistorialCompletoAsync())
                .Select(h => h.UsuarioCambio)
                .Where(u => !string.IsNullOrWhiteSpace(u))
                .Select(u => u!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(u => u)
                .ToList();

            var pageSize = filtro.PageSize <= 0 ? 20 : Math.Min(filtro.PageSize, 100);
            var totalRegistros = historial.Count;
            var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize);
            var pagina = filtro.Pagina <= 0 ? 1 : filtro.Pagina;

            if (totalPaginas > 0 && pagina > totalPaginas) pagina = totalPaginas;
            if (pagina < 1) pagina = 1;

            var data = new HistorialPrecioPaginaDto
            {
                Items = historial
                    .Skip((pagina - 1) * pageSize)
                    .Take(pageSize)
                    .ToList(),
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros,
                PageSize = pageSize,
                TotalCambios = historial.Count,
                CambiosHoy = historial.Count(h => h.FechaCambio.Date == DateTime.Today),
                CambiosMes = historial.Count(h =>
                    h.FechaCambio.Month == DateTime.Now.Month &&
                    h.FechaCambio.Year == DateTime.Now.Year),
                Aumentos = historial.Count(h => h.VariacionVenta > 0),
                Disminuciones = historial.Count(h => h.VariacionVenta < 0),
                Usuarios = todos
            };

            return Result<HistorialPrecioPaginaDto>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<HistorialPrecioPaginaDto>.Failure($"Error al obtener el historial de precios: {ex.Message}");
        }
    }
}
