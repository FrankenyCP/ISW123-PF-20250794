using CapaDatos;

namespace CapaPresentacion;

// TODO: Arquitectura en capas - Formulario de CapaPresentacion; es lo primero que se ve al abrir el programa
public partial class frmCarga : Form
{
    private bool cargaIniciada = false;

    // Todo el diseño (letras, colores y posiciones) está en el diseñador, como en las demás pantallas
    public frmCarga()
    {
        InitializeComponent();
    }

    // Borde fino alrededor de la ventana (como no tiene barra de Windows, así se separa del fondo)
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using Pen lapiz = new Pen(Tema.BordeCampo, 1);
        e.Graphics.DrawRectangle(lapiz, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
    }

    // TODO: Llamadas asíncronas - OnShown es async: la carga corre con await y la ventana nunca se congela
    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (cargaIniciada) return;
        cargaIniciada = true;

        await Task.Delay(300);                           // deja que la ventana se dibuje primero

        bool listo = await EjecutarCargaAsync();

        // OK = todo bien, se abre el sistema · Cancel = el usuario decidió salir
        if (listo)
            DialogResult = DialogResult.OK;
        else
            DialogResult = DialogResult.Cancel;
    }

    // TODO: Llamadas asíncronas - Los pasos de la carga, uno detrás del otro, con la prueba real de conexión
    private async Task<bool> EjecutarCargaAsync()
    {
        await AnimarProgresoAsync(0, 30, 700, "Preparando el sistema...");

        // TODO: Captura de error (try-catch) - Si no conecta, el programa NO se cae: pregunta si reintentar
        while (true)
        {
            lblEstado.Text = "Conectando con la base de datos...";
            bool conecto = await Conexion.ProbarConexionAsync();

            if (conecto) break;

            DialogResult respuesta = MessageBox.Show(this,
                "No se pudo conectar con la base de datos.\n\n" +
                "Revisa que SQL Server esté encendido y vuelve a intentarlo.",
                "Error de conexión", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

            if (respuesta == DialogResult.Cancel) return false;   // salir en orden
        }

        await AnimarProgresoAsync(30, 75, 700, "Conexión establecida");
        await AnimarProgresoAsync(75, 100, 500, "Abriendo el inicio de sesión...");
        await Task.Delay(250);
        return true;
    }

    // Mueve la barra de un porcentaje a otro en el tiempo indicado
    private async Task AnimarProgresoAsync(int desde, int hasta, int milisegundos, string mensaje)
    {
        lblEstado.Text = mensaje;
        int espera = milisegundos / (hasta - desde);

        for (int i = desde; i <= hasta; i++)
        {
            ActualizarProgreso(i);
            await Task.Delay(espera);
        }
    }

    private void ActualizarProgreso(int porcentaje)
    {
        pnlProgreso.Width = pnlBarraFondo.ClientSize.Width * porcentaje / 100;   // ClientSize: sin contar el borde 3D
        lblPorcentaje.Text = porcentaje + " %";
    }
}