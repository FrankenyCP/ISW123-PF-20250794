using System.Text;

namespace CapaNegocios;

// TODO: Manejo global de errores - Anota en un .txt cada error inesperado: cuándo, quién estaba usando el sistema y qué pasó
// Así el programa no se cierra de golpe y queda rastro para revisar el problema después
public static class RegistroErrores
{
    private static readonly string carpeta = Path.Combine(AppContext.BaseDirectory, "Errores");

    // Devuelve el nombre del archivo donde quedó anotado (o null si no se pudo escribir)
    public static string? Anotar(Exception ex)
    {
        try
        {
            Directory.CreateDirectory(carpeta);
            string archivo = Path.Combine(carpeta, $"errores_{DateTime.Now:yyyy-MM-dd}.txt");

            var sb = new StringBuilder();
            sb.AppendLine(new string('=', 70));
            sb.AppendLine($"Fecha:   {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            string usuario = Sesion.NombreUsuario;
            if (usuario.Length == 0)
                usuario = "(sin iniciar sesión)";
            sb.AppendLine($"Usuario: {usuario}");
            sb.AppendLine($"Error:   {ex.GetType().Name}");
            sb.AppendLine($"Mensaje: {ex.Message}");
            if (ex.InnerException != null)
                sb.AppendLine($"Causa:   {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
            sb.AppendLine("Dónde pasó:");
            sb.AppendLine(ex.StackTrace);

            File.AppendAllText(archivo, sb.ToString(), Encoding.UTF8);
            return Path.GetFileName(archivo);
        }
        catch (IOException)
        {
            return null;   // si ni siquiera se puede escribir el archivo, no se hace nada más
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }
}
