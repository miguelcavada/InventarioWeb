using System.ComponentModel.DataAnnotations;

namespace InventarioWeb.BlazorApp.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código es obligatorio")]
    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descripcion { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio de costo no puede ser negativo")]
    public decimal? PrecioCosto { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio minorista no puede ser negativo")]
    public decimal PrecioVentaMinorista { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio mayorista no puede ser negativo")]
    public decimal? PrecioVentaMayorista { get; set; }

    public DateTime? FechaCaducidad { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría")]
    public int CategoriaId { get; set; }
    public string? CategoriaNombre { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una unidad de medida")]
    public int UnidadMedidaId { get; set; }
    public string? UnidadMedidaNombre { get; set; }
    public string? UnidadMedidaAbreviatura { get; set; }

    public DateTime FechaCreacion { get; set; }
    public bool Activo { get; set; } = true;
    public int StockTotal { get; set; }
    public int StockMinimoTotal { get; set; }
    public decimal? MargenGananciaMinorista { get; set; }
    public decimal? MargenGananciaMayorista { get; set; }
    public decimal? ValorInventario { get; set; }
    public List<StockAlmacen>? Stocks { get; set; }
}
