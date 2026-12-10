namespace CapaNegocios;

// TODO: Login - Guarda quién está usando la caja; las demás pantallas la consultan para saber el usuario y su rol
public static class Sesion
{
    public static int IdUsuario { get; private set; }
    public static string NombreCompleto { get; private set; } = string.Empty;
    public static string NombreUsuario { get; private set; } = string.Empty;
    public static RolUsuario Rol { get; private set; }

    public static bool EsAdministrador
    {
        get { return Rol == RolUsuario.Administrador; }
    }

    public static void Iniciar(int idUsuario, string nombreCompleto, string nombreUsuario, RolUsuario rol)
    {
        IdUsuario = idUsuario;
        NombreCompleto = nombreCompleto;
        NombreUsuario = nombreUsuario;
        Rol = rol;
    }

    // Se usa al cambiar de cajero
    public static void Cerrar()
    {
        IdUsuario = 0;
        NombreCompleto = string.Empty;
        NombreUsuario = string.Empty;
    }
}
