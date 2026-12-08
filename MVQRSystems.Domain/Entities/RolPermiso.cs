
namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa la relación entre un rol y un permiso.
/// Permite asignar múltiples permisos a cada rol.
/// </summary>
public class RolPermiso
{
    /// <summary>
    /// Identificador del rol.
    /// </summary>
    public int RolId { get; set; }

    /// <summary>
    /// Identificador del permiso.
    /// </summary>
    public int PermisoId { get; set; }

    /// <summary>
    /// Fecha en que se asignó el permiso al rol.
    /// </summary>
    public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Observaciones adicionales.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Rol al que pertenece la asignación.
    /// </summary>
    public Rol Rol { get; set; } = null!;

    /// <summary>
    /// Permiso asignado al rol.
    /// </summary>
    public Permiso Permiso { get; set; } = null!;
}

