using System.Globalization;
using CapaNegocios;

namespace CapaPresentacion;

// TODO: Arquitectura en capas - Pantalla de CapaPresentacion; los cálculos y las reglas están en GestorCierre
// TODO: Cierre del día - El administrador genera el reporte del día, lo imprime y cierra la caja
public partial class FrmCierre : Form
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly GestorCierre gestor = new GestorCierre();
    private ReporteCierre? reporte = null;                 // el último reporte generado
    private CancellationTokenSource? cancelacion = null;   // para detener el reporte con el botón Cancelar
    private bool listo = false;

    public FrmCierre()
    {
        InitializeComponent();
        dtpFecha.Value = DateTime.Today;
        dtpFecha.MaxDate = DateTime.Today;   // no se puede cerrar un día que no ha llegado
        LimpiarReporte();
    }

    // Al abrir, genera de una vez el reporte de hoy
    private async void FrmCierre_Load(object? sender, EventArgs e)
    {
        listo = true;
        await GenerarAsync();
    }

    private async void btnGenerar_Click(object? sender, EventArgs e)
    {
        await GenerarAsync();
    }

    // TODO: Llamadas asíncronas con progreso y cancelación - La barra avanza con cada paso y se puede cancelar
    private async Task GenerarAsync()
    {
        LimpiarReporte();
        cancelacion = new CancellationTokenSource();
        btnGenerar.Enabled = false;
        dtpFecha.Enabled = false;
        btnCancelar.Enabled = true;

        // Progress<T> ejecuta esto en la pantalla cada vez que GestorCierre avisa un avance
        var progreso = new Progress<AvanceCierre>(avance =>
        {
            pnlBarra.Width = pnlBarraFondo.Width * avance.Porcentaje / 100;
            lblProgreso.Text = $"{avance.Paso}  {avance.Porcentaje} %";
        });

        try
        {
            reporte = await gestor.GenerarAsync(dtpFecha.Value.Date, progreso, cancelacion.Token);
            MostrarReporte(reporte);
        }
        catch (OperationCanceledException)
        {
            pnlBarra.Width = 0;
            lblProgreso.Text = "Reporte cancelado. Pulse Generar reporte para intentarlo otra vez.";
        }
        catch (ErrorConexionException ex)
        {
            pnlBarra.Width = 0;
            lblProgreso.Text = "No se pudo generar el reporte.";
            MessageBox.Show(this, $"{ex.Message}\n\nRevise que SQL Server esté encendido.",
                "Cierre del día", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            cancelacion.Dispose();
            cancelacion = null;
            btnGenerar.Enabled = true;
            dtpFecha.Enabled = true;
            btnCancelar.Enabled = false;
        }
    }

    // Pide detener el reporte; GestorCierre lo nota en la siguiente pausa y lanza OperationCanceledException
    private void btnCancelar_Click(object? sender, EventArgs e)
    {
        cancelacion?.Cancel();
    }

    private void MostrarReporte(ReporteCierre r)
    {
        lblTotal.Text = "RD$ " + r.TotalVendido.ToString("N2", culturaRD);
        lblPedidos.Text = $"Pedidos cobrados: {r.PedidosCobrados}";
        lblCancelados.Text = $"Cancelados: {r.Cancelados}";
        lblPorEntregar.Text = $"Cobrados sin entregar: {r.PorEntregar}";
        lblPorEntregar.ForeColor = r.PorEntregar > 0 ? Tema.Ambar : Tema.Texto;
        lblDescuentos.Text = "Descuentos dados: RD$ " + r.Descuentos.ToString("N2", culturaRD);

        // Cuadre de cajas: la suma de sobrantes y faltantes de los cierres de turno
        if (r.Cuadres.Count == 0)
        {
            lblCajas.Text = "Cuadre de cajas: ningún turno cerrado";
            lblCajas.ForeColor = Tema.Ambar;
        }
        else
        {
            lblCajas.Text = $"Cuadre de cajas ({r.Cuadres.Count} turnos): {GestorCuadre.DescribirDiferencia(r.DiferenciaCajas).ToLower()}";
            lblCajas.ForeColor = r.DiferenciaCajas == 0 ? Tema.Oliva : r.DiferenciaCajas > 0 ? Tema.Ambar : Tema.Error;
        }
        if (r.CajerosSinCuadre.Count > 0)
            lblCajas.Text += $"\nSin cerrar turno: {string.Join(", ", r.CajerosSinCuadre)}";

        txtReporte.Text = r.Texto;

        if (r.YaCerrado)
        {
            lblEstadoCierre.Text = $"✔ Este día ya lo cerró {r.CerradoPor}.";
            lblEstadoCierre.ForeColor = Tema.Oliva;
        }
        else
        {
            lblEstadoCierre.Text = "Este día todavía no se ha cerrado.";
            lblEstadoCierre.ForeColor = Tema.Ambar;
        }

        btnImprimir.Enabled = true;
        btnCerrarDia.Enabled = !r.YaCerrado && Sesion.EsAdministrador;
    }

    private void LimpiarReporte()
    {
        reporte = null;
        pnlBarra.Width = 0;
        txtReporte.Clear();
        lblTotal.Text = "RD$ 0.00";
        lblPedidos.Text = "Pedidos cobrados: —";
        lblCancelados.Text = "Cancelados: —";
        lblPorEntregar.Text = "Cobrados sin entregar: —";
        lblPorEntregar.ForeColor = Tema.Texto;
        lblDescuentos.Text = "Descuentos dados: —";
        lblCajas.Text = "Cuadre de cajas: —";
        lblCajas.ForeColor = Tema.Texto;
        lblEstadoCierre.Text = string.Empty;
        lblMensaje.Text = string.Empty;
        btnImprimir.Enabled = false;
        btnCerrarDia.Enabled = false;
    }

    // Al cambiar de día se borra el reporte anterior hasta que se genere el nuevo
    private void dtpFecha_ValueChanged(object? sender, EventArgs e)
    {
        if (!listo) return;
        LimpiarReporte();
        lblProgreso.Text = "Pulse Generar reporte para ver este día.";
    }

    private void btnImprimir_Click(object? sender, EventArgs e)
    {
        if (reporte != null)
            ImpresoraTexto.Imprimir(this, reporte.Texto, $"Cierre {reporte.Fecha:yyyy-MM-dd}");
    }

    // Guarda el cierre; desde ese momento la Caja ya no cobra más ese día
    private async void btnCerrarDia_Click(object? sender, EventArgs e)
    {
        if (reporte == null) return;

        string aviso = $"¿Cerrar el día {reporte.Fecha.ToString("dd/MM/yyyy", culturaRD)} con un total de " +
                       $"RD$ {reporte.TotalVendido.ToString("N2", culturaRD)}?";
        if (reporte.PorEntregar > 0)
            aviso += $"\n\nOjo: hay {reporte.PorEntregar} pedido(s) cobrado(s) sin entregar.";
        if (reporte.CajerosSinCuadre.Count > 0)
            aviso += $"\n\nOjo: no han cerrado su turno: {string.Join(", ", reporte.CajerosSinCuadre)}.";
        if (reporte.Fecha == DateTime.Today)
            aviso += "\n\nDespués del cierre la Caja no podrá cobrar más pedidos hoy.";

        if (MessageBox.Show(this, aviso, "Cerrar el día", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            ResultadoOperacion resultado = await gestor.CerrarDiaAsync(reporte);
            if (resultado.Exito)
                await GenerarAsync();   // se vuelve a generar para que diga "ya cerrado"
            lblMensaje.Text = resultado.Mensaje;
            lblMensaje.ForeColor = resultado.Exito ? Tema.Oliva : Tema.Error;
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Cierre del día", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void pnlAcciones_Paint(object? sender, PaintEventArgs e)
    {
        using Pen lapiz = new Pen(Tema.BordePanel, 1);
        e.Graphics.DrawLine(lapiz, 0, 0, pnlAcciones.Width, 0);
    }
}
