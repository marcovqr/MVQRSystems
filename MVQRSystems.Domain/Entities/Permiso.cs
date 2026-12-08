
namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa un permiso o acción que puede realizar un usuario
/// dentro de un módulo del sistema.
/// </summary>
public class Permiso
{
    /// <summary>
    /// Identificador único del permiso.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre descriptivo del permiso.
    /// Ejemplo: Consultar empresas, Crear usuarios.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Código único del permiso.
    /// Ejemplo: EMPRESAS.CONSULTAR, USUARIOS.CREAR.
    /// </summary>
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Módulo al que pertenece el permiso.
    /// Ejemplo: Empresas, Usuarios, Inventario.
    /// </summary>
    public string Modulo { get; set; } = string.Empty;

    /// <summary>
    /// Descripción de la acción permitida.
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// Indica si el permiso está habilitado.
    /// </summary>
    public bool Estado { get; set; } = true;

    /// <summary>
    /// Fecha de creación del permiso.
    /// </summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    /// <summary>
    /// Observaciones adicionales.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Roles que tienen asignado este permiso.
    /// </summary>
    public ICollection<RolPermiso> RolesPermisos { get; set; }
        = new List<RolPermiso>();
}
