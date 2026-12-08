
/// <summary>
/// Contiene los roles que se desean asignar
/// a un usuario de una empresa.
/// </summary>
public class AsignarRolesUsuarioRequest
{
    // Identificadores de los roles seleccionados.
    public List<int> RolIds { get; set; } = new();
}
