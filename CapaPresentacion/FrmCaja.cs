using System.Globalization;
using CapaNegocios;

namespace CapaPresentacion;

// TODO: Arquitectura en capas - Pantalla de venta (punto de venta); las reglas y el guardado están en GestorCaja
// TODO: Caja - La cajera toca los productos, elige el cliente, recibe el efectivo y cobra
public partial class FrmCaja : Form
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly GestorCaja gestor = new GestorCaja();
    private Pedido pedido = new Pedido();
    private CategoriaProducto categoriaActual = CategoriaProducto.Desayuno;
    private bool ocupado = false;   // evita cobrar dos veces si se pulsa F5 muy rápido

    // FrmPrincipal lo pregunta antes de cambiar de cajero o de pantalla
    public bool TienePedidoEnCurso => !pedido.EstaVacio;

    public FrmCaja()
    {
        InitializeComponent();
        ConfigurarTabla();

        foreach (TipoCliente tipo in Enum.GetValues<TipoCliente>())
            cboCliente.Items.Add(tipo);

        // TODO: Eventos - Dos suscriptores del aviso de porciones bajas: esta pantalla y el archivo de avisos
        gestor.PorcionesBajas += MostrarAvisoPorciones;
        gestor.PorcionesBajas += RegistroAvisos.Anotar;

        EmpezarPedido();
    }

    private async void FrmCaja_Load(object? sender, EventArgs e)
    {
        await CargarMenuAsync();
    }

    // TODO: Llamadas asíncronas - Carga el menú sin congelar la pantalla
    private async Task CargarMenuAsync()
    {
        try
        {
            UseWaitCursor = true;
            await gestor.CargarMenuAsync();
            CrearBotonesCategorias();
            MostrarProductos();
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, $"{ex.Message}\n\nRevise que SQL Server esté encendido.",
                "Caja", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    // FrmPrincipal la llama al volver a la Caja: si no hay pedido a medias, trae las porciones al día
    public async Task AlVolverAsync()
    {
        if (!TienePedidoEnCurso)
            await CargarMenuAsync();
    }

    // ---------- Productos (izquierda) ----------

    // Un botón por cada categoría: Desayuno, Almuerzo, ..., Combos
    private void CrearBotonesCategorias()
    {
        flpCategorias.Controls.Clear();
        foreach (CategoriaProducto categoria in Enum.GetValues<CategoriaProducto>())
        {
            Button boton = new Button
            {
                Text = categoria.ObtenerEtiqueta(),
                Tag = categoria,
                AutoSize = true,
                MinimumSize = new Size(96, 38),
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(0, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F),
                Cursor = Cursors.Hand
            };
            boton.Click += BotonCategoria_Click;
            flpCategorias.Controls.Add(boton);
        }
        PintarCategorias();
    }

    private void BotonCategoria_Click(object? sender, EventArgs e)
    {
        if (sender is Button { Tag: CategoriaProducto categoria })
        {
            categoriaActual = categoria;
            PintarCategorias();
            MostrarProductos();
        }
    }

    // La categoría elegida va en verde; las demás en gris claro
    private void PintarCategorias()
    {
        foreach (Control control in flpCategorias.Controls)
        {
            if (control is not Button boton) continue;
            bool activa = boton.Tag is CategoriaProducto c && c == categoriaActual;
            boton.BackColor = activa ? Tema.Acento : Tema.Secundario;
            boton.ForeColor = activa ? Color.White : Tema.Texto;
            boton.FlatAppearance.BorderColor = activa ? Tema.Acento : Tema.BordeCampo;
        }
    }

    // Crea un botón por producto de la categoría elegida
    private void MostrarProductos()
    {
        flpProductos.SuspendLayout();
        foreach (Control anterior in flpProductos.Controls.Cast<Control>().ToList())
            anterior.Dispose();

        List<Producto> productos = gestor.ProductosDe(categoriaActual);
        if (productos.Count == 0)
        {
            flpProductos.Controls.Add(new Label
            {
                Text = "No hay productos en esta categoría.",
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(120, 114, 106),
                Margin = new Padding(0, 12, 0, 0)
            });
        }

        foreach (Producto producto in productos)
        {
            BotonProducto boton = new BotonProducto(producto);
            boton.Click += BotonProducto_Click;
            flpProductos.Controls.Add(boton);
        }
        flpProductos.ResumeLayout();
    }

    private void BotonProducto_Click(object? sender, EventArgs e)
    {
        if (sender is BotonProducto boton)
            AgregarAlPedido(boton.Producto);
    }

    // TODO: Captura de error (try-catch) - Si no alcanzan las porciones, se avisa y el pedido no cambia
    private void AgregarAlPedido(Producto producto)
    {
        try
        {
            pedido.Agregar(producto);
            LimpiarMensaje();
        }
        catch (PorcionesInsuficientesException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
        MostrarPedido();
    }

    // ---------- Pedido (derecha) ----------

    private void ConfigurarTabla()
    {
        dgvPedido.EnableHeadersVisualStyles = false;
        dgvPedido.ColumnHeadersDefaultCellStyle.BackColor = Tema.Secundario;
        dgvPedido.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.Secundario;
        dgvPedido.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Texto;
        dgvPedido.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
        dgvPedido.ColumnHeadersHeight = 34;
        dgvPedido.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgvPedido.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvPedido.DefaultCellStyle.ForeColor = Tema.Texto;
        dgvPedido.DefaultCellStyle.SelectionBackColor = Color.White;   // sin resaltar la fila
        dgvPedido.DefaultCellStyle.SelectionForeColor = Tema.Texto;
        dgvPedido.GridColor = Tema.BordePanel;

        dgvPedido.RowTemplate.Height = Tema.E(42);                     // alto para 2 renglones
        colProducto.DefaultCellStyle.WrapMode = DataGridViewTriState.True; // el nombre largo baja de renglón
        colProducto.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);

        // Columnas pequeñas con ancho fijo (el nombre del producto se queda con el resto)
        PonerAncho(colMenos, 26);
        PonerAncho(colCantidad, 38);
        PonerAncho(colMas, 26);
        PonerAncho(colImporte, 74);
        PonerAncho(colQuitar, 26);

        foreach (DataGridViewColumn columna in new DataGridViewColumn[] { colMenos, colMas, colQuitar, colCantidad })
        {
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columna.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 11F);
        }
        colCantidad.DefaultCellStyle.Font = new Font("Consolas", 10.5F);
        colImporte.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colImporte.DefaultCellStyle.Font = new Font("Consolas", 10F);
        colImporte.DefaultCellStyle.Padding = new Padding(0, 0, 4, 0);
        colImporte.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    // Ancho fijo de una columna, ajustado a la escala de la pantalla
    private static void PonerAncho(DataGridViewColumn columna, int ancho)
    {
        columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        columna.Width = Tema.E(ancho);
    }

    // Vuelve a pintar las líneas del pedido y los totales
    private void MostrarPedido()
    {
        dgvPedido.Rows.Clear();

        // TODO: Interfaces (IEnumerable) - El pedido se recorre con foreach gracias a IEnumerable<LineaPedido>
        foreach (LineaPedido linea in pedido)
        {
            int indice = dgvPedido.Rows.Add(linea.Producto.Nombre, "−", linea.Cantidad.ToString(), "+",
                                            linea.Subtotal.ToString("N2", culturaRD), "✕");
            dgvPedido.Rows[indice].Tag = linea;
        }
        dgvPedido.ClearSelection();

        int articulos = pedido.CantidadArticulos;
        lblPedidoTitulo.Text = articulos == 0 ? "Pedido nuevo"
                             : $"Pedido · {articulos} artículo{(articulos == 1 ? "" : "s")}";
        ActualizarTotales();
    }

    // Clic en −, + o ✕ de una línea
    private void dgvPedido_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvPedido.Rows[e.RowIndex].Tag is not LineaPedido linea) return;

        try
        {
            if (e.ColumnIndex == colMenos.Index)
                pedido.CambiarCantidad(linea, linea.Cantidad - 1);
            else if (e.ColumnIndex == colMas.Index)
                pedido.CambiarCantidad(linea, linea.Cantidad + 1);
            else if (e.ColumnIndex == colQuitar.Index)
                pedido.Quitar(linea);
            else
                return;

            LimpiarMensaje();
        }
        catch (PorcionesInsuficientesException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
        MostrarPedido();
    }

    // El ComboBox muestra "Docente / Empleado" en vez de "DocenteEmpleado"
    private void cboCliente_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Enum valor)
            e.Value = valor.ObtenerEtiqueta();
    }

    // El carnet solo se pide si el cliente es estudiante
    private void cboCliente_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboCliente.SelectedItem is not TipoCliente tipo) return;

        pedido.Cliente = tipo;
        bool esEstudiante = tipo == TipoCliente.Estudiante;
        lblCarnet.Visible = esEstudiante;
        pnlCarnet.Visible = esEstudiante;
        if (esEstudiante) txtCarnet.Focus();

        ActualizarTotales();
    }

    private void txtCarnet_TextChanged(object? sender, EventArgs e)
    {
        pedido.Carnet = txtCarnet.Text;
        ActualizarTotales();
    }

    private void txtRecibido_TextChanged(object? sender, EventArgs e)
    {
        ActualizarTotales();
    }

    // En el monto recibido solo se pueden escribir números, punto y coma
    private void txtRecibido_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
            e.Handled = true;
    }

    // Billetes rápidos: "Exacto" pone el total; los demás ponen ese monto
    private void btnRapido_Click(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: string valor }) return;

        decimal monto = valor == "0" ? pedido.Total : decimal.Parse(valor, culturaRD);
        txtRecibido.Text = monto.ToString("N2", culturaRD);
    }

    private decimal LeerRecibido()
    {
        return decimal.TryParse(txtRecibido.Text, NumberStyles.Number, culturaRD, out decimal monto) ? monto : 0;
    }

    // Subtotal, descuento (RN1), total y devuelta
    private void ActualizarTotales()
    {
        lblSubtotal.Text = "RD$ " + pedido.Subtotal.ToString("N2", culturaRD);

        lblDescuentoT.Text = pedido.PorcentajeDescuento > 0
            ? $"Descuento {pedido.Cliente.ObtenerEtiqueta().ToLower()} ({pedido.PorcentajeDescuento.ToString("P0", culturaRD)})"
            : "Descuento";
        lblDescuento.Text = "- RD$ " + pedido.Descuento.ToString("N2", culturaRD);

        lblTotal.Text = "RD$ " + pedido.Total.ToString("N2", culturaRD);

        decimal recibido = LeerRecibido();
        decimal devuelta = recibido - pedido.Total;
        if (txtRecibido.Text.Trim().Length == 0 || pedido.EstaVacio)
        {
            lblDevuelta.Text = "RD$ 0.00";
            lblDevuelta.ForeColor = Tema.Texto;
        }
        else if (devuelta < 0)
        {
            lblDevuelta.Text = "Faltan " + (-devuelta).ToString("N2", culturaRD);   // RN3: no alcanza
            lblDevuelta.ForeColor = Tema.Error;
        }
        else
        {
            lblDevuelta.Text = "RD$ " + devuelta.ToString("N2", culturaRD);
            lblDevuelta.ForeColor = Tema.Oliva;
        }
    }

    // ---------- Cobrar y cancelar ----------

    private void btnCobrar_Click(object? sender, EventArgs e)
    {
        _ = CobrarAsync();
    }

    // Lo llama el botón y también la tecla F5 desde FrmPrincipal
    public async Task CobrarAsync()
    {
        if (ocupado) return;
        ocupado = true;
        btnCobrar.Enabled = false;
        try
        {
            ResultadoCobro resultado = await gestor.CobrarAsync(pedido, LeerRecibido());
            if (!resultado.Exito)
            {
                MostrarMensaje(resultado.Mensaje, true);
                MostrarProductos();   // por si se recargó el menú (otra caja vendió algo)
                return;
            }

            // Se muestra el ticket; al cerrarlo, queda un pedido nuevo
            using (FrmTicket ventana = new FrmTicket(resultado.Ticket, resultado.Devuelta))
                ventana.ShowDialog(this);

            EmpezarPedido();
            MostrarProductos();   // los botones se pintan con las porciones nuevas
            MostrarMensaje(resultado.Mensaje, false);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Caja", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            ocupado = false;
            btnCobrar.Enabled = true;
        }
    }

    // RN4: para cancelar hay que dar el motivo; se guarda como Cancelado
    private async void btnCancelarPedido_Click(object? sender, EventArgs e)
    {
        if (pedido.EstaVacio)
        {
            MostrarMensaje("El pedido está vacío: no hay nada que cancelar.", true);
            return;
        }

        using FrmMotivo ventana = new FrmMotivo();
        if (ventana.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            ResultadoCobro resultado = await gestor.CancelarAsync(pedido, ventana.Motivo);
            if (resultado.Exito)
                EmpezarPedido();
            MostrarMensaje(resultado.Mensaje, !resultado.Exito);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Caja", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // F2: pedido nuevo. Si hay uno a medias, primero hay que cobrarlo o cancelarlo (RN4)
    public void NuevoPedido()
    {
        if (TienePedidoEnCurso)
        {
            MostrarMensaje("Primero cobre o cancele el pedido actual.", true);
            return;
        }
        EmpezarPedido();
    }

    // Deja la pantalla lista para el siguiente cliente
    private void EmpezarPedido()
    {
        pedido = new Pedido();
        cboCliente.SelectedItem = TipoCliente.Visitante;
        txtCarnet.Clear();
        txtRecibido.Clear();
        LimpiarMensaje();
        MostrarPedido();
    }

    // ---------- Avisos y mensajes ----------

    // TODO: Eventos - Suscriptor 1: muestra en pantalla el aviso que dispara GestorCaja
    private void MostrarAvisoPorciones(object? sender, PorcionesBajasEventArgs e)
    {
        lblAviso.Text = "⚠  " + e.Texto;
        lblAviso.ForeColor = e.Agotado ? Tema.Error : Tema.Ambar;
        pnlAviso.Visible = true;
    }

    private void MostrarMensaje(string mensaje, bool esError)
    {
        lblMensaje.Text = mensaje;
        lblMensaje.ForeColor = esError ? Tema.Error : Tema.Oliva;
    }

    private void LimpiarMensaje()
    {
        lblMensaje.Text = string.Empty;
    }

    // ---------- Dibujo ----------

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
        pnlCarnet.Invalidate();
        pnlRecibido.Invalidate();
    }

    // Línea que separa el pedido de los productos
    private void pnlPedido_Paint(object? sender, PaintEventArgs e)
    {
        using Pen lapiz = new Pen(Tema.BordePanel, 1);
        e.Graphics.DrawLine(lapiz, 0, 0, 0, pnlPedido.Height);
    }

    // Línea arriba de los totales
    private void pnlCobro_Paint(object? sender, PaintEventArgs e)
    {
        using Pen lapiz = new Pen(Tema.BordePanel, 1);
        e.Graphics.DrawLine(lapiz, 0, 0, pnlCobro.Width, 0);
    }
}
