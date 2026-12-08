
using MVQRSystems.Application.DTOs.Usuarios;

namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones de administración de usuarios.
/// </summary>
public interface IUserService
{
    // Crear un nuevo usuario.
    Task<bool> CrearUsuarioAsync(
        int empresaId,
        CrearUsuarioRequest request,
        CancellationToken cancellationToken = default);


    // Consultar los datos, roles y permisos de un usuario.
    // EmpresaId permite comprobar que pertenece a la empresa solicitante.
    Task<UsuarioAccesosDto?> ObtenerAccesosUsuarioAsync(
        int usuarioId,
        int empresaId,
        CancellationToken cancellationToken = default);
    /// <summary>
    /// Asigna o actualiza los roles de un usuario.
    /// </summary>
    Task<bool> AsignarRolesAsync(
        int usuarioId,
        int empresaId,
        AsignarRolesUsuarioRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el listado de usuarios de una empresa,
    /// incluyendo los roles asignados a cada usuario.
    /// </summary>
    Task<List<UsuarioListaDto>> ObtenerUsuariosPorEmpresaAsync(
        int empresaId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza los datos de un usuario de una empresa.
    /// </summary>
    Task<bool> ActualizarUsuarioAsync(
        int usuarioId,
        int empresaId,
        ActualizarUsuarioRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cambia la contraseña de un usuario de una empresa.
    /// </summary>
    Task<bool> CambiarPasswordUsuarioAsync(
        int usuarioId,
        int empresaId,
        CambiarPasswordUsuarioRequest request,
        CancellationToken cancellationToken = default);


}
