using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// TODO: Tipos (record) - Resultado del inicio de sesión; es inmutable: una vez creado no cambia
public record ResultadoLogin(bool Exito, string Mensaje);

// TODO: Arquitectura en capas - Clase de CapaNegocios; está entre FrmLogin (Presentación) y UsuarioCD (Datos)
// TODO: Login - Aplica las reglas del inicio de sesión: contraseña con hash, usuario activo y bloqueo tras 3 intentos
public class GestorLogin
{
    private const int MaximoIntentos = 3;
    private static readonly TimeSpan TiempoBloqueo = TimeSpan.FromMinutes(1);

    // static: los intentos se cuentan para la caja, aunque se vuelva a abrir la ventana
    private static int intentosFallidos = 0;
    private static DateTime? bloqueadoHasta = null;

    private readonly UsuarioCD usuarioCD = new UsuarioCD();

    // TODO: Llamadas asíncronas - Valida el usuario contra la base de datos sin congelar la ventana
    // TODO: Captura de error (try-catch) - Si la base falla, lanza ErrorConexionException (excepción propia) para que el formulario avise
    public async Task<ResultadoLogin> IniciarSesionAsync(string nombreUsuario, string contrasena)
    {
        // Regla: si la caja está bloqueada, no se consulta nada
        if (bloqueadoHasta.HasValue && DateTime.Now < bloqueadoHasta.Value)
        {
            int segundos = (int)Math.Ceiling((bloqueadoHasta.Value - DateTime.Now).TotalSeconds);
            return new ResultadoLogin(false, $"Caja bloqueada por intentos fallidos. Espere {segundos} segundos.");
        }

        _Usuario? usuario;
        try
        {
            usuario = await usuarioCD.BuscarPorNombreUsuarioAsync(nombreUsuario.Trim());
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo consultar la base de datos.", ex);
        }

        // Regla: la contraseña se compara convertida en hash, nunca la clave real
        if (usuario == null || usuario.ContrasenaHash != contrasena.ToSha256())
            return RegistrarIntentoFallido();

        // Regla: un usuario desactivado no puede entrar
        if (!usuario.Activo)
            return new ResultadoLogin(false, "Este usuario está desactivado. Hable con el administrador.");

        intentosFallidos = 0;
        bloqueadoHasta = null;
        Sesion.Iniciar(usuario.IdUsuario, usuario.NombreCompleto, usuario.NombreUsuario, (RolUsuario)usuario.Rol);

        return new ResultadoLogin(true, $"Bienvenido, {usuario.NombreCompleto}.");
    }

    // Cuenta el intento fallido y, al llegar a 3, bloquea la caja 1 minuto
    private static ResultadoLogin RegistrarIntentoFallido()
    {
        intentosFallidos++;

        if (intentosFallidos >= MaximoIntentos)
        {
            intentosFallidos = 0;
            bloqueadoHasta = DateTime.Now.Add(TiempoBloqueo);
            return new ResultadoLogin(false, "Demasiados intentos fallidos. La caja se bloqueó por 1 minuto.");
        }

        return new ResultadoLogin(false,
            $"Usuario o contraseña incorrectos. Intento {intentosFallidos} de {MaximoIntentos}.");
    }
}
