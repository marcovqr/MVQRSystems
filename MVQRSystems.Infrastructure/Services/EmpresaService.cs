
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.ConfiguracionesRegionales;
using MVQRSystems.Application.DTOs.Empresas;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;
using System.Data;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa las operaciones de registro inicial de una empresa
/// y su configuración regional.
/// </summary>
public class EmpresaService : IEmpresaService
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Inicializa el servicio con el contexto de base de datos.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public EmpresaService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Registra una empresa y su configuración regional
    /// dentro de una misma transacción.
    /// </summary>
    public async Task<int> RegistrarEmpresaInicialAsync(
        EmpresaRegistroInicialDto solicitud,
        CancellationToken cancellationToken = default)
    {
        // Inicia una transacción con aislamiento Serializable.
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            // Verifica si ya existe una empresa registrada.
            // Esta consulta se ejecuta dentro de la transacción.
            bool empresaExiste = await _context.Empresas
                .AnyAsync(cancellationToken);

            if (empresaExiste)
            {
                throw new InvalidOperationException(
                    "Esta instalación ya tiene una empresa registrada.");
            }

            // Construye la entidad Empresa.
            var empresa = new Empresa
            {
                NombreComercial = solicitud.Empresa.NombreComercial,
                RazonSocial = solicitud.Empresa.RazonSocial,
                Ruc = solicitud.Empresa.Ruc,
                Logo = solicitud.Empresa.Logo,
                ColorPrimario = solicitud.Empresa.ColorPrimario,
                ColorSecundario = solicitud.Empresa.ColorSecundario,
                Direccion = solicitud.Empresa.Direccion,
                Telefono = solicitud.Empresa.Telefono,
                WhatsApp = solicitud.Empresa.WhatsApp,
                Correo = solicitud.Empresa.Correo,
                SitioWeb = solicitud.Empresa.SitioWeb,
                Notas = solicitud.Empresa.Notas,
                Estado = true,
                FechaCreacion = DateTime.UtcNow
            };

            // Construye la configuración regional.
            var configuracionRegional = new ConfiguracionRegional
            {
                Pais = solicitud.ConfiguracionRegional.Pais,
                CodigoPais = solicitud.ConfiguracionRegional.CodigoPais,
                Moneda = solicitud.ConfiguracionRegional.Moneda,
                CodigoMoneda = solicitud.ConfiguracionRegional.CodigoMoneda,
                SimboloMoneda = solicitud.ConfiguracionRegional.SimboloMoneda,
                Idioma = solicitud.ConfiguracionRegional.Idioma,
                FormatoFecha = solicitud.ConfiguracionRegional.FormatoFecha,
                ZonaHoraria = solicitud.ConfiguracionRegional.ZonaHoraria,
                CodigoTelefonico = solicitud.ConfiguracionRegional.CodigoTelefonico,
                Notas = solicitud.ConfiguracionRegional.Notas
            };

            // Establece la relación entre ambas entidades.
            empresa.ConfiguracionRegional = configuracionRegional;
            // ======================================================
            // ROLES INICIALES DE LA EMPRESA
            // ======================================================
            // Cada empresa comienza con tres roles básicos.Los roles quedan relacionados automáticamente con la empresa mediante la propiedad de navegación.
            empresa.Roles = new List<Rol>
            {
                new Rol
                {
                    Nombre = "Administrador principal",
                    Descripcion = "Control total y administración principal de la empresa.",
                    Estado = true,
                    FechaCreacion = DateTime.UtcNow
                },

                new Rol
                {
                    Nombre = "Administrador",
                    Descripcion = "Administración y gestión de las operaciones de la empresa.",
                    Estado = true,
                    FechaCreacion = DateTime.UtcNow
                },

                new Rol
                {
                    Nombre = "Usuario",
                    Descripcion = "Acceso a las funciones autorizadas mediante permisos.",
                    Estado = true,
                    FechaCreacion = DateTime.UtcNow
                }
            };

            // Registra ambas entidades.
            _context.Empresas.Add(empresa);

            // Guarda los registros en SQL Server.
            await _context.SaveChangesAsync(cancellationToken);

            // Confirma la transacción.
            await transaction.CommitAsync(cancellationToken);

            // Devuelve el identificador generado.
            return empresa.Id;
        }
        catch
        {
            // Revierte los cambios si ocurre cualquier error.
            await transaction.RollbackAsync(cancellationToken);

            throw;
        }
    }

    /// <summary>
    /// Consulta la empresa registrada en la instalación,
    /// incluyendo su configuración regional.
    /// </summary>
    /// <param name="cancellationToken">
    /// Permite cancelar la operación.
    /// </param>
    /// <returns>
    /// Información de la empresa o null si no existe.
    /// </returns>
    public async Task<EmpresaRespuestaDto?> ObtenerEmpresaAsync(
        CancellationToken cancellationToken = default)
    {
        // Consulta la empresa incluyendo su configuración regional.
        var empresa = await _context.Empresas
            .AsNoTracking()
            .Include(e => e.ConfiguracionRegional)
            .FirstOrDefaultAsync(cancellationToken);

        // Si no existe una empresa registrada, devuelve null.
        if (empresa == null)
        {
            return null;
        }

        // Construye el DTO de respuesta.
        return new EmpresaRespuestaDto
        {
            Id = empresa.Id,
            NombreComercial = empresa.NombreComercial,
            RazonSocial = empresa.RazonSocial,
            Ruc = empresa.Ruc,
            Logo = empresa.Logo,
            ColorPrimario = empresa.ColorPrimario,
            ColorSecundario = empresa.ColorSecundario,
            Direccion = empresa.Direccion,
            Telefono = empresa.Telefono,
            WhatsApp = empresa.WhatsApp,
            Correo = empresa.Correo,
            SitioWeb = empresa.SitioWeb,
            Notas = empresa.Notas,
            Estado = empresa.Estado,
            FechaCreacion = empresa.FechaCreacion,
            FechaActualizacion = empresa.FechaActualizacion,

            ConfiguracionRegional = empresa.ConfiguracionRegional == null
                ? null
                : new ConfiguracionRegionalRespuestaDto
                {
                    Id = empresa.ConfiguracionRegional.Id,
                    Pais = empresa.ConfiguracionRegional.Pais,
                    CodigoPais = empresa.ConfiguracionRegional.CodigoPais,
                    Moneda = empresa.ConfiguracionRegional.Moneda,
                    CodigoMoneda = empresa.ConfiguracionRegional.CodigoMoneda,
                    SimboloMoneda = empresa.ConfiguracionRegional.SimboloMoneda,
                    Idioma = empresa.ConfiguracionRegional.Idioma,
                    FormatoFecha = empresa.ConfiguracionRegional.FormatoFecha,
                    ZonaHoraria = empresa.ConfiguracionRegional.ZonaHoraria,
                    CodigoTelefonico = empresa.ConfiguracionRegional.CodigoTelefonico,
                    Notas = empresa.ConfiguracionRegional.Notas
                }
        };
    }

}
