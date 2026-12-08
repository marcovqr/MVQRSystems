
namespace MVQRSystems.Application.DTOs.Clientes;

/// <summary>
/// Contiene la información de un cliente
/// para devolverla desde la API al frontend.
/// </summary>
public class ClienteRespuestaDto
{
    /// <summary>
    /// Identificador único del cliente.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tipo de cliente: PersonaNatural o PersonaJuridica.
    /// </summary>
    public string TipoCliente { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de identificación: Cedula, RUC o Pasaporte.
    /// </summary>
    public string TipoIdentificacion { get; set; } = string.Empty;

    /// <summary>
    /// Número de identificación del cliente.
    /// </summary>
    public string Identificacion { get; set; } = string.Empty;

    /// <summary>
    /// Nombres de la persona natural.
    /// </summary>
    public string? Nombres { get; set; }

    /// <summary>
    /// Apellidos de la persona natural.
    /// </summary>
    public string? Apellidos { get; set; }

    /// <summary>
    /// Razón social de la persona jurídica.
    /// </summary>
    public string? RazonSocial { get; set; }

    /// <summary>
    /// Nombre comercial de la persona jurídica.
    /// </summary>
    public string? NombreComercial { get; set; }

    /// <summary>
    /// Correo electrónico del cliente.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Número telefónico convencional.
    /// </summary>
    public string? Telefono { get; set; }

    /// <summary>
    /// Número de celular o WhatsApp.
    /// </summary>
    public string? Celular { get; set; }

    /// <summary>
    /// Dirección física del cliente.
    /// </summary>
    public string? Direccion { get; set; }

    /// <summary>
    /// Observaciones adicionales del cliente.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Estado actual del cliente.
    /// </summary>
    public bool Estado { get; set; }

    /// <summary>
    /// Fecha de creación del registro.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Fecha de última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }
}

