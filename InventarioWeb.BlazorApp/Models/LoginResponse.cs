namespace InventarioWeb.BlazorApp.Models;

public class LoginResponse
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public UsuarioSesion? Usuario { get; set; }
    public DateTime? Expiracion { get; set; }
}

public class UsuarioSesion
{
    public string Id { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string Email { get; set; } = "";
    public string Rol { get; set; } = "";
    public bool Activo { get; set; }
}
