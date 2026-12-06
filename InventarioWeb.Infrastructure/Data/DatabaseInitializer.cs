using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;

namespace InventarioWeb.Infrastructure.Data;

/// <summary>
/// Inicializa la base de datos aplicando migraciones de Entity Framework.
/// Si detecta una base creada anteriormente con EnsureCreated (tablas sin
/// historial de migraciones), registra el esquema actual como línea base para
/// no volver a aplicar migraciones que ya están reflejadas en las tablas.
/// </summary>
public static class DatabaseInitializer
{
    public static async Task MigrateAsync(
        AppDbContext context,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var database = context.Database;

        // Si la base de datos todavía no existe, MigrateAsync la crea y aplica todo.
        if (await database.CanConnectAsync(cancellationToken))
        {
            var tieneTablas = await ExisteTablaAsync(context, "Productos", cancellationToken);
            var tieneHistorial = await ExisteTablaAsync(context, "__EFMigrationsHistory", cancellationToken);

            if (tieneTablas && !tieneHistorial)
            {
                logger.LogWarning(
                    "La base de datos ya contiene tablas pero no tiene historial de migraciones. " +
                    "Se registra el esquema actual como línea base; las migraciones futuras se aplicarán normalmente.");

                await CrearLineaBaseAsync(context, cancellationToken);
            }
        }

        await database.MigrateAsync(cancellationToken);
    }

    private static async Task CrearLineaBaseAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        var database = context.Database;
        var productVersion = ProductInfo.GetVersion();

        await database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
                `MigrationId` varchar(150) NOT NULL,
                `ProductVersion` varchar(32) NOT NULL,
                PRIMARY KEY (`MigrationId`)
            ) CHARACTER SET=utf8mb4;
            """,
            cancellationToken);

        foreach (var migrationId in database.GetMigrations())
        {
            await database.ExecuteSqlRawAsync(
                "INSERT IGNORE INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES ({0}, {1})",
                new object[] { migrationId, productVersion },
                cancellationToken);
        }
    }

    private static async Task<bool> ExisteTablaAsync(
        AppDbContext context,
        string tabla,
        CancellationToken cancellationToken)
    {
        var connection = context.Database.GetDbConnection();
        var abrir = connection.State != ConnectionState.Open;

        if (abrir)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText =
                "SELECT COUNT(*) FROM information_schema.tables " +
                "WHERE table_schema = DATABASE() AND LOWER(table_name) = LOWER(@tabla)";

            var parametro = command.CreateParameter();
            parametro.ParameterName = "@tabla";
            parametro.Value = tabla;
            command.Parameters.Add(parametro);

            var resultado = await command.ExecuteScalarAsync(cancellationToken);
            return Convert.ToInt32(resultado) > 0;
        }
        finally
        {
            if (abrir)
            {
                await connection.CloseAsync();
            }
        }
    }
}
