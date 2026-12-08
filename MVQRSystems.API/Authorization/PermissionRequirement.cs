
using Microsoft.AspNetCore.Authorization;

namespace MVQRSystems.API.Authorization;

/// <summary>
/// Representa el permiso que debe tener un usuario
/// para ejecutar una operación dentro del sistema.
/// </summary>
public class PermissionRequirement : IAuthorizationRequirement
{
    /// <summary>
    /// Código del permiso requerido.
    /// Ejemplo: USUARIOS.CREAR.
    /// </summary>
    public string PermissionCode { get; }

    public PermissionRequirement(string permissionCode)
    {
        PermissionCode = permissionCode;
    }
}
