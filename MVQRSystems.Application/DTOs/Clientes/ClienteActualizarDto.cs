
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.Clientes;

/// <summary>
/// Contiene los datos necesarios para actualizar
/// la información de un cliente en MVQR Systems.
/// </summary>
public class ClienteActualizarDto
{
    /// <summary>
    /// Tipo de cliente: PersonaNatural o PersonaJuridica.
    /// Obligatorio. Máximo 20 caracteres.
    /// </summary>
    [Required(ErrorMessage = "El tipo de cliente es obligatorio.")]
    [StringLength(20)]
    public string TipoCliente { get; set; } = "PersonaNatural";

    /// <summary>
    /// Tipo de identificación: Cedula, RUC o Pasaporte.
    /// Obligatorio. Máximo 20 caracteres.
    /// </summary>
    [Required(ErrorMessage = "El tipo de identificación es obligatorio.")]
    [StringLength(20)]
    public string TipoIdentificacion { get; set; } = string.Empty;

    /// <summary>
    /// Número de identificación del cliente.
    /// Obligatorio. Máximo 30 caracteres.
    /// </summary>
    [Required(ErrorMessage = "La identificación es obligatoria.")]
    [StringLength(30)]
    public string Identificacion { get; set; } = string.Empty;

    /// <summary>
    /// Nombres de la persona natural.
    /// Opcional. Máximo 150 caracteres.
    /// </summary>
    [StringLength(150)]
    public string? Nombres { get; set; }

    /// <summary>
    /// Apellidos de la persona natural.
    /// Opcional. Máximo 150 caracteres.
    /// </summary>
    [StringLength(150)]
    public string? Apellidos { get; set; }

    /// <summary>
    /// Razón social de la persona jurídica.
    /// Opcional. Máximo 200 caracteres.
    /// </summary>
    [StringLength(200)]
    public string? RazonSocial { get; set; }

    /// <summary>
    /// Nombre comercial de la persona jurídica.
    /// Opcional. Máximo 150 caracteres.
    /// </summary>
    [StringLength(150)]
    public string? NombreComercial { get; set; }

    /// <summary>
    /// Correo electrónico del cliente.
    /// Opcional. Máximo 254 caracteres.
    /// </summary>
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    [StringLength(254)]
    public string? Email { get; set; }

    /// <summary>
    /// Número telefónico convencional.
    /// Opcional. Máximo 30 caracteres.
    /// </summary>
    [StringLength(30)]
    public string? Telefono { get; set; }

    /// <summary>
    /// Número de celular o WhatsApp.
    /// Opcional. Máximo 30 caracteres.
    /// </summary>
    [StringLength(30)]
    public string? Celular { get; set; }

    /// <summary>
    /// Dirección física del cliente.
    /// Opcional. Máximo 300 caracteres.
    /// </summary>
    [StringLength(300)]
    public string? Direccion { get; set; }

    /// <summary>
    /// Observaciones adicionales del cliente.
    /// Opcional. Máximo 1000 caracteres.
    /// </summary>
    [StringLength(1000)]
    public string? Notas { get; set; }
}
