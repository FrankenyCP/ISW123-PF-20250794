namespace CapaPresentacion;

// TODO: Caja - Ventana que pide el motivo antes de cancelar un pedido (RN4)
public partial class FrmMotivo : Form
{
    // El motivo que escribió la cajera; FrmCaja lo lee después de cerrar la ventana
    public string Motivo
    {
        get { return txtMotivo.Text.Trim(); }
    }

    public FrmMotivo()
    {
        InitializeComponent();
    }

    // Los motivos rápidos llenan la caja de texto con un clic
    private void btnMotivoRapido_Click(object? sender, EventArgs e)
    {
        if (sender is Button boton)
        {
            txtMotivo.Text = boton.Text;
            lblError.Text = string.Empty;
        }
    }

    private void btnConfirmar_Click(object? sender, EventArgs e)
    {
        if (Motivo.Length == 0)
        {
            lblError.Text = "Escriba o escoja el motivo de la cancelación.";
            txtMotivo.Focus();
            return;
        }
        DialogResult = DialogResult.OK;
    }

    private void txtMotivo_TextChanged(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;
        pnlMotivo.Invalidate();
    }

    private void pnlMotivo_Paint(object? sender, PaintEventArgs e)
    {
        Tema.DibujarBordeCampo(pnlMotivo, e.Graphics, lblError.Text.Length > 0);
    }

    private void txtMotivo_FocoCambio(object? sender, EventArgs e)
    {
        pnlMotivo.Invalidate();
    }
}
