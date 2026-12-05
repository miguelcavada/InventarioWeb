using InventarioWeb.Core.DTOs;
using InventarioWeb.Core.Entities;
using InventarioWeb.Core.Interfaces;
using InventarioWeb.Core.Mappings;
using InventarioWeb.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventarioWeb.Api.Endpoints;

public static class ReportesEndpoints
{
    public static void MapReportesEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/reportes")
            .RequireAuthorization()
            .WithTags("Reportes")
            .WithOpenApi();

        // ===== PRODUCTOS =====
        api.MapGet("/productos/excel", async (
            [FromServices] IUnitOfWork unitOfWork,
            [FromServices] IReportService reportService) =>
        {
            var productos = await unitOfWork.Productos.GetProductosConCategoriaAsync();
            var bytes = reportService.GenerarExcelProductos(productos);
            return Results.File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Productos_{DateTime.Now:yyyyMMdd}.xlsx");
        })
        .WithName("ExportarProductosExcel")
        .WithDescription("Exporta productos a Excel");

        api.MapGet("/productos/pdf", async (
            [FromServices] IUnitOfWork unitOfWork,
            [FromServices] IReportService reportService) =>
        {
            var productos = await unitOfWork.Productos.GetProductosConCategoriaAsync();
            var bytes = reportService.GenerarPdfProductos(productos);
            return Results.File(bytes, "application/pdf", $"Productos_{DateTime.Now:yyyyMMdd}.pdf");
        })
        .WithName("ExportarProductosPdf")
        .WithDescription("Exporta productos a PDF");

