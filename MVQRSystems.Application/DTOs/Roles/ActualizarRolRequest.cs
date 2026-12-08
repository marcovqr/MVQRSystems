
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Contiene los datos necesarios para actualizar un rol.
/// </summary>
public class ActualizarRolRequest
{
    // Nombre del rol.
    [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    // Descripción opcional.
    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    public string? Descripcion { get; set; }

    // Notas opcionales.
    [StringLength(1000, ErrorMessage = "Las notas no pueden superar los 1000 caracteres.")]
    public string? Notas { get; set; }

    // Estado del rol: activo o inactivo.
    public bool Estado { get; set; }
}
