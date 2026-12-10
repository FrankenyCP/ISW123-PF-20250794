using CapaNegocios;

namespace CapaPresentacion;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // TODO: Manejo global de errores - Si algo inesperado falla en cualquier pantalla,
        // no se cierra el programa: se anota en Errores\errores_fecha.txt y se avisa al usuario
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += ErrorEnPantalla;
        AppDomain.CurrentDomain.UnhandledException += ErrorGrave;

        // Primero la pantalla de carga. Si el usuario cancela, el programa termina en orden.
        using (frmCarga carga = new frmCarga())
        {
            if (carga.ShowDialog() != DialogResult.OK)
                return;
        }

        // Después el inicio de sesión. Si el usuario cancela, el programa termina en orden.
        using (FrmLogin login = new FrmLogin())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;
        }

        // Después del login se abre la pantalla principal
        Application.Run(new FrmPrincipal());
    }

    // Un error que pasó en una pantalla (un botón, un evento, un método async): se anota y se sigue trabajando
    private static void ErrorEnPantalla(object sender, ThreadExceptionEventArgs e)
    {
        string? archivo = RegistroErrores.Anotar(e.Exception);
        string dondeQuedo = "";
        if (archivo != null)
            dondeQuedo = $"\n\nQuedó anotado en la carpeta Errores ({archivo}).";

        MessageBox.Show($"Ocurrió un error inesperado:\n{e.Exception.Message}{dondeQuedo}\n\nPuede seguir trabajando.",
            "Error inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    // Un error fuera de las pantallas: Windows va a cerrar el programa, pero antes se anota
    private static void ErrorGrave(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            RegistroErrores.Anotar(ex);
    }
}
