using InventarioWeb.Core.Entities;

namespace InventarioWeb.Application.Common;

/// <summary>
/// Resuelve el precio vigente (el activo en la tabla de productos) que debe
/// registrarse en un movimiento. El histórico de precios conserva las fechas de
/// cada cambio, pero la operación siempre se registra con el precio actual.
/// </summary>
public static class PrecioVigenteResolver
{
    public const string TipoPrecioMinorista = "MINORISTA";
    public const string TipoPrecioMayorista = "MAYORISTA";

    /// <summary>
    /// Precio a registrar en un movimiento de entrada, salida o traslado.
    /// Devuelve <c>null</c> cuando el tipo de movimiento no es válido.
    /// </summary>
    public static decimal? Resolver(Producto producto, string? tipo, string? motivoSalida = null, string? tipoPrecio = null)
    {
        if (producto is null)
            return null;

        return tipo?.Trim().ToUpperInvariant() switch
        {
            "ENTRADA" => CostoOMinorista(producto),
            "SALIDA" => EsVenta(motivoSalida)
                ? PrecioVenta(producto, tipoPrecio)
                : CostoOMinorista(producto),
            "TRASLADO" => CostoOMinorista(producto),
            _ => null
        };
    }

    /// <summary>Precio vigente para una consignación: venta minorista actual.</summary>
    public static decimal ResolverConsignacion(Producto producto) => producto.PrecioVentaMinorista;

    private static bool EsVenta(string? motivoSalida) =>
        string.Equals(motivoSalida?.Trim(), "VENTA", StringComparison.OrdinalIgnoreCase);

    private static decimal CostoOMinorista(Producto producto) =>
        producto.PrecioCosto is > 0 ? producto.PrecioCosto.Value : producto.PrecioVentaMinorista;

    private static decimal PrecioVenta(Producto producto, string? tipoPrecio) =>
        string.Equals(tipoPrecio?.Trim(), TipoPrecioMayorista, StringComparison.OrdinalIgnoreCase)
            && producto.PrecioVentaMayorista is > 0
            ? producto.PrecioVentaMayorista.Value
            : producto.PrecioVentaMinorista;
}
