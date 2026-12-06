using InventarioWeb.Application.Common;
using InventarioWeb.Core.DTOs;
using InventarioWeb.Core.Mappings;

namespace InventarioWeb.Infrastructure.Services;

public interface IAlmacenService
{
    Task<Result<IEnumerable<AlmacenDto>>> GetAlmacenesAsync();
    Task<Result<AlmacenDto>> GetAlmacenByIdAsync(int id);
    Task<Result<IEnumerable<StockAlmacenDto>>> GetInventarioAsync(int almacenId);
    Task<Result<IEnumerable<ProductoVencimientoDto>>> GetVencimientosAsync(int? almacenId = null, int dias = 30);
    Task<Result<AlmacenDto>> CreateAlmacenAsync(AlmacenDto dto);
    Task<Result<AlmacenDto>> UpdateAlmacenAsync(int id, AlmacenDto dto);
    Task<Result> DeleteAlmacenAsync(int id);
}

public class AlmacenService : IAlmacenService
{
    private readonly IUnitOfWork _unitOfWork;

    public AlmacenService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IEnumerable<AlmacenDto>>> GetAlmacenesAsync()
    {
        try
        {
            var almacenes = await _unitOfWork.Almacenes.GetAllAsync();
            return Result<IEnumerable<AlmacenDto>>.Success(almacenes.Where(a => a.Activo).Select(a => a.ToDto()));
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<AlmacenDto>>.Failure($"Error al obtener almacenes: {ex.Message}");
        }
    }

    public async Task<Result<AlmacenDto>> GetAlmacenByIdAsync(int id)
    {
        try
        {
            var almacen = await _unitOfWork.Almacenes.GetAlmacenConStocksAsync(id);
            if (almacen == null)
                return Result<AlmacenDto>.Failure("Almacén no encontrado");

            return Result<AlmacenDto>.Success(almacen.ToDto());
        }
        catch (Exception ex)
        {
            return Result<AlmacenDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<StockAlmacenDto>>> GetInventarioAsync(int almacenId)
    {
        try
        {
            var stocks = await _unitOfWork.StockAlmacenes.GetStocksPorAlmacenAsync(almacenId);
            stocks = stocks.Where(s => s.Producto == null || s.Producto.Activo);
            return Result<IEnumerable<StockAlmacenDto>>.Success(stocks.Select(s => s.ToDto()));
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<StockAlmacenDto>>.Failure($"Error al obtener inventario: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<ProductoVencimientoDto>>> GetVencimientosAsync(int? almacenId = null, int dias = 30)
    {
        try
        {
            if (dias < 0) dias = 0;

            var stocks = await _unitOfWork.StockAlmacenes.GetStocksConProductoYAlmacenAsync();
            var hoy = DateTime.Today;
            var limite = hoy.AddDays(dias);

            var vencimientos = stocks
                .Where(s => s.Producto is not null && s.Almacen is not null)
                .Where(s => !almacenId.HasValue || almacenId.Value <= 0 || s.AlmacenId == almacenId.Value)
                .Where(s => s.Producto!.FechaCaducidad!.Value.Date <= limite)
                .Select(s =>
                {
                    var fecha = s.Producto!.FechaCaducidad!.Value.Date;
                    var diasRestantes = (fecha - hoy).Days;

                    return new ProductoVencimientoDto
                    {
                        ProductoId = s.ProductoId,
                        Codigo = s.Producto.Codigo,
                        Nombre = s.Producto.Nombre,
                        CategoriaNombre = s.Producto.Categoria?.Nombre,
                        UnidadAbreviatura = s.Producto.UnidadMedida?.Abreviatura,
                        AlmacenId = s.AlmacenId,
                        AlmacenNombre = s.Almacen!.Nombre,
                        AlmacenTipo = s.Almacen.Tipo,
                        StockActual = s.StockActual,
                        PrecioVentaMinorista = s.Producto.PrecioVentaMinorista,
                        FechaCaducidad = fecha,
                        DiasRestantes = diasRestantes,
                        Estado = diasRestantes < 0 ? "VENCIDO"
                            : diasRestantes <= dias ? "POR_VENCER"
                            : "VIGENTE"
                    };
                })
                .OrderBy(v => v.FechaCaducidad)
                .ThenBy(v => v.Nombre)
                .ToList();

            return Result<IEnumerable<ProductoVencimientoDto>>.Success(vencimientos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<ProductoVencimientoDto>>.Failure($"Error al obtener vencimientos: {ex.Message}");
        }
    }

    public async Task<Result<AlmacenDto>> CreateAlmacenAsync(AlmacenDto dto)
    {
        try
        {
            var almacen = dto.ToEntity();
            almacen.Activo = true;
            almacen.FechaCreacion = DateTime.Now;

            await _unitOfWork.Almacenes.AddAsync(almacen);
            await _unitOfWork.CompleteAsync();

            return Result<AlmacenDto>.Success(almacen.ToDto(), "Almacén creado exitosamente");
        }
        catch (Exception ex)
        {
            return Result<AlmacenDto>.Failure($"Error al crear almacén: {ex.Message}");
        }
    }

    public async Task<Result<AlmacenDto>> UpdateAlmacenAsync(int id, AlmacenDto dto)
    {
        try
        {
            var almacen = await _unitOfWork.Almacenes.GetByIdAsync(id);
            if (almacen == null)
                return Result<AlmacenDto>.Failure("Almacén no encontrado");

            dto.UpdateEntity(almacen);
            await _unitOfWork.Almacenes.UpdateAsync(almacen);
            await _unitOfWork.CompleteAsync();

            return Result<AlmacenDto>.Success(almacen.ToDto(), "Almacén actualizado exitosamente");
        }
        catch (Exception ex)
        {
            return Result<AlmacenDto>.Failure($"Error al actualizar almacén: {ex.Message}");
        }
    }

    public async Task<Result> DeleteAlmacenAsync(int id)
    {
        try
        {
            var almacen = await _unitOfWork.Almacenes.GetAlmacenConStocksAsync(id);
            if (almacen == null)
                return Result.Failure("Almacén no encontrado");

            if (almacen.Stocks != null && almacen.Stocks.Any(s => s.StockActual > 0))
                return Result.Failure("No se puede eliminar porque tiene productos con stock");

            almacen.Activo = false;
            almacen.FechaModificacion = DateTime.Now;
            await _unitOfWork.Almacenes.UpdateAsync(almacen);
            await _unitOfWork.CompleteAsync();

            return Result.Success("Almacén eliminado exitosamente");
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error al eliminar almacén: {ex.Message}");
        }
    }
}