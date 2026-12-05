using InventarioWeb.Core.Constants;
using InventarioWeb.Core.DTOs;
using InventarioWeb.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventarioWeb.Api.Endpoints;

public static class UsuariosEndpoints
{
    public static void MapUsuariosEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/usuarios")
            .RequireAuthorization(p => p.RequireRole(Roles.AdminOnly))
            .WithTags("Usuarios")
            .WithOpenApi();

        // GET: api/usuarios
        api.MapGet("/", async ([FromServices] IAuthService authService) =>
        {
            var usuarios = await authService.GetUsuariosAsync();
            return Results.Ok(new { success = true, data = usuarios });
        })
        .WithName("GetUsuarios")
        .WithDescription("Obtiene la lista de usuarios registrados");

        // GET: api/usuarios/roles
        api.MapGet("/roles", async ([FromServices] IAuthService authService) =>
        {
            var roles = await authService.GetRolesAsync();
            return Results.Ok(new { success = true, data = roles });
        })
        .WithName("GetRoles")
        .WithDescription("Obtiene la lista de roles disponibles");

        // GET: api/usuarios/{id}
        api.MapGet("/{id}", async (
            [FromServices] IAuthService authService,
            string id) =>
        {
            var usuario = await authService.GetUsuarioByIdAsync(id);
            return usuario is null
                ? Results.NotFound(new { success = false, error = "Usuario no encontrado" })
                : Results.Ok(new { success = true, data = usuario });
        })
        .WithName("GetUsuarioById")
        .WithDescription("Obtiene un usuario por su identificador");

        // POST: api/usuarios
        api.MapPost("/", async (
            [FromServices] IAuthService authService,
            [FromBody] RegistroDto dto) =>
        {
            var result = await authService.RegistrarAsync(dto);
            return result.Success
                ? Results.Ok(new { success = true, data = result.Usuario, message = result.Mensaje })
                : Results.BadRequest(new { success = false, error = result.Mensaje });
        })
        .WithName("CreateUsuario")
        .WithDescription("Crea un nuevo usuario con rol asignado");

        // PUT: api/usuarios/{id}
        api.MapPut("/{id}", async (
            [FromServices] IAuthService authService,
            string id,
            [FromBody] EditarUsuarioDto dto) =>
        {
            dto.Id = id;
            var ok = await authService.EditarUsuarioAsync(dto);
            return ok
                ? Results.Ok(new { success = true, message = "Usuario actualizado exitosamente" })
                : Results.BadRequest(new { success = false, error = "Error al actualizar usuario" });
        })
        .WithName("UpdateUsuario")
        .WithDescription("Actualiza los datos y el rol de un usuario");

        // PATCH: api/usuarios/{id}/estado
        api.MapPatch("/{id}/estado", async (
            [FromServices] IAuthService authService,
            string id,
            [FromBody] CambiarEstadoUsuarioRequest body) =>
        {
            var ok = await authService.CambiarEstadoUsuarioAsync(id, body.Activo);
            var mensaje = body.Activo ? "Usuario activado exitosamente" : "Usuario desactivado exitosamente";
            return ok
                ? Results.Ok(new { success = true, message = mensaje })
                : Results.BadRequest(new { success = false, error = "Error al cambiar estado del usuario" });
        })
        .WithName("CambiarEstadoUsuario")
        .WithDescription("Activa o desactiva un usuario");

        // POST: api/usuarios/{id}/password
        api.MapPost("/{id}/password", async (
            [FromServices] IAuthService authService,
            string id,
            [FromBody] CambiarPasswordDto dto) =>
        {
            dto.Id = id;
            var ok = await authService.CambiarPasswordAsync(dto);
            return ok
                ? Results.Ok(new { success = true, message = "Contraseña cambiada exitosamente" })
                : Results.BadRequest(new { success = false, error = "Error al cambiar contraseña" });
        })
        .WithName("CambiarPasswordUsuario")
        .WithDescription("Cambia la contraseña de un usuario");
    }

    public class CambiarEstadoUsuarioRequest
    {
        public bool Activo { get; set; }
    }
}
