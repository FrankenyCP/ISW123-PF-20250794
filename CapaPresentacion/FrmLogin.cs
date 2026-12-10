using CapaNegocios;

namespace CapaPresentacion;

// TODO: Formulario de CapaPresentacion; solo muestra y recoge datos, no valida contra la base
// TODO: Login - Ventana donde el cajero o el administrador escribe su usuario y contraseña
public partial class FrmLogin : Form
{
    // Panel del campo que tiene un error, para pintarle el borde rojo
    private Panel? panelConError = null;

    // Las reglas del login están en CapaNegocios, no en el formulario
    private readonly GestorLogin gestorLogin = new GestorLogin();

    public FrmLogin()
    {
        InitializeComponent();
        ssEstado.Renderer = new RenderizadorPlano();
    }

    // TODO: Llamadas asíncronas - async: mientras se consulta la base de datos, la ventana no se congela
    // TODO: Captura de error (try-catch) - Si la base no responde, se avisa con un mensaje y el programa no se cierra
    private async void btnIniciar_Click(object? sender, EventArgs e)
    {
        LimpiarError();

        if (string.IsNullOrWhiteSpace(txtUsuario.Text))
        {
            MostrarError("Escriba su usuario.", pnlUsuario, txtUsuario);
            return;
        }

        if (string.IsNullOrEmpty(txtContrasena.Text))
        {
            MostrarError("Escriba su contraseña.", pnlContrasena, txtContrasena);
            return;
        }

        btnIniciar.Enabled = false;
        btnCancelar.Enabled = false;
        Cursor = Cursors.WaitCursor;

        try
        {
            ResultadoLogin resultado = await gestorLogin.IniciarSesionAsync(txtUsuario.Text, txtContrasena.Text);

            if (resultado.Exito)
            {
                // TODO: Seguridad - Si entró con una clave temporal (la puso el administrador), primero debe cambiarla
                if (resultado.DebeCambiarClave)
                {
                    using FrmCambiarClave cambio = new FrmCambiarClave();
                    if (cambio.ShowDialog(this) != DialogResult.OK)
                    {
                        Sesion.Cerrar();
                        txtContrasena.Clear();
                        MostrarError("Debe cambiar la contraseña temporal para poder entrar.", pnlContrasena, txtContrasena);
                        return;
                    }
                }

                DialogResult = DialogResult.OK;   // cierra el login y el programa sigue
                return;
            }

            txtContrasena.Clear();
            MostrarError(resultado.Mensaje, pnlContrasena, txtContrasena);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message + "\n\nRevise que SQL Server esté encendido e intente de nuevo.",
                "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnIniciar.Enabled = true;
            btnCancelar.Enabled = true;
            Cursor = Cursors.Default;
        }
    }

    private void MostrarError(string mensaje, Panel panel, TextBox campo)
    {
        lblMensaje.Text = mensaje;
        panelConError = panel;
        panel.Invalidate();
        campo.Focus();
    }

    private void LimpiarError()
    {
        lblMensaje.Text = string.Empty;
        Panel? anterior = panelConError;
        panelConError = null;
        if (anterior != null)
            anterior.Invalidate();   // se vuelve a pintar su borde sin el rojo
    }

    // Pinta el borde hundido de las cajas de texto (verde con el foco, rojo con error)
    private void pnlCampo_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Panel panel)
            Tema.DibujarBordeCampo(panel, e.Graphics, panel == panelConError);
    }

    // Si se hace clic en el borde del panel, el cursor pasa a la caja de texto
    private void pnlCampo_Click(object? sender, EventArgs e)
    {
        if (sender is Panel panel && panel.Controls.Count > 0)
            panel.Controls[0].Focus();
    }

    // Al entrar o salir de una caja, se vuelve a pintar su borde (verde cuando tiene el foco)
    private void txtCampo_FocoCambio(object? sender, EventArgs e)
    {
        TextBox caja = (TextBox)sender!;
        caja.Parent!.Invalidate();   // el borde lo pinta el panel que contiene la caja
    }

    // Cuando el usuario vuelve a escribir, se quita el mensaje de error
    private void txtCampo_TextChanged(object? sender, EventArgs e)
    {
        if (panelConError != null)
            LimpiarError();
    }

    // Línea fina arriba de la barra de estado
    private void ssEstado_Paint(object? sender, PaintEventArgs e)
    {
        using Pen lapiz = new Pen(Tema.BordeCampo, 1);
        e.Graphics.DrawLine(lapiz, 0, 0, ssEstado.Width, 0);
    }
}
