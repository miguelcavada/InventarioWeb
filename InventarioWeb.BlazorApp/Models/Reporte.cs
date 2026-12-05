namespace InventarioWeb.BlazorApp.Models;

public class InventarioAlmacenReporte
{
    public int AlmacenId { get; set; }
    public string AlmacenNombre { get; set; } = string.Empty;
    public string AlmacenTipo { get; set; } = string.Empty;
    public List<StockAlmacen> Stocks { get; set; } = new();
}

public class InventarioDiarioReporte
{
    public int AlmacenId { get; set; }
    public string AlmacenNombre { get; set; } = string.Empty;
    public string AlmacenTipo { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public List<InventarioDiarioResumen> Resumen { get; set; } = new();
}

public class InventarioDiarioResumen
{
    public int ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Producto { get; set; } = string.Empty;
    public string Unidad { get; set; } = string.Empty;
    public int ExistenciaInicial { get; set; }
    public int Entradas { get; set; }
    public int Ventas { get; set; }
    public int Mermas { get; set; }
    public int Devoluciones { get; set; }
    public int OtrasSalidas { get; set; }
    public int Salidas { get; set; }
    public int ExistenciaFinal { get; set; }
    public decimal PrecioMinorista { get; set; }
    public decimal? PrecioMayorista { get; set; }
    public decimal ValorInventario { get; set; }
    public decimal ValorVentas { get; set; }
}

public class ProductoVencimiento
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
    public int DiasRestantes { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal ValorInventario { get; set; }
}

/// <summary>
/// Contenido binario de un reporte listo para descargarse en el navegador.
/// </summary>
public class ArchivoDescarga
{
    public byte[] Contenido { get; set; } = Array.Empty<byte>();
    public string Nombre { get; set; } = "reporte";
    public string ContentType { get; set; } = "application/octet-stream";
}
