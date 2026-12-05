namespace InventarioWeb.BlazorApp.Models;

public class ConversionUnidad
{
    public int Id { get; set; }
    public int UnidadOrigenId { get; set; }
    public string? UnidadOrigenNombre { get; set; }
    public string? UnidadOrigenAbreviatura { get; set; }
    public int UnidadDestinoId { get; set; }
    public string? UnidadDestinoNombre { get; set; }
    public string? UnidadDestinoAbreviatura { get; set; }
    public decimal Factor { get; set; }
    public string? Descripcion { get; set; }

    public string Ejemplo =>
        $"1 {UnidadOrigenAbreviatura} = {Factor.ToString("0.######")} {UnidadDestinoAbreviatura}";
}

public class ConversionUnidadRequest
{
    public int UnidadOrigenId { get; set; }
    public int UnidadDestinoId { get; set; }
    public decimal Factor { get; set; } = 1;
    public string? Descripcion { get; set; }
}

public class ConversionResultado
{
    public bool Exito { get; set; }
    public decimal Resultado { get; set; }
    public decimal Factor { get; set; }
    public string Operacion { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
}

public class CargaConversionesResult
{
    public int Total { get; set; }
    public int Creadas { get; set; }
    public int Omitidas { get; set; }
    public int NoEncontradas { get; set; }
}
