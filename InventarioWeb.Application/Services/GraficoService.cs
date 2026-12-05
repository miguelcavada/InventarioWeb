using InventarioWeb.Application.Common;
using InventarioWeb.Core.Entities;

namespace InventarioWeb.Application.Services;

public class ResumenInventarioDto
{
    public int StockNormal { get; set; }
    public int StockBajo { get; set; }
    public int SinStock { get; set; }
    public int Inactivos { get; set; }
}

public class CategoriaGraficoDto
{
    public string Categoria { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Valor { get; set; }
}

public class AlmacenGraficoDto
{
    public string Almacen { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int StockTotal { get; set; }
    public int StockBajo { get; set; }
    public decimal Valor { get; set; }
}

public class MovimientosMesDto
{
    public List<string> Labels { get; set; } = new();
    public List<decimal> Entradas { get; set; } = new();
    public List<decimal> Salidas { get; set; } = new();
}

public class TopProductoGraficoDto
{
    public string Producto { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal CantidadTotal { get; set; }
    public int VecesMovido { get; set; }
}

public interface IGraficoService
{
    Task<Result<ResumenInventarioDto>> GetResumenInventarioAsync();
    Task<Result<IEnumerable<CategoriaGraficoDto>>> GetProductosPorCategoriaAsync();
    Task<Result<IEnumerable<AlmacenGraficoDto>>> GetStockPorAlmacenAsync();
    Task<Result<MovimientosMesDto>> GetMovimientosPorMesAsync(int anio);
    Task<Result<IEnumerable<TopProductoGraficoDto>>> GetTopProductosAsync(int top = 10);
}

public class GraficoService : IGraficoService
{
    private readonly IUnitOfWork _unitOfWork;

