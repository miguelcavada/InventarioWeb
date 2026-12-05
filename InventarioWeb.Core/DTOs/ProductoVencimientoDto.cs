namespace InventarioWeb.Core.DTOs;

/// <summary>
/// Producto con fecha de caducidad y el stock que tiene en un almacén o punto de venta.
/// </summary>
public class ProductoVencimientoDto
{
    public int ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? CategoriaNombre { get; set; }
    public string? UnidadAbreviatura { get; set; }

    public int AlmacenId { get; set; }
    public string AlmacenNombre { get; set; } = string.Empty;
    public string? AlmacenTipo { get; set; }

    public int StockActual { get; set; }
    public decimal PrecioVentaMinorista { get; set; }
    public DateTime FechaCaducidad { get; set; }

    /// <summary>Días que faltan para la caducidad. Negativo si ya venció.</summary>
    public int DiasRestantes { get; set; }

    /// <summary>VENCIDO, POR_VENCER o VIGENTE.</summary>
    public string Estado { get; set; } = string.Empty;

    public decimal ValorInventario => StockActual * PrecioVentaMinorista;
}
