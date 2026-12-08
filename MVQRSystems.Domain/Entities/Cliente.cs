
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa un cliente registrado en MVQR Systems.
/// Puede corresponder a una persona natural o jurídica.
/// Cada cliente pertenece a una empresa.
/// </summary>
public class Cliente
{
    /// <summary>
    /// Identificador único del cliente.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador de la empresa propietaria del cliente.
    /// </summary>
    [Required]
    public int EmpresaId { get; set; }

    /// <summary>
    /// Tipo de cliente: PersonaNatural o PersonaJuridica.
    /// </summary>
    [Required]
    [StringLength(20)]
    public string TipoCliente { get; set; } = "PersonaNatural";

    /// <summary>
    /// Tipo de identificación: Cedula, RUC o Pasaporte.
    /// </summary>
    [Required]
    [StringLength(20)]
    public string TipoIdentificacion { get; set; } = string.Empty;

    /// <summary>
    /// Número de identificación del cliente.
    /// Debe ser único dentro de cada empresa.
    /// </summary>
    [Required]
    [StringLength(30)]
    public string Identificacion { get; set; } = string.Empty;

    /// <summary>
    /// Nombres de la persona natural.
    /// </summary>
    [StringLength(150)]
    public string? Nombres { get; set; }

    /// <summary>
    /// Apellidos de la persona natural.
    /// </summary>
    [StringLength(150)]
    public string? Apellidos { get; set; }

    /// <summary>
    /// Razón social de la persona jurídica.
    /// </summary>
    [StringLength(200)]
    public string? RazonSocial { get; set; }

    /// <summary>
    /// Nombre comercial de la persona jurídica.
    /// </summary>
    [StringLength(150)]
    public string? NombreComercial { get; set; }

    /// <summary>
    /// Correo electrónico del cliente.
    /// </summary>
    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
    [StringLength(254)]
    public string? Email { get; set; }

    /// <summary>
    /// Número telefónico convencional.
    /// </summary>
    [StringLength(30)]
    public string? Telefono { get; set; }

    /// <summary>
    /// Número de teléfono celular o WhatsApp.
    /// </summary>
    [StringLength(30)]
    public string? Celular { get; set; }

    /// <summary>
    /// Dirección física del cliente.
    /// </summary>
    [StringLength(300)]
    public string? Direccion { get; set; }

    /// <summary>
    /// Observaciones adicionales del cliente.
    /// Es opcional y admite hasta 1000 caracteres.
    /// </summary>
    [StringLength(1000)]
    public string? Notas { get; set; }

    /// <summary>
    /// Indica si el cliente se encuentra activo.
    /// Por defecto, está activo.
    /// </summary>
    public bool Estado { get; set; } = true;

    /// <summary>
    /// Fecha y hora UTC de creación del registro.
    /// </summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha y hora UTC de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    /// <summary>
    /// Empresa propietaria del cliente.
    /// </summary>
    public Empresa Empresa { get; set; } = null!;
}
