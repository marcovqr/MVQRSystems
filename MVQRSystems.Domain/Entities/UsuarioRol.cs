namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa la relación entre un usuario y un rol.
/// Permite asignar varios roles a un mismo usuario.
/// </summary>
public class UsuarioRol
{
    /// <summary>
    /// Identificador del usuario.
    /// </summary>
    public int UsuarioId { get; set; }

    /// <summary>
    /// Identificador del rol asignado.
    /// </summary>
    public int RolId { get; set; }

    /// <summary>
    /// Empresa a la que pertenece esta asignación.
    /// </summary>
    public int EmpresaId { get; set; }

    /// <summary>
    /// Fecha en que se asignó el rol al usuario.
    /// </summary>
    public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Observaciones adicionales.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Usuario al que pertenece la asignación.
    /// </summary>
    public Usuario Usuario { get; set; } = null!;

    /// <summary>
    /// Rol asignado al usuario.
    /// </summary>
    public Rol Rol { get; set; } = null!;
}