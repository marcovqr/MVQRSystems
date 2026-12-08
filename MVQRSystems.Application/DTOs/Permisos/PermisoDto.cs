
namespace MVQRSystems.Application.DTOs.Permisos;

/// <summary>
/// Representa la información de un permiso
/// que se entrega al frontend.
/// </summary>
public class PermisoDto
{
    // Identificador del permiso.
    public int Id { get; set; }

    // Código único del permiso.
    // Ejemplo: USUARIOS.CREAR.
    public string Codigo { get; set; } = string.Empty;

    // Nombre descriptivo del permiso.
    // Ejemplo: Crear usuarios.
    public string Nombre { get; set; } = string.Empty;

    // Módulo al que pertenece el permiso.
    // Ejemplo: USUARIOS.
    public string Modulo { get; set; } = string.Empty;

    // Indica si el permiso está habilitado.
    public bool Estado { get; set; }
}
