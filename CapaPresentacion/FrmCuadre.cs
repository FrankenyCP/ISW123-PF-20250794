using System.Globalization;
using CapaNegocios;

namespace CapaPresentacion;

// TODO: Cierre de turno - El cajero cuenta el efectivo de sus ventas y el sistema le dice si cuadra
public partial class FrmCuadre : Form
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly GestorCuadre gestor = new GestorCuadre();
    private TurnoActual? turno = null;

    public FrmCuadre()
    {
        InitializeComponent();
        lblInstruccion.Text = $"{Sesion.NombreCompleto} · cuente el efectivo de sus ventas";
    }

    // TODO: Llamadas asíncronas - Al abrir, trae lo que cobró en este turno sin congelar la ventana
    private async void FrmCuadre_Load(object? sender, EventArgs e)
    {
        try
        {
            turno = await gestor.ObtenerTurnoActualAsync();
            string desde;
            if (turno.Desde == DateTime.Today)
                desde = "desde que empezó el día";
            else
                desde = "desde las " + turno.Desde.ToString("hh:mm tt", culturaRD);
            lblTurno.Text = $"Pedidos cobrados {desde}: {turno.Pedidos}";
            lblSistema.Text = turno.TotalSistema.ToString("N2", culturaRD);
            ActualizarDiferencia();
            txtContado.Focus();
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Cerrar turno", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DialogResult = DialogResult.Cancel;
        }
    }

    private decimal LeerContado()
    {
        // TryParse intenta convertir el texto en número; si no puede (está vacío o mal escrito) devuelve false
        decimal monto;
        if (decimal.TryParse(txtContado.Text, NumberStyles.Number, culturaRD, out monto))
            return monto;
        return 0;
    }

    // Mientras escribe lo que contó, se ve si cuadra, sobra o falta
    private void ActualizarDiferencia()
    {
        if (turno == null) return;

        decimal diferencia = LeerContado() - turno.TotalSistema;
        if (txtContado.Text.Trim().Length == 0)
        {
            lblDiferencia.Text = "Escriba cuánto contó.";
            lblDiferencia.ForeColor = Tema.Texto;
            return;
        }

        lblDiferencia.Text = GestorCuadre.DescribirDiferencia(diferencia);
        if (diferencia == 0)
            lblDiferencia.ForeColor = Tema.Oliva;   // cuadra
        else if (diferencia > 0)
            lblDiferencia.ForeColor = Tema.Ambar;   // sobra
        else
            lblDiferencia.ForeColor = Tema.Error;   // falta
    }

    private void txtContado_TextChanged(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;
        ActualizarDiferencia();
    }

    // En el monto solo se pueden escribir números, punto y coma
    private void txtContado_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
            e.Handled = true;
    }

    private void txtNota_TextChanged(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;
    }

    private async void btnCerrarTurno_Click(object? sender, EventArgs e)
    {
        if (turno == null) return;
        if (txtContado.Text.Trim().Length == 0)
        {
            lblError.Text = "Escriba cuánto efectivo contó.";
            txtContado.Focus();
            return;
        }

        btnCerrarTurno.Enabled = false;
        try
        {
            // Las reglas (que haya ventas, explicar la diferencia) las revisa GestorCuadre
            ResultadoOperacion resultado = await gestor.CerrarTurnoAsync(turno, LeerContado(), txtNota.Text);
            if (!resultado.Exito)
            {
                lblError.Text = resultado.Mensaje;
                return;
            }

            MessageBox.Show(this, resultado.Mensaje + "\n\nAhora se cerrará su sesión.", "Cerrar turno",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Cerrar turno", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnCerrarTurno.Enabled = true;
        }
    }

    private void pnlCampo_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Panel panel)
            Tema.DibujarBordeCampo(panel, e.Graphics, false);
    }

    private void pnlCampo_Click(object? sender, EventArgs e)
    {
        if (sender is Panel panel && panel.Controls.Count > 0)
            panel.Controls[0].Focus();
    }

    private void txtCampo_FocoCambio(object? sender, EventArgs e)
    {
        pnlContado.Invalidate();
        pnlNota.Invalidate();
    }

    // El total del sistema se ve como un campo hundido (de solo lectura)
    private void lblValor_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Label etiqueta)
            Tema.DibujarBordeCampo(etiqueta, e.Graphics, false);
    }
}
