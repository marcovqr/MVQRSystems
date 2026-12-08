
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.Usuarios;

/// <summary>
/// Datos necesarios para registrar un usuario.
/// </summary>
public class CrearUsuarioRequest
{
    public string Nombre { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
