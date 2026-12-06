using System.Text.RegularExpressions;
using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// Un usuario del sistema tal como lo ve la pantalla Usuarios (sin la contraseña)
public class Usuario
{
    public int IdUsuario { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; } = RolUsuario.Cajero;
    public bool Activo { get; set; } = true;
    public bool DebeCambiarClave { get; set; }   // su clave es temporal (la puso el administrador)
}

// TODO: Arquitectura en capas - Clase de CapaNegocios; está entre FrmUsuarios (Presentación) y UsuarioCD (Datos)
// TODO: Reglas de negocio - Datos válidos, contraseña segura, y que siempre quede un administrador activo
public class GestorUsuarios
{
    private const int MinimoContrasena = 6;
    private readonly UsuarioCD usuarioCD = new UsuarioCD();

    // TODO: Llamadas asíncronas - Trae los usuarios sin congelar la pantalla
    public async Task<List<Usuario>> ObtenerTodosAsync()
    {
        List<_Usuario> filas;
        try
        {
            filas = await usuarioCD.ObtenerTodosAsync();
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudieron cargar los usuarios.", ex);
        }

        var usuarios = new List<Usuario>();
        foreach (_Usuario f in filas)
        {
            usuarios.Add(new Usuario
            {
                IdUsuario = f.IdUsuario,
                NombreCompleto = f.NombreCompleto,
                NombreUsuario = f.NombreUsuario,
                Rol = (RolUsuario)f.Rol,
                Activo = f.Activo,
                DebeCambiarClave = f.DebeCambiarClave
            });
        }
        return usuarios;
    }

    // Guarda un usuario nuevo o editado. La contraseña es obligatoria al crear; al editar, vacía = no se cambia
    // todos: la lista completa, para revisar que siempre quede un administrador activo
    public async Task<ResultadoOperacion> GuardarAsync(Usuario u, string contrasena, string confirmacion, List<Usuario> todos)
    {
        string? error = Validar(u, contrasena, confirmacion, todos);
        if (error != null)
            return new ResultadoOperacion(false, error);

        // Si el administrador le pone la clave a OTRO usuario, esa clave es temporal: tendrá que cambiarla al entrar
        bool claveTemporal = contrasena.Length > 0 && u.IdUsuario != Sesion.IdUsuario;

        var fila = new _Usuario(u.IdUsuario, u.NombreCompleto.Trim(), u.NombreUsuario.Trim().ToLower(),
                                contrasena.Length > 0 ? contrasena.ToSha256() : string.Empty,
                                (int)u.Rol, u.Activo, claveTemporal);
        try
        {
            if (u.IdUsuario == 0)
            {
                await usuarioCD.InsertarAsync(fila);
            }
            else
            {
                await usuarioCD.EditarAsync(fila);
                if (contrasena.Length > 0)
                    await usuarioCD.CambiarContrasenaAsync(u.IdUsuario, fila.ContrasenaHash, claveTemporal);
            }
            return new ResultadoOperacion(true, claveTemporal
                ? $"Usuario \"{fila.NombreUsuario}\" guardado. Su clave es temporal: la cambiará al entrar."
                : $"Usuario \"{fila.NombreUsuario}\" guardado.");
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            return new ResultadoOperacion(false, $"Ya existe el usuario \"{fila.NombreUsuario}\". Escoja otro.");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo guardar el usuario.", ex);
        }
    }

    // Desactivar = ya no puede entrar, pero sus ventas siguen diciendo quién las hizo
    public async Task<ResultadoOperacion> DesactivarAsync(Usuario u, List<Usuario> todos)
    {
        if (u.IdUsuario == Sesion.IdUsuario)
            return new ResultadoOperacion(false, "No puede desactivarse a sí mismo mientras está usando el sistema.");

        if (u.Rol == RolUsuario.Administrador && AdministradoresActivos(todos, u.IdUsuario) == 0)
            return new ResultadoOperacion(false, "Debe quedar por lo menos un administrador activo.");

        try
        {
            await usuarioCD.EliminarAsync(u.IdUsuario);
            return new ResultadoOperacion(true, $"Usuario \"{u.NombreUsuario}\" desactivado.");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo desactivar el usuario.", ex);
        }
    }

    // Reglas del usuario; devuelve el error o null si todo está bien
    private static string? Validar(Usuario u, string contrasena, string confirmacion, List<Usuario> todos)
    {
        string nombre = u.NombreCompleto.Trim();
        string usuario = u.NombreUsuario.Trim();

        if (nombre.Length < 3)
            return "Escriba el nombre completo de la persona.";
        if (nombre.Length > 80)
            return "El nombre completo no puede pasar de 80 caracteres.";

        // Solo letras sin tilde, números, punto y guion bajo; sin espacios (ej.: cajero1, maria.p)
        if (!Regex.IsMatch(usuario, @"^[A-Za-z0-9._]{3,30}$"))
            return "El usuario debe tener de 3 a 30 letras o números, sin espacios ni tildes.";

        bool esNuevo = u.IdUsuario == 0;
        if (esNuevo && contrasena.Length == 0)
            return "Escriba una contraseña para el usuario nuevo.";

        if (contrasena.Length > 0)
        {
            if (contrasena.Length < MinimoContrasena)
                return $"La contraseña debe tener por lo menos {MinimoContrasena} caracteres.";
            if (contrasena != confirmacion)
                return "La contraseña y la confirmación no son iguales.";
        }

        // Quien está usando el sistema no puede quitarse a sí mismo el acceso
        if (u.IdUsuario == Sesion.IdUsuario && (!u.Activo || u.Rol != RolUsuario.Administrador))
            return "No puede quitarse a sí mismo el rol de administrador ni desactivarse.";

        // Siempre tiene que quedar un administrador activo
        bool dejaDeSerAdmin = !u.Activo || u.Rol != RolUsuario.Administrador;
        Usuario? antes = todos.Find(x => x.IdUsuario == u.IdUsuario);
        if (!esNuevo && antes is { Rol: RolUsuario.Administrador, Activo: true } && dejaDeSerAdmin
            && AdministradoresActivos(todos, u.IdUsuario) == 0)
            return "Debe quedar por lo menos un administrador activo.";

        return null;
    }

    // Cuántos administradores activos hay sin contar al usuario indicado
    private static int AdministradoresActivos(List<Usuario> todos, int sinContar)
    {
        int cuantos = 0;
        foreach (Usuario x in todos)
        {
            if (x.IdUsuario != sinContar && x.Activo && x.Rol == RolUsuario.Administrador)
                cuantos++;
        }
        return cuantos;
    }
}
