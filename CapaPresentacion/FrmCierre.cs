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
    private CancellationTokenSource? cancelacion = null;   // para detener el reporte (el botón Actualizar cambia a Detener)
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

    // Un solo botón: si no se está generando, actualiza el reporte; si se está generando, lo detiene
    private async void btnActualizar_Click(object? sender, EventArgs e)
    {
        if (cancelacion != null)
        {
            // TODO: Cancelación - Pide detener el reporte; GestorCierre lo nota en la siguiente pausa
            cancelacion.Cancel();
            return;
        }
        await GenerarAsync();
    }

    // TODO: Llamadas asíncronas con progreso y cancelación - El avance se muestra como texto y se puede detener
    private async Task GenerarAsync()
    {
        LimpiarReporte();
        cancelacion = new CancellationTokenSource();
        btnActualizar.Text = "Detener";
        btnActualizar.BackColor = Tema.Error;     // rojo mientras se puede detener
        btnActualizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 48, 48);
        dtpFecha.Enabled = false;

        // Progress<T> ejecuta esto en la pantalla cada vez que GestorCierre avisa un avance
        // "avance => { ... }" es una lambda: un método sin nombre que recibe el avance y lo muestra
        var progreso = new Progress<AvanceCierre>(avance =>
        {
            lblProgreso.Text = $"{avance.Paso}  {avance.Porcentaje} %";
            lblProgreso.ForeColor = Tema.Texto;
        });

        try
        {
            reporte = await gestor.GenerarAsync(dtpFecha.Value.Date, progreso, cancelacion.Token);
            MostrarReporte(reporte);
        }
        catch (OperationCanceledException)
        {
            lblProgreso.Text = "Reporte detenido. Pulse Actualizar para generarlo otra vez.";
            lblProgreso.ForeColor = Tema.Ambar;
        }
        catch (ErrorConexionException ex)
        {
            lblProgreso.Text = "No se pudo generar el reporte.";
            lblProgreso.ForeColor = Tema.Error;
            MessageBox.Show(this, $"{ex.Message}\n\nRevise que SQL Server esté encendido.",
                "Cierre del día", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            cancelacion.Dispose();
            cancelacion = null;
            btnActualizar.Text = "Actualizar";
            btnActualizar.BackColor = Tema.Acento;
            btnActualizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            dtpFecha.Enabled = true;
        }
    }

    private void MostrarReporte(ReporteCierre r)
    {
        // Los montos van sin "RD$": la etiqueta de cada campo ya lo dice
        lblTotal.Text = r.TotalVendido.ToString("N2", culturaRD);
        lblPedidos.Text = r.PedidosCobrados.ToString();
        lblCancelados.Text = r.Cancelados.ToString();
        lblPorEntregar.Text = r.PorEntregar.ToString();
        if (r.PorEntregar > 0)
            lblPorEntregar.ForeColor = Tema.Ambar;   // hay pedidos cobrados sin entregar
        else
            lblPorEntregar.ForeColor = Tema.Texto;
        lblDescuentos.Text = r.Descuentos.ToString("N2", culturaRD);

        // Cuadre de cajas: la suma de sobrantes y faltantes de los cierres de turno
        if (r.Cuadres.Count == 0)
        {
            lblCajas.Text = "Ningún turno cerrado todavía.";
            lblCajas.ForeColor = Tema.Ambar;
        }
        else
        {
            string diferencia = GestorCuadre.DescribirDiferencia(r.DiferenciaCajas);   // "Faltante de RD$ 50.00"
            string primeraLetra = diferencia.Substring(0, 1).ToLower();   // "F" → "f"
            string resto = diferencia.Substring(1);                       // "altante de RD$ 50.00"
            lblCajas.Text = $"{r.Cuadres.Count} turno(s) cerrado(s): {primeraLetra}{resto}.";

            if (r.DiferenciaCajas == 0)
                lblCajas.ForeColor = Tema.Oliva;   // cuadra
            else if (r.DiferenciaCajas > 0)
                lblCajas.ForeColor = Tema.Ambar;   // sobra
            else
                lblCajas.ForeColor = Tema.Error;   // falta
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
        txtReporte.Clear();
        lblTotal.Text = "0.00";
        lblPedidos.Text = "—";
        lblCancelados.Text = "—";
        lblPorEntregar.Text = "—";
        lblPorEntregar.ForeColor = Tema.Texto;
        lblDescuentos.Text = "—";
        lblCajas.Text = "—";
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
        lblProgreso.Text = "Pulse Actualizar para ver este día.";
        lblProgreso.ForeColor = Tema.Texto;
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
            if (resultado.Exito)
                lblMensaje.ForeColor = Tema.Oliva;
            else
                lblMensaje.ForeColor = Tema.Error;
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Cierre del día", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Los números del resumen se ven como campos hundidos (de solo lectura)
    private void lblValor_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Label etiqueta)
            Tema.DibujarBordeCampo(etiqueta, e.Graphics, false);
    }
}
