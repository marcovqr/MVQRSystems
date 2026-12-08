
namespace MVQRSystems.Application.DTOs.Usuarios;

/// <summary>
/// Contiene los datos del usuario y sus accesos al sistema.
/// </summary>
public class UsuarioAccesosDto
{
    // Identificador del usuario.
    public int Id { get; set; }

    // Empresa a la que pertenece.
    public int EmpresaId { get; set; }

    // Nombre completo.
    public string Nombre { get; set; } = string.Empty;

    // Nombre de usuario.
    public string NombreUsuario { get; set; } = string.Empty;

    // Correo electrónico.
    public string Email { get; set; } = string.Empty;

    // Roles asignados al usuario.
    public List<string> Roles { get; set; } = new();

    // Códigos de los permisos que obtiene el usuario.
    public List<string> Permisos { get; set; } = new();
}
