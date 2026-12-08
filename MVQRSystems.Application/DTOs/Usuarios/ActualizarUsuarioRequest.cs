
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.Usuarios;

/// <summary>
/// Datos necesarios para actualizar la información
/// de un usuario existente.
/// </summary>
public class ActualizarUsuarioRequest
{
    // Nombre completo del usuario.
    [Required]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    // Nombre utilizado para iniciar sesión.
    [Required]
    [MaxLength(50)]
    public string NombreUsuario { get; set; } = string.Empty;

    // Correo electrónico del usuario.
    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    // Estado de la cuenta: activa o inactiva.
    public bool Estado { get; set; }
}
