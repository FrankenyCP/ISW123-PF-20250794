using CapaNegocios;

namespace CapaPresentacion;

// TODO: Seguridad - Ventana que obliga a cambiar la clave temporal que puso el administrador
public partial class FrmCambiarClave : Form
{
    private readonly GestorLogin gestor = new GestorLogin();
    private Panel? campoConError = null;

    public FrmCambiarClave()
    {
        InitializeComponent();
        lblInstruccion.Text = $"{Sesion.NombreCompleto}, su clave actual es temporal.";
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        btnGuardar.Enabled = false;
        try
        {
            // Las reglas (6 caracteres, iguales, distinta a la temporal) las revisa GestorLogin
            ResultadoOperacion resultado = await gestor.CambiarMiContrasenaAsync(txtNueva.Text, txtConfirmar.Text);
            if (resultado.Exito)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            lblError.Text = resultado.Mensaje;
            // Se marca en rojo el campo que tiene el problema
            if (resultado.Mensaje.Contains("confirmación"))
                campoConError = pnlConfirmar;
            else
                campoConError = pnlNueva;
            pnlNueva.Invalidate();
            pnlConfirmar.Invalidate();
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Cambiar contraseña", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGuardar.Enabled = true;
        }
    }

    private void txtCampo_TextChanged(object? sender, EventArgs e)
    {
        if (campoConError == null) return;
        lblError.Text = string.Empty;
        campoConError = null;
        pnlNueva.Invalidate();
        pnlConfirmar.Invalidate();
    }

    private void pnlCampo_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Panel panel)
            Tema.DibujarBordeCampo(panel, e.Graphics, panel == campoConError);
    }

    private void pnlCampo_Click(object? sender, EventArgs e)
    {
        if (sender is Panel panel && panel.Controls.Count > 0)
            panel.Controls[0].Focus();
    }

    private void txtCampo_FocoCambio(object? sender, EventArgs e)
    {
        pnlNueva.Invalidate();
        pnlConfirmar.Invalidate();
    }
}
