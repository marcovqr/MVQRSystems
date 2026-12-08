
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace MVQRSystems.API.Authorization;

/// <summary>
/// Personaliza la respuesta cuando un usuario autenticado
/// intenta realizar una operación sin tener el permiso requerido.
/// </summary>
public class PermissionAuthorizationResultHandler
    : IAuthorizationMiddlewareResultHandler
{
    // Conserva el comportamiento predeterminado para
    // las solicitudes autorizadas y las no autenticadas.
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        // Comprobar si el usuario está autenticado,
        // pero no tiene autorización para continuar.
        if (authorizeResult.Forbidden)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json; charset=utf-8";

            // Devolver un mensaje claro al frontend.
            await context.Response.WriteAsJsonAsync(new
            {
                mensaje = "No tienes permisos para realizar esta operación. Comunícate con el administrador de tu empresa si necesitas acceso."
            });

            return;
        }

        // Mantener la respuesta predeterminada en los demás casos.
        await _defaultHandler.HandleAsync(
            next,
            context,
            policy,
            authorizeResult);
    }
}

