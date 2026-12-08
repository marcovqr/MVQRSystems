
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace MVQRSystems.API.Authorization;

/// <summary>
/// Genera dinámicamente las políticas de autorización
/// utilizando el código del permiso solicitado.
/// </summary>
public class PermissionPolicyProvider : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider;

    public PermissionPolicyProvider(
        IOptions<AuthorizationOptions> options)
    {
        _fallbackPolicyProvider =
            new DefaultAuthorizationPolicyProvider(options);
    }

    /// <summary>
    /// Genera una política a partir del código del permiso.
    /// </summary>
    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        // Crear una política para el permiso solicitado.
        var policy = new AuthorizationPolicyBuilder()
            .AddRequirements(
                new PermissionRequirement(policyName))
            .Build();

        return Task.FromResult<AuthorizationPolicy?>(policy);
    }

    // Mantener la política predeterminada de autenticación.
    public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
    {
        return _fallbackPolicyProvider.GetDefaultPolicyAsync();
    }

    // Mantener el comportamiento de políticas de fallback.
    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
    {
        return _fallbackPolicyProvider.GetFallbackPolicyAsync();
    }
}
