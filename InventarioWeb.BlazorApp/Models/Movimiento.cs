using System.ComponentModel.DataAnnotations;

namespace InventarioWeb.BlazorApp.Models;

public class Movimiento
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de documento es obligatorio")]
    public string NumeroDocumento { get; set; } = string.Empty;

    public string? Observacion { get; set; }
    public DateTime FechaMovimiento { get; set; } = DateTime.Now;
    public string? MotivoSalida { get; set; }
    public string TipoPrecio { get; set; } = "MINORISTA";
    public decimal Total { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un almacén")]
    public int AlmacenOrigenId { get; set; }
    public string? AlmacenOrigenNombre { get; set; }
    public int? AlmacenDestinoId { get; set; }
    public string? AlmacenDestinoNombre { get; set; }
    public List<MovimientoDetalle> Detalles { get; set; } = new();
}

public class MovimientoDetalle
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto")]
    public int ProductoId { get; set; }
    public string? ProductoNombre { get; set; }
    public string? ProductoCodigo { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public decimal Cantidad { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo")]
    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }
}

public class PrecioProducto
{
    public decimal Precio { get; set; }
    public string Unidad { get; set; } = string.Empty;
    public int StockActual { get; set; }
}

public class ProductoStock
{
    public int ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal? PrecioCosto { get; set; }
    public decimal PrecioVentaMinorista { get; set; }
    public decimal? PrecioVentaMayorista { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public string? UnidadAbreviatura { get; set; }
    public string? CategoriaNombre { get; set; }

    public string Display => $"{Codigo} - {Nombre} (Stock: {StockActual})";
}
