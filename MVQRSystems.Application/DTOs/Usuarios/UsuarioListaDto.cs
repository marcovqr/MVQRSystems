
namespace MVQRSystems.Application.DTOs.Usuarios;

/// <summary>
/// Información de un usuario para mostrarlo
/// en el listado de usuarios de una empresa.
/// </summary>
public class UsuarioListaDto
{
    // Identificador del usuario.
    public int Id { get; set; }

    // Nombre completo.
    public string Nombre { get; set; } = string.Empty;

    // Nombre utilizado para iniciar sesión.
    public string NombreUsuario { get; set; } = string.Empty;

    // Correo electrónico.
    public string Email { get; set; } = string.Empty;

    // Indica si el usuario está activo.
    public bool Estado { get; set; }

    // Fecha de creación del usuario.
    public DateTime FechaCreacion { get; set; }

    // Roles asignados al usuario.
    public List<string> Roles { get; set; } = new();
}
