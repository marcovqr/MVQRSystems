
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Permisos;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Infrastructure.Persistence;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa las operaciones de consulta
/// del catálogo de permisos.
/// </summary>
public class PermisoService : IPermisoService
{
    private readonly ApplicationDbContext _context;

    public PermisoService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todos los permisos registrados en el sistema.
    /// </summary>
    public async Task<List<PermisoDto>> ObtenerPermisosAsync(
        CancellationToken cancellationToken = default)
    {
        // Consultar los permisos sin realizar seguimiento
        // de cambios, ya que esta operación es únicamente de lectura.
        var permisos = await _context.Permisos
            .AsNoTracking()
            .OrderBy(p => p.Modulo)
            .ThenBy(p => p.Nombre)
            .Select(p => new PermisoDto
            {
                Id = p.Id,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Modulo = p.Modulo,
                Estado = p.Estado
            })
            .ToListAsync(cancellationToken);

        return permisos;
    }
}