        // ===== STOCK BAJO =====
        api.MapGet("/stock-bajo/excel", async (
            [FromServices] IUnitOfWork unitOfWork,
            [FromServices] IReportService reportService) =>
        {
            var productos = await unitOfWork.Productos.GetProductosStockBajoAsync();
            var bytes = reportService.GenerarExcelStockBajo(productos);
            return Results.File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"StockBajo_{DateTime.Now:yyyyMMdd}.xlsx");
        })
        .WithName("ExportarStockBajoExcel")
        .WithDescription("Exporta productos con stock bajo a Excel");

        api.MapGet("/stock-bajo/pdf", async (
            [FromServices] IUnitOfWork unitOfWork,
            [FromServices] IReportService reportService) =>
        {
            var productos = await unitOfWork.Productos.GetProductosStockBajoAsync();
            var bytes = reportService.GenerarPdfStockBajo(productos);
            return Results.File(bytes, "application/pdf", $"StockBajo_{DateTime.Now:yyyyMMdd}.pdf");
        })
        .WithName("ExportarStockBajoPdf")
        .WithDescription("Exporta productos con stock bajo a PDF");

        // ===== MOVIMIENTOS =====
        api.MapGet("/movimientos/excel", async (
            [FromServices] IReportService reportService,
            [FromQuery] string tipo = "TODOS",
            [FromQuery] DateTime? desde = null,
            [FromQuery] DateTime? hasta = null) =>
        {
            var bytes = await reportService.GenerarExcelMovimientosAsync(tipo, desde, hasta);
            return Results.File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Movimientos_{DateTime.Now:yyyyMMdd}.xlsx");
        })
        .WithName("ExportarMovimientosExcel")
        .WithDescription("Exporta movimientos a Excel con filtros opcionales");

        api.MapGet("/movimientos/pdf", async (
            [FromServices] IReportService reportService,
            [FromQuery] string tipo = "TODOS",
            [FromQuery] DateTime? desde = null,
            [FromQuery] DateTime? hasta = null) =>
        {
            var bytes = await reportService.GenerarPdfMovimientosAsync(tipo, desde, hasta);
            return Results.File(bytes, "application/pdf", $"Movimientos_{DateTime.Now:yyyyMMdd}.pdf");
        })
        .WithName("ExportarMovimientosPdf")
        .WithDescription("Exporta movimientos a PDF con filtros opcionales");

        api.MapGet("/movimientos/{id:int}/pdf", async (
            [FromServices] IUnitOfWork unitOfWork,
            [FromServices] IReportService reportService,
            int id) =>
        {
            var movimiento = await unitOfWork.Movimientos.GetMovimientoConDetallesAsync(id);
            if (movimiento is null)
                return Results.NotFound(new { success = false, error = "Movimiento no encontrado." });

            var bytes = reportService.GenerarPdfMovimiento(movimiento);
            return Results.File(bytes, "application/pdf", $"Movimiento_{movimiento.NumeroDocumento}.pdf");
        })
        .WithName("ExportarMovimientoPdf")
        .WithDescription("Exporta un movimiento individual a PDF");

        // ===== INVENTARIO ACTUAL POR ALMACÉN =====
        api.MapGet("/inventario-almacen/{id:int}", async (
            [FromServices] IUnitOfWork unitOfWork,
            int id) =>
        {
            var almacen = await unitOfWork.Almacenes.GetAlmacenConStocksAsync(id);
            if (almacen is null)
                return Results.NotFound(new { success = false, error = "Almacén no encontrado." });

            var stocks = almacen.Stocks?
                .Select(s => s.ToDto())
                .OrderBy(s => s.ProductoNombre)
                .ToList() ?? new List<StockAlmacenDto>();

            return Results.Ok(new
            {
                success = true,
                data = new
                {
                    almacenId = almacen.Id,
                    almacenNombre = almacen.Nombre,
                    almacenTipo = almacen.Tipo,
                    stocks
                }
            });
        })
        .WithName("GetReporteInventarioAlmacen")
        .WithDescription("Obtiene el inventario actual de un almacén para reportes");

        api.MapGet("/inventario-almacen/{id:int}/excel", async (
            [FromServices] IReportService reportService,
            int id) =>
        {
            try
            {
                var bytes = await reportService.GenerarExcelInventarioAlmacenAsync(id);
                return Results.File(bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Inventario_{id}_{DateTime.Now:yyyyMMdd}.xlsx");
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { success = false, error = ex.Message });
            }
        })
        .WithName("ExportarInventarioAlmacenExcel")
        .WithDescription("Exporta el inventario actual de un almacén a Excel");

        api.MapGet("/inventario-almacen/{id:int}/pdf", async (
            [FromServices] IReportService reportService,
            int id) =>
        {
            try
            {
                var bytes = await reportService.GenerarPdfInventarioAlmacenAsync(id);
                return Results.File(bytes, "application/pdf",
                    $"Inventario_{id}_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { success = false, error = ex.Message });
            }
        })
        .WithName("ExportarInventarioAlmacenPdf")
        .WithDescription("Exporta el inventario actual de un almacén a PDF");

        // ===== INVENTARIO DIARIO =====
        api.MapGet("/inventario-diario/{almacenId:int}", async (
            [FromServices] IUnitOfWork unitOfWork,
            int almacenId,
            [FromQuery] DateTime? fecha = null) =>
        {
            var almacen = await unitOfWork.Almacenes.GetAlmacenConStocksAsync(almacenId);
            if (almacen is null)
                return Results.NotFound(new { success = false, error = "Almacén no encontrado." });

            var fechaReporte = fecha ?? DateTime.Today;
            var resumen = await ConstruirInventarioDiarioAsync(unitOfWork, almacen, fechaReporte);

            return Results.Ok(new
            {
                success = true,
                data = new
                {
                    almacenId = almacen.Id,
                    almacenNombre = almacen.Nombre,
                    almacenTipo = almacen.Tipo,
                    fecha = fechaReporte.Date,
                    resumen
                }
            });
        })
        .WithName("GetReporteInventarioDiario")
        .WithDescription("Obtiene el resumen de inventario diario de un almacén");

        api.MapGet("/inventario-diario/{almacenId:int}/excel", async (
            [FromServices] IReportService reportService,
            int almacenId,
            [FromQuery] DateTime? fecha = null) =>
        {
            var fechaReporte = fecha ?? DateTime.Today;
            try
            {
                var bytes = await reportService.GenerarExcelInventarioDiarioAsync(almacenId, fechaReporte);
                return Results.File(bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"InventarioDiario_{almacenId}_{fechaReporte:yyyyMMdd}.xlsx");
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { success = false, error = ex.Message });
            }
        })
        .WithName("ExportarInventarioDiarioExcel")
        .WithDescription("Exporta el inventario diario de un almacén a Excel");

        api.MapGet("/inventario-diario/{almacenId:int}/pdf", async (
            [FromServices] IReportService reportService,
            int almacenId,
            [FromQuery] DateTime? fecha = null) =>
        {
            var fechaReporte = fecha ?? DateTime.Today;
            try
            {
                var bytes = await reportService.GenerarPdfInventarioDiarioAsync(almacenId, fechaReporte);
                return Results.File(bytes, "application/pdf",
                    $"InventarioDiario_{almacenId}_{fechaReporte:yyyyMMdd}.pdf");
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { success = false, error = ex.Message });
            }
        })
        .WithName("ExportarInventarioDiarioPdf")
        .WithDescription("Exporta el inventario diario de un almacén a PDF");

        // ===== PRÓXIMOS A VENCER =====
        api.MapGet("/vencimientos", async (
            [FromServices] IAlmacenService almacenService,
            [FromQuery] int? almacenId = null,
            [FromQuery] int dias = 30) =>
        {
            var result = await almacenService.GetVencimientosAsync(almacenId, dias);
            return result.IsSuccess
                ? Results.Ok(new { success = true, data = result.Data })
                : Results.BadRequest(new { success = false, error = result.ErrorMessage });
        })
        .WithName("GetProductosProximosAVencer")
        .WithDescription("Obtiene los productos próximos a vencer (o ya vencidos) por almacén");

        api.MapGet("/vencimientos/excel", async (
            [FromServices] IAlmacenService almacenService,
            [FromServices] IUnitOfWork unitOfWork,
            [FromServices] IReportService reportService,
            [FromQuery] int? almacenId = null,
            [FromQuery] int dias = 30) =>
        {
            var result = await almacenService.GetVencimientosAsync(almacenId, dias);
            if (!result.IsSuccess)
                return Results.BadRequest(new { success = false, error = result.ErrorMessage });

            var almacenNombre = await ObtenerNombreAlmacenAsync(unitOfWork, almacenId);
            var bytes = reportService.GenerarExcelVencimientos(
                result.Data ?? Enumerable.Empty<ProductoVencimientoDto>(), dias, almacenNombre);

            return Results.File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Vencimientos_{DateTime.Now:yyyyMMdd}.xlsx");
        })
        .WithName("ExportarVencimientosExcel")
        .WithDescription("Exporta los productos próximos a vencer a Excel");

        api.MapGet("/vencimientos/pdf", async (
            [FromServices] IAlmacenService almacenService,
            [FromServices] IUnitOfWork unitOfWork,
            [FromServices] IReportService reportService,
            [FromQuery] int? almacenId = null,
            [FromQuery] int dias = 30) =>
        {
            var result = await almacenService.GetVencimientosAsync(almacenId, dias);
            if (!result.IsSuccess)
                return Results.BadRequest(new { success = false, error = result.ErrorMessage });

            var almacenNombre = await ObtenerNombreAlmacenAsync(unitOfWork, almacenId);
            var bytes = reportService.GenerarPdfVencimientos(
                result.Data ?? Enumerable.Empty<ProductoVencimientoDto>(), dias, almacenNombre);

            return Results.File(bytes, "application/pdf", $"Vencimientos_{DateTime.Now:yyyyMMdd}.pdf");
        })
        .WithName("ExportarVencimientosPdf")
        .WithDescription("Exporta los productos próximos a vencer a PDF");
    }

    private static async Task<string> ObtenerNombreAlmacenAsync(IUnitOfWork unitOfWork, int? almacenId)
    {
        if (!almacenId.HasValue || almacenId.Value <= 0)
            return "Todos los almacenes";

        var almacen = await unitOfWork.Almacenes.GetByIdAsync(almacenId.Value);
        return almacen?.Nombre ?? $"Almacén {almacenId.Value}";
    }

    /// <summary>
    /// Calcula el resumen diario consultando los movimientos del día, para que las
    /// cantidades no dependan de navegaciones no cargadas en la entidad Almacen.
    /// </summary>
    private static async Task<List<InventarioDiarioResumenDto>> ConstruirInventarioDiarioAsync(
        IUnitOfWork unitOfWork,
        Almacen almacen,
        DateTime fecha)
    {
        var movimientos = await unitOfWork.Movimientos.GetMovimientosPorFechaAsync(
            fecha.Date,
            fecha.Date.AddDays(1).AddTicks(-1));

        var detalles = movimientos
            .Where(m => m.AlmacenOrigenId == almacen.Id)
            .SelectMany(m => (m.Detalles ?? new List<MovimientoDetalle>())
                .Select(d => new { Movimiento = m, Detalle = d }))
            .ToList();

        var resumen = new List<InventarioDiarioResumenDto>();

        if (almacen.Stocks is null)
            return resumen;

        foreach (var stock in almacen.Stocks.OrderBy(s => s.Producto?.Nombre))
        {
            var producto = stock.Producto;
            if (producto is null) continue;

            var detallesProducto = detalles
                .Where(d => d.Detalle.ProductoId == producto.Id)
                .ToList();

            var entradas = (int)detallesProducto
                .Where(d => d.Movimiento.Tipo == "ENTRADA")
                .Sum(d => d.Detalle.Cantidad);

            var salidas = detallesProducto
                .Where(d => d.Movimiento.Tipo == "SALIDA")
                .ToList();

            var ventas = (int)salidas
                .Where(d => d.Movimiento.MotivoSalida == "VENTA")
                .Sum(d => d.Detalle.Cantidad);
            var mermas = (int)salidas
                .Where(d => d.Movimiento.MotivoSalida == "MERMA")
                .Sum(d => d.Detalle.Cantidad);
            var devoluciones = (int)salidas
                .Where(d => d.Movimiento.MotivoSalida == "DEVOLUCION")
                .Sum(d => d.Detalle.Cantidad);
            var otrasSalidas = (int)salidas
                .Where(d => d.Movimiento.MotivoSalida != "VENTA"
                         && d.Movimiento.MotivoSalida != "MERMA"
                         && d.Movimiento.MotivoSalida != "DEVOLUCION")
                .Sum(d => d.Detalle.Cantidad);

            var totalSalidas = ventas + mermas + devoluciones + otrasSalidas;
            var existenciaFinal = stock.StockActual;
            var existenciaInicial = existenciaFinal - entradas + totalSalidas;

            resumen.Add(new InventarioDiarioResumenDto
            {
                ProductoId = producto.Id,
                Codigo = producto.Codigo,
                Producto = producto.Nombre,
                Unidad = producto.UnidadMedida?.Abreviatura ?? string.Empty,
                ExistenciaInicial = existenciaInicial,
                Entradas = entradas,
                Ventas = ventas,
                Mermas = mermas,
                Devoluciones = devoluciones,
                OtrasSalidas = otrasSalidas,
                Salidas = totalSalidas,
                ExistenciaFinal = existenciaFinal,
                PrecioMinorista = producto.PrecioVentaMinorista,
                PrecioMayorista = producto.PrecioVentaMayorista,
                ValorInventario = existenciaFinal * producto.PrecioVentaMinorista,
                ValorVentas = ventas * producto.PrecioVentaMinorista
            });
        }

        return resumen;
    }
}