    public GraficoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ResumenInventarioDto>> GetResumenInventarioAsync()
    {
        try
        {
            var productos = (await _unitOfWork.Productos.GetProductosConCategoriaAsync()).ToList();

            var data = new ResumenInventarioDto
            {
                StockNormal = productos.Count(p =>
                    p.Activo &&
                    p.Stocks.Sum(s => s.StockActual) > p.Stocks.Sum(s => s.StockMinimo)),
                StockBajo = productos.Count(p =>
                    p.Activo &&
                    p.Stocks.Sum(s => s.StockActual) <= p.Stocks.Sum(s => s.StockMinimo) &&
                    p.Stocks.Sum(s => s.StockActual) > 0),
                SinStock = productos.Count(p =>
                    p.Activo &&
                    p.Stocks.Sum(s => s.StockActual) == 0),
                Inactivos = productos.Count(p => !p.Activo)
            };

            return Result<ResumenInventarioDto>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<ResumenInventarioDto>.Failure($"Error al obtener el resumen del inventario: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<CategoriaGraficoDto>>> GetProductosPorCategoriaAsync()
    {
        try
        {
            var categorias = (await _unitOfWork.Categorias.GetCategoriasConProductosAsync()).ToList();
            var productos = (await _unitOfWork.Productos.GetProductosConCategoriaAsync()).ToList();

            var data = categorias
                .Where(c => c.Activo)
                .Select(c =>
                {
                    var productosCategoria = productos
                        .Where(p => p.CategoriaId == c.Id && p.Activo)
                        .ToList();

                    return new CategoriaGraficoDto
                    {
                        Categoria = c.Nombre,
                        Cantidad = productosCategoria.Count,
                        Valor = productosCategoria.Sum(p =>
                            p.Stocks.Sum(s => s.StockActual) * (p.PrecioCosto ?? 0))
                    };
                })
                .OrderByDescending(x => x.Cantidad)
                .ThenBy(x => x.Categoria)
                .ToList();

            return Result<IEnumerable<CategoriaGraficoDto>>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoriaGraficoDto>>.Failure($"Error al obtener productos por categoría: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<AlmacenGraficoDto>>> GetStockPorAlmacenAsync()
    {
        try
        {
            var almacenes = (await _unitOfWork.Almacenes.GetAlmacenesActivosAsync()).ToList();
            var stocks = (await _unitOfWork.StockAlmacenes.GetAllAsync()).ToList();
            var productos = (await _unitOfWork.Productos.GetAllAsync()).ToDictionary(p => p.Id);

            var data = almacenes.Select(a =>
            {
                var stocksAlmacen = stocks
                    .Where(s => s.AlmacenId == a.Id)
                    .ToList();

                return new AlmacenGraficoDto
                {
                    Almacen = a.Nombre,
                    Tipo = a.Tipo ?? string.Empty,
                    StockTotal = stocksAlmacen.Sum(s => s.StockActual),
                    StockBajo = stocksAlmacen.Count(s => s.StockActual <= s.StockMinimo && s.StockActual > 0),
                    Valor = stocksAlmacen.Sum(s =>
                    {
                        productos.TryGetValue(s.ProductoId, out var producto);
                        return s.StockActual * (producto?.PrecioCosto ?? 0);
                    })
                };
            }).ToList();

            return Result<IEnumerable<AlmacenGraficoDto>>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<AlmacenGraficoDto>>.Failure($"Error al obtener stock por almacén: {ex.Message}");
        }
    }

    public async Task<Result<MovimientosMesDto>> GetMovimientosPorMesAsync(int anio)
    {
        try
        {
            if (anio <= 0) anio = DateTime.Now.Year;

            var movimientos = (await _unitOfWork.Movimientos.GetAllAsync()).ToList();

            static decimal TotalMovimiento(Movimiento m) =>
                m.Detalles?.Sum(d => d.Cantidad * d.PrecioUnitario) ?? 0;

            var entradas = movimientos
                .Where(m => m.Tipo == "ENTRADA" && m.FechaMovimiento.Year == anio)
                .GroupBy(m => m.FechaMovimiento.Month)
                .ToDictionary(g => g.Key, g => g.Sum(TotalMovimiento));

            var salidas = movimientos
                .Where(m => m.Tipo == "SALIDA" && m.FechaMovimiento.Year == anio)
                .GroupBy(m => m.FechaMovimiento.Month)
                .ToDictionary(g => g.Key, g => g.Sum(TotalMovimiento));

            var labels = new[] { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };

            var data = new MovimientosMesDto
            {
                Labels = labels.ToList(),
                Entradas = Enumerable.Range(1, 12)
                    .Select(m => entradas.GetValueOrDefault(m))
                    .ToList(),
                Salidas = Enumerable.Range(1, 12)
                    .Select(m => salidas.GetValueOrDefault(m))
                    .ToList()
            };

            return Result<MovimientosMesDto>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<MovimientosMesDto>.Failure($"Error al obtener movimientos por mes: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<TopProductoGraficoDto>>> GetTopProductosAsync(int top = 10)
    {
        try
        {
            if (top <= 0) top = 10;

            var movimientos = (await _unitOfWork.Movimientos.GetAllAsync()).ToList();
            var productos = (await _unitOfWork.Productos.GetAllAsync()).ToDictionary(p => p.Id);

            var agrupados = movimientos
                .Where(m => m.Detalles != null)
                .SelectMany(m => m.Detalles!)
                .GroupBy(d => d.ProductoId)
                .Select(g => new
                {
                    ProductoId = g.Key,
                    CantidadTotal = g.Sum(d => d.Cantidad),
                    VecesMovido = g.Count()
                })
                .OrderByDescending(x => x.CantidadTotal)
                .Take(top)
                .ToList();

            var data = agrupados.Select(x =>
            {
                productos.TryGetValue(x.ProductoId, out var producto);

                return new TopProductoGraficoDto
                {
                    Producto = producto?.Nombre ?? "Desconocido",
                    Codigo = producto?.Codigo ?? "N/A",
                    CantidadTotal = x.CantidadTotal,
                    VecesMovido = x.VecesMovido
                };
            }).ToList();

            return Result<IEnumerable<TopProductoGraficoDto>>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<TopProductoGraficoDto>>.Failure($"Error al obtener los productos más movidos: {ex.Message}");
        }
    }
}
