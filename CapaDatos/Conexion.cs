using Microsoft.Data.SqlClient;

namespace CapaDatos;

// TODO: Clase Conexion
public class Conexion
{
    // TODO: Cadena de Conexion
    private static readonly string _cadena =
        @"Server=.;Database=CAFETERIAUNIVERSITARIA;" +
        "Trusted_Connection=True;TrustServerCertificate=True;";

    // TODO: Llamadas asíncronas - Revisa si se puede conectar sin congelar la ventana (la usa la pantalla de carga)
    // TODO: Captura de error (try-catch) - Si falla la conexión devuelve false en vez de cerrar el programa
    public static async Task<bool> ProbarConexionAsync()
    {
        try
        {
            using SqlConnection conexion = new SqlConnection(_cadena);
            await conexion.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    // TODO: Llamadas asíncronas - Abre la conexión sin congelar la ventana; la usan todas las clases de CapaDatos
    // TODO: Captura de error (try-catch) - Si no abre, libera la conexión antes de avisar el error
    internal static async Task<SqlConnection> ObtenerConexionAsync()
    {
        SqlConnection conexion = new SqlConnection(_cadena);

        try
        {
            await conexion.OpenAsync();
            return conexion;
        }
        catch
        {
            await conexion.DisposeAsync();
            throw;
        }
    }
}