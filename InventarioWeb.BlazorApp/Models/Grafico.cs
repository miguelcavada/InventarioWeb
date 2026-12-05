namespace InventarioWeb.BlazorApp.Models;

public class ResumenInventarioGrafico
{
    public int StockNormal { get; set; }
    public int StockBajo { get; set; }
    public int SinStock { get; set; }
    public int Inactivos { get; set; }
}

public class CategoriaGrafico
{
    public string Categoria { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Valor { get; set; }
}

public class AlmacenGrafico
{
    public string Almacen { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int StockTotal { get; set; }
    public int StockBajo { get; set; }
    public decimal Valor { get; set; }
}

public class MovimientosMesGrafico
{
    public List<string> Labels { get; set; } = new();
    public List<decimal> Entradas { get; set; } = new();
    public List<decimal> Salidas { get; set; } = new();
}

public class TopProductoGrafico
{
    public string Producto { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal CantidadTotal { get; set; }
    public int VecesMovido { get; set; }
}
