using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventarioWeb.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregaFechaCaducidadProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCaducidad",
                table: "Productos",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3251));

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3256));

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3260));

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3264));

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3268));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(2623));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(2628));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(2632));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(2636));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(2639));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(2643));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3810));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3815));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3819));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3822));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3825));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3320) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3326) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3331) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3336) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3342) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3348) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3352) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3357) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3362) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3366) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3372) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3377) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3381) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3388) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3392) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3397) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3402) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3469) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3475) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3480) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3485) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3492) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3498) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3506) });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "FechaCaducidad", "FechaCreacion" },
                values: new object[] { null, new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3514) });

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3762));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3766));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3770));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3773));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3776));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3582));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3588));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3594));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3599));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3605));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3611));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3617));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3622));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3627));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3632));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 11,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3638));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 12,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3643));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 13,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3648));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 14,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3653));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 15,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3657));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 16,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3663));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 17,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3669));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 18,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3673));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 19,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3677));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 20,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3680));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 21,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3684));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 22,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3691));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 23,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3695));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 24,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3699));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 25,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3702));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3066));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3072));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3078));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3084));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3090));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3096));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3102));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3107));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3112));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3117));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 11,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3123));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 12,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3161));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 13,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3166));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 14,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3171));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 15,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3178));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 16,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3181));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 17,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3184));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 18,
                column: "FechaCreacion",
                value: new DateTime(2026, 12, 6, 14, 3, 18, 65, DateTimeKind.Local).AddTicks(3188));

            migrationBuilder.CreateIndex(
                name: "IX_Productos_FechaCaducidad",
                table: "Productos",
                column: "FechaCaducidad");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Productos_FechaCaducidad",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "FechaCaducidad",
                table: "Productos");

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(241));

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(249));

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(256));

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(263));

            migrationBuilder.UpdateData(
                table: "Almacenes",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(269));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 538, DateTimeKind.Local).AddTicks(9635));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 538, DateTimeKind.Local).AddTicks(9643));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 538, DateTimeKind.Local).AddTicks(9649));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 538, DateTimeKind.Local).AddTicks(9655));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 538, DateTimeKind.Local).AddTicks(9661));

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 538, DateTimeKind.Local).AddTicks(9668));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(970));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(981));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(986));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(992));

            migrationBuilder.UpdateData(
                table: "Conversiones",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(998));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(381));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(391));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(400));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(408));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(416));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(425));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(433));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(441));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(449));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(457));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 11,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(467));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 12,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(476));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 13,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(483));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 14,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(491));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 15,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(498));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 16,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(506));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 17,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(514));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 18,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(522));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 19,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(530));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 20,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(537));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 21,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(546));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 22,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(553));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 23,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(561));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 24,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(569));

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 25,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(577));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(898));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(905));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(910));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(915));

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(921));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(650));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(656));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(661));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(667));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(674));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(679));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(686));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(692));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(697));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(703));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 11,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(708));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 12,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(752));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 13,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(759));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 14,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(764));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 15,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(770));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 16,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(775));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 17,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(780));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 18,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(786));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 19,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(792));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 20,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(797));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 21,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(803));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 22,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(808));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 23,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(814));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 24,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(820));

            migrationBuilder.UpdateData(
                table: "StockAlmacenes",
                keyColumn: "Id",
                keyValue: 25,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(825));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(69));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(76));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(83));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(89));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(95));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(101));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(107));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(113));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(118));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(125));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 11,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(130));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 12,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(135));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 13,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(141));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 14,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(147));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 15,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(153));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 16,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(159));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 17,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(164));

            migrationBuilder.UpdateData(
                table: "UnidadesMedida",
                keyColumn: "Id",
                keyValue: 18,
                column: "FechaCreacion",
                value: new DateTime(2026, 10, 1, 21, 28, 38, 539, DateTimeKind.Local).AddTicks(170));
        }
    }
}
