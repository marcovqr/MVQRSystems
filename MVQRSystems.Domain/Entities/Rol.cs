
namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa un rol que puede asignarse a uno o varios usuarios.
/// Los roles permiten organizar los permisos de acceso al sistema.
/// </summary>
public class Rol
{
    /// <summary>
    /// Identificador único del rol.
    /// </summary>
    public int Id { get; set; }

    // Empresa propietaria de este rol.
    public int EmpresaId { get; set; }

    // Relación con la empresa.
    public Empresa Empresa { get; set; } = null!;

    /// <summary>
    /// Nombre del rol. Ejemplo: Administrador, Vendedor o Bodega.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción de las responsabilidades del rol.
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// Indica si el rol está habilitado para su asignación.
    /// </summary>
    public bool Estado { get; set; } = true;

    /// <summary>
    /// Fecha de creación del rol.
    /// </summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha de la última actualización del rol.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    /// <summary>
    /// Observaciones adicionales.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Usuarios que tienen asignado este rol.
    /// </summary>
    public ICollection<UsuarioRol> UsuariosRoles { get; set; }
        = new List<UsuarioRol>();

    /// <summary>
    /// Permisos asociados a este rol.
    /// </summary>
    public ICollection<RolPermiso> RolesPermisos { get; set; }
        = new List<RolPermiso>();
}
