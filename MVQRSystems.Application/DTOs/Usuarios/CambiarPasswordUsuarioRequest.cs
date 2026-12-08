
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.Usuarios;

/// <summary>
/// Datos necesarios para cambiar la contraseña
/// de un usuario.
/// </summary>
public class CambiarPasswordUsuarioRequest
{
    // Nueva contraseña del usuario.
    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public string NuevaPassword { get; set; } = string.Empty;
}
