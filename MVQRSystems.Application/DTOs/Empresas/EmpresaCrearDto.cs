
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.Empresas;

/// <summary>
/// Contiene los datos necesarios para registrar una empresa
/// en una instalación de MVQR Systems.
/// </summary>
public class EmpresaCrearDto
{
    /// <summary>
    /// Nombre comercial de la empresa.
    /// Obligatorio. Máximo 150 caracteres.
    /// </summary>
    [Required(ErrorMessage = "El nombre comercial es obligatorio.")]
    [StringLength(150)]
    public string NombreComercial { get; set; } = string.Empty;

    /// <summary>
    /// Razón social de la empresa.
    /// Opcional. Máximo 200 caracteres.
    /// </summary>
    [StringLength(200)]
    public string? RazonSocial { get; set; }

    /// <summary>
    /// Identificación tributaria o fiscal de la empresa.
    /// Opcional. Máximo 30 caracteres.
    /// </summary>
    [StringLength(30)]
    public string? Ruc { get; set; }

    /// <summary>
    /// Ruta o referencia del logotipo de la empresa.
    /// Opcional. Máximo 500 caracteres.
    /// </summary>
    [StringLength(500)]
    public string? Logo { get; set; }

    /// <summary>
    /// Color corporativo principal en formato hexadecimal.
    /// Opcional. Ejemplo: #1A73E8.
    /// </summary>
    [RegularExpression("^#[0-9a-fA-F]{6}$",
        ErrorMessage = "El color principal debe tener formato hexadecimal.")]
    public string? ColorPrimario { get; set; }

    /// <summary>
    /// Color corporativo secundario en formato hexadecimal.
    /// Opcional. Ejemplo: #FFFFFF.
    /// </summary>
    [RegularExpression("^#[0-9a-fA-F]{6}$",
        ErrorMessage = "El color secundario debe tener formato hexadecimal.")]
    public string? ColorSecundario { get; set; }

    /// <summary>
    /// Dirección física de la empresa.
    /// Opcional. Máximo 300 caracteres.
    /// </summary>
    [StringLength(300)]
    public string? Direccion { get; set; }

    /// <summary>
    /// Número telefónico de contacto.
    /// Opcional. Máximo 30 caracteres.
    /// </summary>
    [StringLength(30)]
    public string? Telefono { get; set; }

    /// <summary>
    /// Número de WhatsApp de contacto.
    /// Opcional. Máximo 30 caracteres.
    /// </summary>
    [StringLength(30)]
    public string? WhatsApp { get; set; }

    /// <summary>
    /// Correo electrónico de la empresa.
    /// Opcional. Máximo 254 caracteres.
    /// </summary>
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    [StringLength(254)]
    public string? Correo { get; set; }

    /// <summary>
    /// Sitio web de la empresa.
    /// Opcional. Máximo 255 caracteres.
    /// </summary>
    [Url(ErrorMessage = "La dirección del sitio web no es válida.")]
    [StringLength(255)]
    public string? SitioWeb { get; set; }

    /// <summary>
    /// Observaciones adicionales de la empresa.
    /// Opcional. Máximo 1000 caracteres.
    /// </summary>
    [StringLength(1000)]
    public string? Notas { get; set; }
}
