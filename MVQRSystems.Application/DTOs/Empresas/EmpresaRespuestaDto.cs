
using MVQRSystems.Application.DTOs.ConfiguracionesRegionales;
namespace MVQRSystems.Application.DTOs.Empresas;

/// <summary>
/// Contiene la información comercial de una empresa
/// para devolverla desde la API al frontend.
/// </summary>
public class EmpresaRespuestaDto
{
    /// <summary>
    /// Identificador único de la empresa.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre comercial de la empresa.
    /// </summary>
    public string NombreComercial { get; set; } = string.Empty;

    /// <summary>
    /// Razón social de la empresa.
    /// </summary>
    public string? RazonSocial { get; set; }

    /// <summary>
    /// Identificación tributaria o fiscal.
    /// </summary>
    public string? Ruc { get; set; }

    /// <summary>
    /// Ruta o referencia del logotipo empresarial.
    /// </summary>
    public string? Logo { get; set; }

    /// <summary>
    /// Color corporativo principal.
    /// </summary>
    public string? ColorPrimario { get; set; }

    /// <summary>
    /// Color corporativo secundario.
    /// </summary>
    public string? ColorSecundario { get; set; }

    /// <summary>
    /// Dirección física de la empresa.
    /// </summary>
    public string? Direccion { get; set; }

    /// <summary>
    /// Teléfono de contacto.
    /// </summary>
    public string? Telefono { get; set; }

    /// <summary>
    /// Número de WhatsApp empresarial.
    /// </summary>
    public string? WhatsApp { get; set; }

    /// <summary>
    /// Correo electrónico empresarial.
    /// </summary>
    public string? Correo { get; set; }

    /// <summary>
    /// Sitio web corporativo.
    /// </summary>
    public string? SitioWeb { get; set; }

    /// <summary>
    /// Observaciones adicionales.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Estado actual de la empresa.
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

    /// <summary>
    /// Configuración regional asociada a la empresa.
    /// </summary>
    public ConfiguracionRegionalRespuestaDto? ConfiguracionRegional
    { get; set; }
}
