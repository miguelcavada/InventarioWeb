using System.ComponentModel.DataAnnotations;

namespace InventarioWeb.BlazorApp.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public int TotalProductos { get; set; }
    public bool Activo { get; set; } = true;
}

public class Almacen
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio")]
    public string Tipo { get; set; } = "ALMACEN";

    [StringLength(50)]
    public string? Codigo { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [StringLength(100)]
    public string? Encargado { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    public int TotalProductos { get; set; }
    public decimal ValorInventario { get; set; }
    public bool Activo { get; set; } = true;
}

public class StockAlmacen
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string? ProductoNombre { get; set; }
    public string? ProductoCodigo { get; set; }
    public int AlmacenId { get; set; }
    public string? AlmacenNombre { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public int StockMaximo { get; set; }
    public string? Ubicacion { get; set; }
    public DateTime? FechaCaducidad { get; set; }
}

public class UnidadMedida
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La abreviatura es obligatoria")]
    [StringLength(10)]
    public string Abreviatura { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Descripcion { get; set; }

    public int TotalProductos { get; set; }
    public bool Activo { get; set; } = true;
}

public class Proveedor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20)]
    public string? RUC { get; set; }

    [StringLength(300)]
    public string? Direccion { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Correo inválido")]
    [StringLength(150)]
    public string? Email { get; set; }

    public bool Activo { get; set; } = true;
}
