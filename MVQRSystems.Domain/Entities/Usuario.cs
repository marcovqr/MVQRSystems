
namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa un usuario autorizado para acceder a MVQR Systems.
/// Cada usuario pertenece obligatoriamente a una empresa.
/// </summary>
public class Usuario
{
    /// <summary>
    /// Identificador único del usuario.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Empresa a la que pertenece el usuario.
    /// </summary>
    public int EmpresaId { get; set; }

    /// <summary>
    /// Nombre completo del usuario.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Nombre de usuario utilizado para iniciar sesión.
    /// </summary>
    public string NombreUsuario { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico utilizado para iniciar sesión.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Hash seguro de la contraseña.
    /// Nunca almacenar la contraseña original.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Indica si el usuario puede acceder al sistema.
    /// </summary>
    public bool Estado { get; set; } = true;

    /// <summary>
    /// Fecha UTC de creación del usuario.
    /// </summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha UTC de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    /// <summary>
    /// Empresa a la que pertenece este usuario.
    /// </summary>
    public Empresa Empresa { get; set; } = null!;
    // Relación de los roles asignados a este usuario.
    public ICollection<UsuarioRol> UsuariosRoles { get; set; }
        = new List<UsuarioRol>();
}
