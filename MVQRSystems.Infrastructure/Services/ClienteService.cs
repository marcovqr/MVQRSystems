
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Clientes;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa las operaciones de administración de clientes
/// de cada empresa en MVQR Systems.
/// </summary>
public class ClienteService : IClienteService
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Inicializa el servicio con el contexto de base de datos.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ClienteService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Registra un nuevo cliente para una empresa.
    /// </summary>
    public async Task<ClienteRespuestaDto> CrearClienteAsync(
        ClienteCrearDto solicitud,
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        // Verifica que la empresa exista y esté activa.
        bool empresaActiva = await _context.Empresas
            .AnyAsync(e => e.Id == empresaId && e.Estado, cancellationToken);

        if (!empresaActiva)
        {
            throw new InvalidOperationException(
                "La empresa no existe o se encuentra inactiva.");
        }

        // Valida y normaliza los datos del cliente.
        ValidarDatosCliente(
            solicitud.TipoCliente,
            solicitud.TipoIdentificacion,
            solicitud.Nombres,
            solicitud.Apellidos,
            solicitud.RazonSocial);

        string identificacion = solicitud.Identificacion.Trim();

        // Verifica que no exista la identificación en la empresa.
        bool identificacionExiste = await _context.Clientes
            .AnyAsync(
                c => c.EmpresaId == empresaId &&
                     c.Identificacion == identificacion,
                cancellationToken);

        if (identificacionExiste)
        {
            throw new InvalidOperationException(
                "Ya existe un cliente con esta identificación en la empresa.");
        }

        // Construye la entidad Cliente.
        var cliente = new Cliente
        {
            EmpresaId = empresaId,
            TipoCliente = NormalizarTipo(solicitud.TipoCliente),
            TipoIdentificacion = NormalizarTipoIdentificacion(
                solicitud.TipoIdentificacion),
            Identificacion = identificacion,
            Nombres = NormalizarTexto(solicitud.Nombres),
            Apellidos = NormalizarTexto(solicitud.Apellidos),
            RazonSocial = NormalizarTexto(solicitud.RazonSocial),
            NombreComercial = NormalizarTexto(solicitud.NombreComercial),
            Email = NormalizarTexto(solicitud.Email),
            Telefono = NormalizarTexto(solicitud.Telefono),
            Celular = NormalizarTexto(solicitud.Celular),
            Direccion = NormalizarTexto(solicitud.Direccion),
            Notas = NormalizarTexto(solicitud.Notas),
            Estado = true,
            FechaCreacion = DateTime.UtcNow
        };

        // Registra el cliente.
        _context.Clientes.Add(cliente);

        await _context.SaveChangesAsync(cancellationToken);

        return MapearCliente(cliente);
    }

    /// <summary>
    /// Consulta todos los clientes pertenecientes a una empresa.
    /// </summary>
    public async Task<IReadOnlyList<ClienteRespuestaDto>> ObtenerClientesAsync(
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .Where(c => c.EmpresaId == empresaId)
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);

        return clientes.Select(MapearCliente).ToList();
    }

    /// <summary>
    /// Consulta un cliente específico de una empresa.
    /// </summary>
    public async Task<ClienteRespuestaDto?> ObtenerClientePorIdAsync(
        int id,
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == id && c.EmpresaId == empresaId,
                cancellationToken);

        if (cliente == null)
        {
            return null;
        }

        return MapearCliente(cliente);
    }

    /// <summary>
    /// Actualiza la información de un cliente.
    /// </summary>
    public async Task<ClienteRespuestaDto?> ActualizarClienteAsync(
        int id,
        ClienteActualizarDto solicitud,
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(
                c => c.Id == id && c.EmpresaId == empresaId,
                cancellationToken);

        if (cliente == null)
        {
            return null;
        }

        // Valida los datos del cliente.
        ValidarDatosCliente(
            solicitud.TipoCliente,
            solicitud.TipoIdentificacion,
            solicitud.Nombres,
            solicitud.Apellidos,
            solicitud.RazonSocial);

        string identificacion = solicitud.Identificacion.Trim();

        // Verifica que la identificación no pertenezca a otro cliente.
        bool identificacionExiste = await _context.Clientes
            .AnyAsync(
                c => c.EmpresaId == empresaId &&
                     c.Identificacion == identificacion &&
                     c.Id != id,
                cancellationToken);

        if (identificacionExiste)
        {
            throw new InvalidOperationException(
                "Otro cliente ya tiene registrada esta identificación.");
        }

        // Actualiza los datos del cliente.
        cliente.TipoCliente = NormalizarTipo(solicitud.TipoCliente);
        cliente.TipoIdentificacion = NormalizarTipoIdentificacion(
            solicitud.TipoIdentificacion);
        cliente.Identificacion = identificacion;
        cliente.Nombres = NormalizarTexto(solicitud.Nombres);
        cliente.Apellidos = NormalizarTexto(solicitud.Apellidos);
        cliente.RazonSocial = NormalizarTexto(solicitud.RazonSocial);
        cliente.NombreComercial = NormalizarTexto(solicitud.NombreComercial);
        cliente.Email = NormalizarTexto(solicitud.Email);
        cliente.Telefono = NormalizarTexto(solicitud.Telefono);
        cliente.Celular = NormalizarTexto(solicitud.Celular);
        cliente.Direccion = NormalizarTexto(solicitud.Direccion);
        cliente.Notas = NormalizarTexto(solicitud.Notas);
        cliente.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return MapearCliente(cliente);
    }

    /// <summary>
    /// Cambia el estado de un cliente.
    /// Permite activarlo o desactivarlo.
    /// </summary>
    public async Task<bool> CambiarEstadoClienteAsync(
        int id,
        bool estado,
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(
                c => c.Id == id && c.EmpresaId == empresaId,
                cancellationToken);

        if (cliente == null)
        {
            return false;
        }

        cliente.Estado = estado;
        cliente.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    // ======================================================
    // MÉTODOS PRIVADOS DE VALIDACIÓN Y CONVERSIÓN
    // ======================================================

    /// <summary>
    /// Valida los tipos y los datos obligatorios
    /// según la naturaleza del cliente.
    /// </summary>
    private static void ValidarDatosCliente(
        string tipoCliente,
        string tipoIdentificacion,
        string? nombres,
        string? apellidos,
        string? razonSocial)
    {
        if (string.IsNullOrWhiteSpace(tipoCliente))
        {
            throw new InvalidOperationException(
                "El tipo de cliente es obligatorio.");
        }

        bool esPersonaNatural = tipoCliente.Trim()
            .Equals("PersonaNatural", StringComparison.OrdinalIgnoreCase);

        bool esPersonaJuridica = tipoCliente.Trim()
            .Equals("PersonaJuridica", StringComparison.OrdinalIgnoreCase);

        if (!esPersonaNatural && !esPersonaJuridica)
        {
            throw new InvalidOperationException(
                "El tipo de cliente debe ser PersonaNatural o PersonaJuridica.");
        }

        if (string.IsNullOrWhiteSpace(tipoIdentificacion))
        {
            throw new InvalidOperationException(
                "El tipo de identificación es obligatorio.");
        }

        string tipoId = NormalizarTipoIdentificacion(tipoIdentificacion);

        if (tipoId != "Cedula" &&
            tipoId != "RUC" &&
            tipoId != "Pasaporte")
        {
            throw new InvalidOperationException(
                "El tipo de identificación debe ser Cedula, RUC o Pasaporte.");
        }

        if (esPersonaNatural)
        {
            if (string.IsNullOrWhiteSpace(nombres))
            {
                throw new InvalidOperationException(
                    "Los nombres son obligatorios para una persona natural.");
            }

            if (string.IsNullOrWhiteSpace(apellidos))
            {
                throw new InvalidOperationException(
                    "Los apellidos son obligatorios para una persona natural.");
            }
        }

        if (esPersonaJuridica &&
            string.IsNullOrWhiteSpace(razonSocial))
        {
            throw new InvalidOperationException(
                "La razón social es obligatoria para una persona jurídica.");
        }
    }

    /// <summary>
    /// Normaliza el tipo de cliente.
    /// </summary>
    private static string NormalizarTipo(string valor)
    {
        return valor.Trim().Equals(
            "PersonaNatural",
            StringComparison.OrdinalIgnoreCase)
            ? "PersonaNatural"
            : "PersonaJuridica";
    }

    /// <summary>
    /// Normaliza el tipo de identificación.
    /// </summary>
    private static string NormalizarTipoIdentificacion(string valor)
    {
        string tipo = valor.Trim();

        if (tipo.Equals("Cedula", StringComparison.OrdinalIgnoreCase))
            return "Cedula";

        if (tipo.Equals("RUC", StringComparison.OrdinalIgnoreCase))
            return "RUC";

        if (tipo.Equals("Pasaporte", StringComparison.OrdinalIgnoreCase))
            return "Pasaporte";

        return tipo;
    }

    /// <summary>
    /// Elimina espacios innecesarios de los textos opcionales.
    /// </summary>
    private static string? NormalizarTexto(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim();
    }

    /// <summary>
    /// Convierte una entidad Cliente en su DTO de respuesta.
    /// </summary>
    private static ClienteRespuestaDto MapearCliente(Cliente cliente)
    {
        return new ClienteRespuestaDto
        {
            Id = cliente.Id,
            TipoCliente = cliente.TipoCliente,
            TipoIdentificacion = cliente.TipoIdentificacion,
            Identificacion = cliente.Identificacion,
            Nombres = cliente.Nombres,
            Apellidos = cliente.Apellidos,
            RazonSocial = cliente.RazonSocial,
            NombreComercial = cliente.NombreComercial,
            Email = cliente.Email,
            Telefono = cliente.Telefono,
            Celular = cliente.Celular,
            Direccion = cliente.Direccion,
            Notas = cliente.Notas,
            Estado = cliente.Estado,
            FechaCreacion = cliente.FechaCreacion,
            FechaActualizacion = cliente.FechaActualizacion
        };
    }
}
