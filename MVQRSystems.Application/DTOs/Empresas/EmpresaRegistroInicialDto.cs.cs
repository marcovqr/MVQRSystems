
using System.ComponentModel.DataAnnotations;
using MVQRSystems.Application.DTOs.ConfiguracionesRegionales;

namespace MVQRSystems.Application.DTOs.Empresas;

/// <summary>
/// Agrupa la información necesaria para registrar
/// inicialmente una empresa y su configuración regional
/// en una instalación de MVQR Systems.
/// </summary>
public class EmpresaRegistroInicialDto
{
    /// <summary>
    /// Información comercial y corporativa de la empresa.
    /// Obligatoria.
    /// </summary>
    [Required(ErrorMessage = "Los datos de la empresa son obligatorios.")]
    public EmpresaCrearDto Empresa { get; set; } = new();

    /// <summary>
    /// Configuración regional de la instalación.
    /// Obligatoria.
    /// </summary>
    [Required(ErrorMessage = "La configuración regional es obligatoria.")]
    public ConfiguracionRegionalCrearDto ConfiguracionRegional
    { get; set; } = new();
}
