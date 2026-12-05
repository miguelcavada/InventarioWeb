using System.ComponentModel.DataAnnotations;

namespace InventarioWeb.BlazorApp.Models;

public class HistorialPrecio
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string? ProductoCodigo { get; set; }
    public string? ProductoNombre { get; set; }
    public decimal? PrecioCostoAnterior { get; set; }
    public decimal? PrecioCostoNuevo { get; set; }
    public decimal PrecioVentaAnterior { get; set; }
    public decimal PrecioVentaNuevo { get; set; }
    public decimal VariacionCosto { get; set; }
    public decimal VariacionVenta { get; set; }
    public decimal PorcentajeVariacion { get; set; }
    public string? Motivo { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? UsuarioCambio { get; set; }
}

public class CambioPrecioRequest
{
    public int ProductoId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio de costo no puede ser negativo")]
    public decimal? PrecioCostoNuevo { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio minorista no puede ser negativo")]
    public decimal PrecioVentaMinoristaNuevo { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio mayorista no puede ser negativo")]
    public decimal? PrecioVentaMayoristaNuevo { get; set; }

    [StringLength(500)]
    public string? Motivo { get; set; }
}

public class HistorialPrecioPagina
{
    public List<HistorialPrecio> Items { get; set; } = new();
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
