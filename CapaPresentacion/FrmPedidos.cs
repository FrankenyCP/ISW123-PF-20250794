using System.Globalization;
using CapaNegocios;

namespace CapaPresentacion;

// TODO: Arquitectura en capas - Pantalla de CapaPresentacion; los datos y las reglas están en GestorPedidos
// TODO: Pedidos del día - Lista de lo vendido hoy: marcar entregado (RN4) y volver a ver o imprimir el ticket
public partial class FrmPedidos : Form
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly GestorPedidos gestor = new GestorPedidos();
    private List<PedidoRegistrado> pedidos = new List<PedidoRegistrado>();
    private bool listo = false;   // evita cargar dos veces mientras se arma la pantalla

    public FrmPedidos()
    {
        InitializeComponent();
        ConfigurarTabla();

        cboEstado.Items.Add("Todos los estados");
        foreach (EstadoPedido estado in Enum.GetValues<EstadoPedido>())
        {
            if (estado != EstadoPedido.Abierto)   // los abiertos no se guardan: viven en la Caja
                cboEstado.Items.Add(estado);
        }
        cboEstado.SelectedIndex = 0;

        dtpFecha.Value = DateTime.Today;
        dtpFecha.MaxDate = DateTime.Today;   // no hay pedidos del futuro
    }

    private async void FrmPedidos_Load(object? sender, EventArgs e)
    {
        await CargarAsync();
        listo = true;
    }

    // TODO: Llamadas asíncronas - Trae los pedidos del día elegido sin congelar la pantalla
    private async Task CargarAsync()
    {
        try
        {
            UseWaitCursor = true;
            pedidos = await gestor.ObtenerDelDiaAsync(dtpFecha.Value.Date);
            MostrarLista();
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, $"{ex.Message}\n\nRevise que SQL Server esté encendido.",
                "Pedidos del día", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void ConfigurarTabla()
    {
        dgvPedidos.EnableHeadersVisualStyles = false;
        dgvPedidos.ColumnHeadersDefaultCellStyle.BackColor = Tema.Secundario;
        dgvPedidos.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.Secundario;
        dgvPedidos.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Texto;
        dgvPedidos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
        dgvPedidos.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvPedidos.ColumnHeadersHeight = Tema.E(28);
        dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgvPedidos.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvPedidos.DefaultCellStyle.ForeColor = Tema.Texto;
        dgvPedidos.DefaultCellStyle.BackColor = Color.White;
        dgvPedidos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 224);   // verde muy suave
        dgvPedidos.DefaultCellStyle.SelectionForeColor = Tema.Texto;
        dgvPedidos.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvPedidos.RowTemplate.Height = Tema.E(28);
        dgvPedidos.GridColor = Tema.BordePanel;

        // Filas alternas: una blanca y una crema claro
        dgvPedidos.AlternatingRowsDefaultCellStyle.BackColor = Tema.FilaAlterna;
        dgvPedidos.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 224);

        colNumero.DefaultCellStyle.Font = new Font("Consolas", 9.5F);
        colTotal.DefaultCellStyle.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
        colTotal.DefaultCellStyle.ForeColor = Tema.Acento;                 // el dinero va en verde
        colTotal.DefaultCellStyle.SelectionForeColor = Tema.Acento;
        colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colTotal.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        colEstado.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
    }

    // Llena la tabla con lo que coincide con el estado y la búsqueda, y actualiza los números de arriba
    private void MostrarLista()
    {
        // Se recuerda qué pedido estaba elegido para volver a marcarlo después (null = ninguno)
        int? idSeleccionado = null;
        PedidoRegistrado? elegido = PedidoSeleccionado();
        if (elegido != null)
            idSeleccionado = elegido.IdPedido;

        // Estado elegido en la lista; si eligieron "Todos", queda null
        EstadoPedido? estado = null;
        if (cboEstado.SelectedItem is EstadoPedido elegidoEnLista)
            estado = elegidoEnLista;
        List<PedidoRegistrado> visibles = gestor.Filtrar(pedidos, estado, txtBuscar.Text);

        dgvPedidos.Rows.Clear();
        foreach (PedidoRegistrado p in visibles)
        {
            string cliente = p.Cliente.ObtenerEtiqueta();

            int indice = dgvPedidos.Rows.Add(
                p.IdPedido.ToString("D6"),
                p.FechaHora.ToString("hh:mm tt", culturaRD),
                p.Cajero,
                cliente,
                p.Estado.ToString(),
                p.Total.ToString("N2", culturaRD));

            DataGridViewRow fila = dgvPedidos.Rows[indice];
            fila.Tag = p;
            fila.Cells[colEstado.Index].Style.ForeColor = ColorDeEstado(p.Estado);
            if (p.Estado == EstadoPedido.Cancelado)
            {
                // El cancelado se ve apagado, también su total (no se cobró)
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(150, 145, 138);
                fila.Cells[colTotal.Index].Style.ForeColor = Color.FromArgb(150, 145, 138);
                fila.Cells[colTotal.Index].Style.SelectionForeColor = Color.FromArgb(150, 145, 138);
            }
        }

        // Vuelve a marcar el que estaba elegido
        dgvPedidos.ClearSelection();
        foreach (DataGridViewRow fila in dgvPedidos.Rows)
        {
            if (fila.Tag is PedidoRegistrado p && p.IdPedido == idSeleccionado)
                fila.Selected = true;
        }

        // Resumen del día en campos de solo lectura
        ResumenDia resumen = gestor.Resumir(pedidos);
        lblPedidos.Text = resumen.Pedidos.ToString();
        lblVendido.Text = resumen.Vendido.ToString("N2", culturaRD);
        lblPorEntregar.Text = resumen.PorEntregar.ToString();
        if (resumen.PorEntregar > 0)
            lblPorEntregar.ForeColor = Tema.Ambar;
        else
            lblPorEntregar.ForeColor = Tema.Texto;
        lblCancelados.Text = resumen.Cancelados.ToString();
        if (resumen.Cancelados > 0)
            lblCancelados.ForeColor = Tema.Error;
        else
            lblCancelados.ForeColor = Tema.Texto;
        ActualizarBotones();
    }

    // Verde = entregado, ámbar = pagado (falta entregar), rojo = cancelado
    private static Color ColorDeEstado(EstadoPedido estado)
    {
        switch (estado)
        {
            case EstadoPedido.Entregado:
                return Tema.Oliva;
            case EstadoPedido.Pagado:
                return Tema.Ambar;
            case EstadoPedido.Cancelado:
                return Tema.Error;
            default:
                return Tema.Texto;
        }
    }

    private PedidoRegistrado? PedidoSeleccionado()
    {
        if (dgvPedidos.SelectedRows.Count == 0) return null;
        return dgvPedidos.SelectedRows[0].Tag as PedidoRegistrado;
    }

    private void dgvPedidos_SelectionChanged(object? sender, EventArgs e)
    {
        ActualizarBotones();
    }

    // Los botones y el detalle de abajo dependen del pedido elegido
    private void ActualizarBotones()
    {
        PedidoRegistrado? p = PedidoSeleccionado();
        btnTicket.Enabled = p != null;
        btnEntregar.Enabled = p != null && p.SePuedeEntregar;

        if (p == null)
        {
            lblDetalle.Text = "Seleccione un pedido. Doble clic para ver su ticket.";
            lblDetalle.ForeColor = Color.FromArgb(120, 114, 106);
        }
        else if (p.Estado == EstadoPedido.Cancelado)
        {
            lblDetalle.Text = $"Pedido N.º {p.IdPedido:D6} cancelado. Motivo: {p.MotivoCancelacion}";
            lblDetalle.ForeColor = Tema.Error;
        }
        else
        {
            string devuelta = "";
            if (p.MontoRecibido.HasValue)
            {
                decimal recibido = p.MontoRecibido.Value;
                devuelta = $" · recibió RD$ {recibido.ToString("N2", culturaRD)}, devuelta RD$ {(recibido - p.Total).ToString("N2", culturaRD)}";
            }
            lblDetalle.Text = $"Pedido N.º {p.IdPedido:D6} · {p.Estado.ToString().ToLower()}{devuelta}";
            lblDetalle.ForeColor = Tema.Texto;
        }
    }

    private async void dtpFecha_ValueChanged(object? sender, EventArgs e)
    {
        if (!listo) return;
        await CargarAsync();
    }

    private void Filtros_Cambiaron(object? sender, EventArgs e)
    {
        MostrarLista();
    }

    private async void btnActualizar_Click(object? sender, EventArgs e)
    {
        await CargarAsync();
    }

    // RN4: Pagado → Entregado
    private async void btnEntregar_Click(object? sender, EventArgs e)
    {
        PedidoRegistrado? p = PedidoSeleccionado();
        if (p == null) return;

        try
        {
            ResultadoOperacion resultado = await gestor.MarcarEntregadoAsync(p);
            if (!resultado.Exito)
            {
                MessageBox.Show(this, resultado.Mensaje, "Pedidos del día", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await CargarAsync();   // por si otro usuario lo cambió
                return;
            }
            MostrarLista();
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Pedidos del día", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTicket_Click(object? sender, EventArgs e)
    {
        _ = VerTicketAsync();
    }

    private void dgvPedidos_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            _ = VerTicketAsync();
    }

    // Abre la copia del ticket (desde ahí también se puede imprimir o guardar en PDF)
    private async Task VerTicketAsync()
    {
        PedidoRegistrado? p = PedidoSeleccionado();
        if (p == null) return;

        try
        {
            string ticket = await gestor.ObtenerTicketAsync(p);
            using FrmTicket ventana = new FrmTicket(ticket, p.IdPedido);
            ventana.ShowDialog(this);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Pedidos del día", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------- Dibujo ----------

    private void pnlBuscar_Paint(object? sender, PaintEventArgs e)
    {
        Tema.DibujarBordeCampo(pnlBuscar, e.Graphics, false);
    }

    private void pnlBuscar_Click(object? sender, EventArgs e)
    {
        txtBuscar.Focus();
    }

    private void txtBuscar_FocoCambio(object? sender, EventArgs e)
    {
        pnlBuscar.Invalidate();
    }

    // Los números del resumen se ven como campos hundidos (de solo lectura)
    private void lblValor_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Label etiqueta)
            Tema.DibujarBordeCampo(etiqueta, e.Graphics, false);
    }
}
