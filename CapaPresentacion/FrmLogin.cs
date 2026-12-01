namespace CapaPresentacion;

// TODO: Arquitectura en capas - Formulario de CapaPresentacion; solo muestra y recoge datos, no valida contra la base
// TODO: Login - Ventana donde el cajero o el administrador escribe su usuario y contraseña
public partial class FrmLogin : Form
{
    // Panel del campo que tiene un error, para pintarle el borde rojo
    private Panel? panelConError = null;

    public FrmLogin()
    {
        InitializeComponent();
        ssEstado.Renderer = new RenderizadorPlano();
    }

    private void btnIniciar_Click(object? sender, EventArgs e)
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

        // TODO: Login - Aquí se validará contra la base de datos con GestorLogin (CapaNegocios) en el siguiente paso
        DialogResult = DialogResult.OK;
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
        anterior?.Invalidate();
    }

    // Pinta el borde fino de las cajas de texto (en vez del borde 3D viejo de Windows)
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
        (sender as Control)?.Parent?.Invalidate();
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
