using InventarioWeb.Application.Common;
using InventarioWeb.Core.DTOs;
using InventarioWeb.Core.Entities;
using InventarioWeb.Core.Mappings;

namespace InventarioWeb.Application.Services;

public class ConversionResultadoApiDto
{
    public bool Exito { get; set; }
    public decimal Resultado { get; set; }
    public decimal Factor { get; set; }
    public string Operacion { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
}

public class CargaConversionesResultDto
{
    public int Total { get; set; }
    public int Creadas { get; set; }
    public int Omitidas { get; set; }
    public int NoEncontradas { get; set; }
}

public interface IConversionService
{
    Task<Result<List<ConversionUnidadDto>>> GetAllAsync();
    Task<Result<List<ConversionUnidadDto>>> GetPorUnidadAsync(int unidadOrigenId);
    Task<Result<ConversionUnidadDto>> CreateAsync(ConversionUnidadDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<ConversionResultadoApiDto>> ConvertirAsync(int unidadOrigenId, int unidadDestinoId, decimal cantidad);
}

public class ConversionService : IConversionService
{
    private readonly IUnitOfWork _unitOfWork;

    public ConversionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<ConversionUnidadDto>>> GetAllAsync()
    {
        try
        {
            var conversiones = await _unitOfWork.Conversiones.GetConversionesConUnidadesAsync();
            var data = conversiones.Select(c => c.ToDto()).ToList();
            return Result<List<ConversionUnidadDto>>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<List<ConversionUnidadDto>>.Failure($"Error al obtener las conversiones: {ex.Message}");
        }
    }

    public async Task<Result<List<ConversionUnidadDto>>> GetPorUnidadAsync(int unidadOrigenId)
    {
        try
        {
            var conversiones = await _unitOfWork.Conversiones.GetConversionesPorUnidadOrigenAsync(unidadOrigenId);
            var data = conversiones.Select(c => c.ToDto()).ToList();
            return Result<List<ConversionUnidadDto>>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<List<ConversionUnidadDto>>.Failure($"Error al obtener las conversiones: {ex.Message}");
        }
    }

    public async Task<Result<ConversionUnidadDto>> CreateAsync(ConversionUnidadDto dto)
    {
        try
        {
            if (dto.UnidadOrigenId <= 0 || dto.UnidadDestinoId <= 0)
                return Result<ConversionUnidadDto>.Failure("Debe seleccionar la unidad origen y destino.");

            if (dto.UnidadOrigenId == dto.UnidadDestinoId)
                return Result<ConversionUnidadDto>.Failure("La unidad origen y destino no pueden ser iguales.");

            if (dto.Factor <= 0)
                return Result<ConversionUnidadDto>.Failure("El factor de conversión debe ser mayor a 0.");

            var origen = await _unitOfWork.UnidadesMedida.GetByIdAsync(dto.UnidadOrigenId);
            var destino = await _unitOfWork.UnidadesMedida.GetByIdAsync(dto.UnidadDestinoId);

            if (origen == null)
                return Result<ConversionUnidadDto>.Failure("La unidad origen no existe.");

            if (destino == null)
                return Result<ConversionUnidadDto>.Failure("La unidad destino no existe.");

            var existente = await _unitOfWork.Conversiones.GetConversionAsync(dto.UnidadOrigenId, dto.UnidadDestinoId);
            if (existente != null)
                return Result<ConversionUnidadDto>.Failure(
                    $"Ya existe una conversión de {origen.Abreviatura} a {destino.Abreviatura}.");

            var conversion = new ConversionUnidad
            {
                UnidadOrigenId = dto.UnidadOrigenId,
                UnidadDestinoId = dto.UnidadDestinoId,
                Factor = dto.Factor,
                Descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim(),
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            await _unitOfWork.Conversiones.AddAsync(conversion);
            await _unitOfWork.CompleteAsync();

            conversion.UnidadOrigen = origen;
            conversion.UnidadDestino = destino;

            return Result<ConversionUnidadDto>.Success(conversion.ToDto(), "Conversión creada exitosamente.");
        }
        catch (Exception ex)
        {
            return Result<ConversionUnidadDto>.Failure($"Error al crear la conversión: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            var conversion = await _unitOfWork.Conversiones.GetByIdAsync(id);
            if (conversion == null)
                return Result<bool>.Failure("La conversión no existe.");

            await _unitOfWork.Conversiones.DeleteAsync(conversion);
            await _unitOfWork.CompleteAsync();

            return Result<bool>.Success(true, "Conversión eliminada.");
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al eliminar la conversión: {ex.Message}");
        }
    }

    public async Task<Result<ConversionResultadoApiDto>> ConvertirAsync(int unidadOrigenId, int unidadDestinoId, decimal cantidad)
    {
        try
        {
            if (cantidad <= 0)
                return Result<ConversionResultadoApiDto>.Success(new ConversionResultadoApiDto
                {
                    Exito = false,
                    Mensaje = "Ingrese una cantidad válida"
                });

            if (unidadOrigenId == unidadDestinoId)
                return Result<ConversionResultadoApiDto>.Success(new ConversionResultadoApiDto
                {
                    Exito = true,
                    Resultado = cantidad,
                    Factor = 1,
                    Operacion = "igual",
                    Mensaje = "Misma unidad"
                });

            var destino = await _unitOfWork.UnidadesMedida.GetByIdAsync(unidadDestinoId);

            // Conversión directa: cantidad * factor
            var conversion = await _unitOfWork.Conversiones.GetConversionAsync(unidadOrigenId, unidadDestinoId);
            if (conversion != null)
            {
                var resultado = cantidad * conversion.Factor;
                return Result<ConversionResultadoApiDto>.Success(new ConversionResultadoApiDto
                {
                    Exito = true,
                    Resultado = Math.Round(resultado, 4),
                    Factor = conversion.Factor,
                    Operacion = "multiplicar",
                    Mensaje = $"1 = {conversion.Factor} {destino?.Abreviatura}"
                });
            }

            // Conversión inversa: cantidad / factor
            var inversa = await _unitOfWork.Conversiones.GetConversionAsync(unidadDestinoId, unidadOrigenId);
            if (inversa != null)
            {
                var factor = 1 / inversa.Factor;
                var resultado = cantidad / inversa.Factor;
                return Result<ConversionResultadoApiDto>.Success(new ConversionResultadoApiDto
                {
                    Exito = true,
                    Resultado = Math.Round(resultado, 4),
                    Factor = factor,
                    Operacion = "dividir",
                    Mensaje = $"1 = {factor} {destino?.Abreviatura}"
                });
            }

            return Result<ConversionResultadoApiDto>.Success(new ConversionResultadoApiDto
            {
                Exito = false,
                Mensaje = "No existe conversión entre estas unidades"
            });
        }
        catch (Exception ex)
        {
            return Result<ConversionResultadoApiDto>.Failure($"Error al convertir: {ex.Message}");
        }
    }
}
