using CapaDatos;

namespace CapaPresentacion;

// TODO: Arquitectura en capas - Formulario de CapaPresentacion; es lo primero que se ve al abrir el programa
public partial class frmCarga : Form
{
    private bool cargaIniciada = false;

    // Colores del sistema (los mismos del inicio de sesión)
    private readonly Color colorEncabezado = Color.Gray;
    private readonly Color colorTituloEncabezado = Color.FromArgb(244, 242, 237);
    private readonly Color colorSubtitulo = Color.FromArgb(201, 191, 178);
    private readonly Color colorAcento = Color.DarkGreen;
    private readonly Color colorTexto = Color.FromArgb(30, 28, 26);
    private readonly Color colorBarra = Color.FromArgb(226, 221, 213);
    private readonly Color colorBorde = Color.FromArgb(189, 184, 174);

    public frmCarga()
    {
        InitializeComponent();
        ConfigurarFormulario();
        ConfigurarControles();
    }

    private void ConfigurarFormulario()
    {
        FormBorderStyle = FormBorderStyle.None;          // sin la barra de arriba de Windows
        StartPosition = FormStartPosition.CenterScreen;  // aparece en el centro
        ClientSize = new Size(640, 380);
        BackColor = Color.White;
        DoubleBuffered = true;                           // evita parpadeos al mover la barra
    }

    private void ConfigurarControles()
    {
        // Encabezado gris con el nombre del sistema, igual que en el inicio de sesión
        pnlEncabezado.BackColor = colorEncabezado;
        pnlEncabezado.SetBounds(0, 0, 640, 64);
        pnlEncabezado.Controls.Add(lblTitulo);           // los títulos van DENTRO del encabezado
        pnlEncabezado.Controls.Add(lblSubtitulo);

        lblTitulo.AutoSize = false;
        lblTitulo.Text = "Cafetería Universitaria";
        lblTitulo.Font = new Font("Segoe UI Semibold", 15F);
        lblTitulo.ForeColor = colorTituloEncabezado;
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        lblTitulo.SetBounds(0, 6, 640, 30);

        lblSubtitulo.AutoSize = false;
        lblSubtitulo.Text = "Sistema de caja · UCE";
        lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
        lblSubtitulo.ForeColor = colorSubtitulo;
        lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
        lblSubtitulo.SetBounds(0, 36, 640, 20);

        // Logo de la UCE en el centro
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.SetBounds(255, 82, 130, 130);

        // La barra: un panel de fondo y otro encima que va creciendo
        pnlBarraFondo.BackColor = colorBarra;
        pnlBarraFondo.SetBounds(100, 240, 440, 8);
        pnlBarraFondo.Controls.Add(pnlProgreso);         // el progreso va DENTRO del fondo
        pnlProgreso.BackColor = colorAcento;
        pnlProgreso.SetBounds(0, 0, 0, 8);

        lblEstado.AutoSize = false;
        lblEstado.Text = "Iniciando sistema...";
        lblEstado.Font = new Font("Segoe UI", 9.5F);
        lblEstado.ForeColor = colorTexto;
        lblEstado.TextAlign = ContentAlignment.MiddleLeft;
        lblEstado.SetBounds(100, 256, 360, 22);

        lblPorcentaje.AutoSize = false;
        lblPorcentaje.Text = "0%";
        lblPorcentaje.Font = new Font("Segoe UI Semibold", 9.5F);
        lblPorcentaje.ForeColor = colorAcento;
        lblPorcentaje.TextAlign = ContentAlignment.MiddleRight;
        lblPorcentaje.SetBounds(460, 256, 80, 22);

        // Franja de abajo, como la barra de estado del inicio de sesión
        lblVersion.AutoSize = false;
        lblVersion.Text = "Terminal: CAJA-01   |   Versión 1.0   |   Frankeny Castillo · ISW-123";
        lblVersion.Font = new Font("Segoe UI", 9F);
        lblVersion.BackColor = colorBarra;
        lblVersion.ForeColor = colorTexto;
        lblVersion.Padding = new Padding(10, 0, 0, 0);
        lblVersion.TextAlign = ContentAlignment.MiddleLeft;
        lblVersion.SetBounds(0, 356, 640, 24);
    }

    // Borde fino alrededor de la ventana (como no tiene barra de Windows, así se separa del fondo)
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using Pen lapiz = new Pen(colorBorde, 1);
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
        DialogResult = listo ? DialogResult.OK : DialogResult.Cancel;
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
        pnlProgreso.Width = pnlBarraFondo.Width * porcentaje / 100;
        lblPorcentaje.Text = porcentaje + "%";
    }
}