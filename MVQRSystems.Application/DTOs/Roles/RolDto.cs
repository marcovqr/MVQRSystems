
namespace MVQRSystems.Application.DTOs.Roles;

/// <summary>
/// Representa la información de un rol de una empresa.
/// </summary>
public class RolDto
{
    // Identificador del rol.
    public int Id { get; set; }

    // Empresa propietaria del rol.
    public int EmpresaId { get; set; }

    // Nombre del rol.
    public string Nombre { get; set; } = string.Empty;

    // Descripción del rol.
    public string? Descripcion { get; set; }

    // Indica si el rol está activo.
    public bool Estado { get; set; }
}
