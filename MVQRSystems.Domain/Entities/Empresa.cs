
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa la empresa propietaria de una instalación de MVQR Systems.
/// Al inicio, cada instalación administrará una sola empresa.
/// Contiene su información comercial, legal y corporativa.
/// </summary>
public class Empresa
{
    /// <summary>
    /// Identificador único de la empresa.
    /// Es obligatorio y se genera automáticamente en la base de datos.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre comercial de la empresa.
    /// Es obligatorio y admite hasta 150 caracteres.
    /// </summary>
    [Required(ErrorMessage = "El nombre comercial es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre comercial no puede superar los 150 caracteres.")]
    public string NombreComercial { get; set; } = string.Empty;

    /// <summary>
    /// Razón social o denominación legal de la empresa.
    /// Es opcional y admite hasta 200 caracteres.
    /// </summary>
    [StringLength(200)]
    public string? RazonSocial { get; set; }

    /// <summary>
    /// Número de identificación tributaria de la empresa.
    /// Es opcional y admite hasta 30 caracteres.
    /// Su validación específica dependerá del país configurado.
    /// </summary>
    [StringLength(30)]
    public string? Ruc { get; set; }

    /// <summary>
    /// Ruta o referencia del archivo del logotipo empresarial.
    /// Es opcional y admite hasta 500 caracteres.
    /// </summary>
    [StringLength(500)]
    public string? Logo { get; set; }

    /// <summary>
    /// Código hexadecimal del color corporativo principal.
    /// Es opcional y debe tener el formato #RRGGBB.
    /// </summary>
    [RegularExpression(
        "^#[0-9a-fA-F]{6}$",
        ErrorMessage = "El color principal debe tener el formato hexadecimal #RRGGBB.")]
    public string? ColorPrimario { get; set; }

    /// <summary>
    /// Código hexadecimal del color corporativo secundario.
    /// Es opcional y debe tener el formato #RRGGBB.
    /// </summary>
    [RegularExpression(
        "^#[0-9a-fA-F]{6}$",
        ErrorMessage = "El color secundario debe tener el formato hexadecimal #RRGGBB.")]
    public string? ColorSecundario { get; set; }

    /// <summary>
    /// Dirección física de la empresa.
    /// Es opcional y admite hasta 300 caracteres.
    /// </summary>
    [StringLength(300)]
    public string? Direccion { get; set; }

    /// <summary>
    /// Número telefónico de contacto.
    /// Es opcional y admite hasta 30 caracteres.
    /// </summary>
    [StringLength(30)]
    public string? Telefono { get; set; }

    /// <summary>
    /// Número de WhatsApp empresarial.
    /// Es opcional y admite hasta 30 caracteres.
    /// </summary>
    [StringLength(30)]
    public string? WhatsApp { get; set; }

    /// <summary>
    /// Correo electrónico empresarial.
    /// Es opcional, debe tener formato válido y admite hasta 254 caracteres.
    /// </summary>
    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
    [StringLength(254)]
    public string? Correo { get; set; }

    /// <summary>
    /// Dirección del sitio web corporativo.
    /// Es opcional, debe tener formato de URL válido y admite hasta 255 caracteres.
    /// </summary>
    [Url(ErrorMessage = "La dirección del sitio web no tiene un formato válido.")]
    [StringLength(255)]
    public string? SitioWeb { get; set; }

    /// <summary>
    /// Observaciones o información adicional de la empresa.
    /// Es opcional y admite hasta 1000 caracteres.
    /// </summary>
    [StringLength(1000)]
    public string? Notas { get; set; }

    /// <summary>
    /// Indica si la empresa se encuentra activa en el sistema.
    /// Es obligatorio. Por defecto, la empresa está activa.
    /// </summary>
    public bool Estado { get; set; } = true;

    /// <summary>
    /// Fecha y hora UTC en que se creó el registro.
    /// Es obligatorio.
    /// </summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha y hora UTC de la última actualización.
    /// Es opcional y permanece nula mientras no exista una modificación.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }
    /// <summary>
    /// Configuración regional asociada a la empresa.
    /// Cada empresa tendrá una única configuración regional.
    /// </summary>
    public ConfiguracionRegional? ConfiguracionRegional { get; set; }
    /// <summary>
    /// Roles creados y administrados por esta empresa.
    /// </summary>
    public ICollection<Rol> Roles { get; set; } = new List<Rol>();
    /// <summary>
    /// Clientes registrados y administrados por esta empresa.
    /// </summary>
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}
