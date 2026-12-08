
/// <summary>
/// Contiene los permisos que se desean asignar
/// a un rol de una empresa.
/// </summary>
public class AsignarPermisosRolRequest
{
    // Identificadores de los permisos seleccionados.
    public List<int> PermisoIds { get; set; } = new();
}
