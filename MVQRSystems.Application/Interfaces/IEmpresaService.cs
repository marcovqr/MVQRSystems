
using MVQRSystems.Application.DTOs.Empresas;

namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones disponibles para administrar
/// el registro inicial de una empresa.
/// </summary>
public interface IEmpresaService
{
    /// <summary>
    /// Registra una empresa junto con su configuración regional.
    /// Ambas operaciones deberán ejecutarse dentro de una
    /// misma transacción de base de datos.
    /// </summary>
    /// <param name="solicitud">
    /// Información comercial de la empresa y configuración regional.
    /// </param>
    /// <param name="cancellationToken">
    /// Permite cancelar la operación cuando sea necesario.
    /// </param>
    /// <returns>
    /// Identificador de la empresa registrada.
    /// </returns>
    Task<int> RegistrarEmpresaInicialAsync(
        EmpresaRegistroInicialDto solicitud,
        CancellationToken cancellationToken = default);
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
    Task<EmpresaRespuestaDto?> ObtenerEmpresaAsync(
        CancellationToken cancellationToken = default);
}

