
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Contiene los datos necesarios para crear un rol.
/// </summary>
public class CrearRolRequest
{
    // Nombre del nuevo rol.
    [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    // Descripción opcional del rol.
    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    public string? Descripcion { get; set; }

    // Notas opcionales del rol.
    [StringLength(1000, ErrorMessage = "Las notas no pueden superar los 1000 caracteres.")]
    public string? Notas { get; set; }
}

