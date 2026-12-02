using CapaNegocios;

namespace CapaPresentacion;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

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
}
