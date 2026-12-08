
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Infrastructure.Persistence;
using System.Security.Claims;

namespace MVQRSystems.API.Authorization;

/// <summary>
/// Comprueba si el usuario autenticado tiene
/// el permiso requerido para ejecutar una operación.
/// </summary>
public class PermissionAuthorizationHandler
    : AuthorizationHandler<PermissionRequirement>
{
    private readonly ApplicationDbContext _context;

    public PermissionAuthorizationHandler(
        ApplicationDbContext context)
    {
        _context = context;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        // Obtener el identificador del usuario desde el JWT.
        var usuarioIdTexto = context.User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        // Obtener el identificador de la empresa desde el JWT.
        var empresaIdTexto = context.User.FindFirst(
            "empresaId")?.Value;

        // Validar los identificadores.
        if (!int.TryParse(usuarioIdTexto, out int usuarioId) ||
            !int.TryParse(empresaIdTexto, out int empresaId))
        {
            return;
        }

        // Consultar si el usuario tiene el permiso requerido.
        var tienePermiso = await (
            from ur in _context.UsuarioRoles
            join r in _context.Roles
                on new { ur.EmpresaId, ur.RolId }
                equals new { EmpresaId = r.EmpresaId, RolId = r.Id }
            join rp in _context.RolPermisos
                on r.Id equals rp.RolId
            join p in _context.Permisos
                on rp.PermisoId equals p.Id
            where ur.UsuarioId == usuarioId
                  && ur.EmpresaId == empresaId
                  && r.Estado
                  && p.Estado
                  && p.Codigo == requirement.PermissionCode
            select p.Id
        ).AnyAsync();

        // Autorizar si el permiso existe y está activo.
        if (tienePermiso)
        {
            context.Succeed(requirement);
        }
    }
}
