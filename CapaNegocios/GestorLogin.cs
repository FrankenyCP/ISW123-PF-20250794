using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// TODO: Tipos (record) - Resultado del inicio de sesión; es inmutable: una vez creado no cambia
// DebeCambiarClave = true cuando entró con una clave temporal que puso el administrador
public record ResultadoLogin(bool Exito, string Mensaje, bool DebeCambiarClave = false);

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

        // Regla: si la clave la puso el administrador, hay que cambiarla antes de usar el sistema
        return new ResultadoLogin(true, $"Bienvenido, {usuario.NombreCompleto}.", usuario.DebeCambiarClave);
    }

    // TODO: Seguridad - El usuario cambia su clave temporal por una que solo él conoce
    // Así el administrador no puede seguir entrando con la clave que él mismo puso
    public async Task<ResultadoOperacion> CambiarMiContrasenaAsync(string nueva, string confirmacion)
    {
        if (nueva.Length < 6)
            return new ResultadoOperacion(false, "La contraseña nueva debe tener por lo menos 6 caracteres.");
        if (nueva != confirmacion)
            return new ResultadoOperacion(false, "La contraseña y la confirmación no son iguales.");

        try
        {
            _Usuario? usuario = await usuarioCD.BuscarPorNombreUsuarioAsync(Sesion.NombreUsuario);
            if (usuario == null)
                return new ResultadoOperacion(false, "No se encontró su usuario. Vuelva a iniciar sesión.");

            // No sirve volver a poner la misma clave temporal: tiene que ser una que el administrador no sepa
            if (usuario.ContrasenaHash == nueva.ToSha256())
                return new ResultadoOperacion(false, "Escriba una contraseña distinta a la temporal.");

            await usuarioCD.CambiarContrasenaAsync(usuario.IdUsuario, nueva.ToSha256(), debeCambiar: false);
            return new ResultadoOperacion(true, "Contraseña cambiada.");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo cambiar la contraseña.", ex);
        }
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
