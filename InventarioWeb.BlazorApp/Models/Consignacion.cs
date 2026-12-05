using System.ComponentModel.DataAnnotations;

namespace InventarioWeb.BlazorApp.Models;

public class Consignacion
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El número de consignación es obligatorio")]
    public string NumeroConsignacion { get; set; } = string.Empty;

    public DateTime FechaEntrega { get; set; } = DateTime.Now;
    public DateTime? FechaDevolucion { get; set; }
    public string Estado { get; set; } = "PENDIENTE";

    [Required(ErrorMessage = "El vendedor es obligatorio")]
    public string VendedorNombre { get; set; } = string.Empty;

    public string? VendedorContacto { get; set; }
    public string? VendedorTelefono { get; set; }
    public string? Observaciones { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un almacén")]
    public int AlmacenOrigenId { get; set; }
    public string? AlmacenOrigenNombre { get; set; }
    public int TotalProductos { get; set; }
    public int TotalVendidos { get; set; }
    public int TotalDevueltos { get; set; }
    public decimal TotalValor { get; set; }
    public decimal TotalVendidoValor { get; set; }
    public List<ConsignacionDetalle> Detalles { get; set; } = new();
}

public class ConsignacionDetalle
{
    public int Id { get; set; }
    public int ConsignacionId { get; set; }
    public int ProductoId { get; set; }
    public string? ProductoNombre { get; set; }
    public string? ProductoCodigo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int CantidadEntregada { get; set; }

    public int CantidadVendida { get; set; }
    public int CantidadDevuelta { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int Pendiente { get; set; }
    public decimal SubtotalVendido { get; set; }
}

public class RegistrarVentaRequest
{
    public int ConsignacionDetalleId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int CantidadVendida { get; set; }
}

public class RegistrarDevolucionRequest
{
    public int ConsignacionDetalleId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int CantidadDevuelta { get; set; }
}
