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
    private bool ocupado = false;   // evita cobrar dos veces si se pulsa el botón muy rápido

    // FrmPrincipal lo pregunta antes de cambiar de cajero o de pantalla
    public bool TienePedidoEnCurso
    {
        get { return !pedido.EstaVacio; }
    }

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
                MinimumSize = new Size(Tema.E(92), Tema.E(34)),
                Padding = new Padding(8, 0, 8, 0),
                Margin = new Padding(0, 0, 6, 0),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9F),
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
            Button boton = (Button)control;                         // en ese panel solo hay botones
            CategoriaProducto categoria = (CategoriaProducto)boton.Tag!;  // cada botón guarda su categoría en Tag

            if (categoria == categoriaActual)
            {
                boton.BackColor = Tema.Acento;                      // la elegida: verde
                boton.ForeColor = Color.White;
                boton.FlatAppearance.BorderColor = Tema.Acento;
            }
            else
            {
                boton.BackColor = Tema.Secundario;                  // las demás: gris claro
                boton.ForeColor = Tema.Texto;
                boton.FlatAppearance.BorderColor = Tema.BordeCampo;
            }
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
        dgvPedido.ColumnHeadersHeight = Tema.E(28);
        dgvPedido.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgvPedido.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvPedido.DefaultCellStyle.ForeColor = Tema.Texto;
        dgvPedido.DefaultCellStyle.BackColor = Color.White;
        dgvPedido.DefaultCellStyle.SelectionBackColor = Color.White;   // sin resaltar la fila
        dgvPedido.DefaultCellStyle.SelectionForeColor = Tema.Texto;

        // Filas alternas: una blanca y una crema claro, para seguir la línea con la vista
        dgvPedido.AlternatingRowsDefaultCellStyle.BackColor = Tema.FilaAlterna;
        dgvPedido.AlternatingRowsDefaultCellStyle.SelectionBackColor = Tema.FilaAlterna;
        dgvPedido.GridColor = Tema.BordePanel;

        dgvPedido.RowTemplate.Height = Tema.E(36);                     // alto para 2 renglones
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
        if (articulos == 0)
            grpPedido.Text = "Pedido nuevo";
        else if (articulos == 1)
            grpPedido.Text = "Pedido · 1 artículo";
        else
            grpPedido.Text = $"Pedido · {articulos} artículos";
        ActualizarTotales();
    }

    // Clic en −, + o ✕ de una línea
    private void dgvPedido_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;   // clic en el encabezado de la tabla

        LineaPedido linea = (LineaPedido)dgvPedido.Rows[e.RowIndex].Tag!;   // cada fila guarda su línea en Tag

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
    // La lista de clientes muestra el descuento de cada uno: "Estudiante (10 % de descuento)"
    private void cboCliente_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is TipoCliente tipo)
        {
            // Texto corto para que quepa en la lista: "Estudiante (10 % desc.)"
            decimal descuento = Pedido.DescuentoPara(tipo);
            if (descuento > 0)
                e.Value = $"{tipo.ObtenerEtiqueta()} ({descuento.ToString("P0", culturaRD)} desc.)";
            else
                e.Value = $"{tipo.ObtenerEtiqueta()} (sin desc.)";
        }
    }

    // RN1: al cambiar el tipo de cliente cambia el descuento.
    // El carnet del estudiante lo revisa la cajera a la vista; el sistema no lo pide.
    private void cboCliente_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboCliente.SelectedItem == null) return;

        pedido.Cliente = (TipoCliente)cboCliente.SelectedItem;
        ActualizarTotales();
    }

    private void txtRecibido_TextChanged(object? sender, EventArgs e)
    {
        LimpiarMensaje();   // si cambió el monto, el aviso anterior ("no alcanza") ya no aplica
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
        Button boton = (Button)sender!;
        string valor = (string)boton.Tag!;   // cada botón guarda su monto en Tag ("0" es el botón Exacto)

        decimal monto;
        if (valor == "0")
            monto = pedido.Total;
        else
            monto = decimal.Parse(valor, culturaRD);

        txtRecibido.Text = monto.ToString("N2", culturaRD);
    }

    private decimal LeerRecibido()
    {
        // TryParse intenta convertir el texto en número; si no puede (está vacío o mal escrito) devuelve false
        decimal monto;
        if (decimal.TryParse(txtRecibido.Text, NumberStyles.Number, culturaRD, out monto))
            return monto;
        return 0;
    }

    // Subtotal, descuento (RN1), total y devuelta
    private void ActualizarTotales()
    {
        // Los montos van sin "RD$": el título del grupo ya dice "Cobro (RD$)"
        lblSubtotal.Text = pedido.Subtotal.ToString("N2", culturaRD);

        // El tipo de cliente ya se ve en la lista; aquí solo va el porcentaje
        if (pedido.PorcentajeDescuento > 0)
            lblDescuentoT.Text = $"Descuento ({pedido.PorcentajeDescuento.ToString("P0", culturaRD)}):";
        else
            lblDescuentoT.Text = "Descuento:";
        lblDescuento.Text = "- " + pedido.Descuento.ToString("N2", culturaRD);

        lblTotal.Text = pedido.Total.ToString("N2", culturaRD);

        decimal recibido = LeerRecibido();
        decimal devuelta = recibido - pedido.Total;
        if (txtRecibido.Text.Trim().Length == 0 || pedido.EstaVacio)
        {
            lblDevuelta.Text = "0.00";
            lblDevuelta.ForeColor = Tema.Texto;
        }
        else if (devuelta < 0)
        {
            lblDevuelta.Text = "Faltan " + (-devuelta).ToString("N2", culturaRD);   // RN3: no alcanza
            lblDevuelta.ForeColor = Tema.Error;
        }
        else
        {
            lblDevuelta.Text = devuelta.ToString("N2", culturaRD);
            lblDevuelta.ForeColor = Tema.Acento;                                     // el dinero va en verde
        }
    }

    // ---------- Cobrar y cancelar ----------

    private void btnCobrar_Click(object? sender, EventArgs e)
    {
        _ = CobrarAsync();
    }

    // Cobra el pedido: valida, guarda, muestra el ticket y deja la Caja lista para el siguiente
    private async Task CobrarAsync()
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

    // Deja la pantalla lista para el siguiente cliente
    private void EmpezarPedido()
    {
        pedido = new Pedido();
        cboCliente.SelectedItem = TipoCliente.Visitante;
        txtRecibido.Clear();
        LimpiarMensaje();
        MostrarPedido();
    }

    // ---------- Avisos y mensajes ----------

    // TODO: Eventos - Suscriptor 1: muestra en pantalla el aviso que dispara GestorCaja
    private void MostrarAvisoPorciones(object? sender, PorcionesBajasEventArgs e)
    {
        lblAviso.Text = "⚠  " + e.Texto;
        if (e.Agotado)
            lblAviso.ForeColor = Tema.Error;   // agotado: rojo
        else
            lblAviso.ForeColor = Tema.Ambar;   // quedan pocas: ámbar
        pnlAviso.Visible = true;
    }

    private void MostrarMensaje(string mensaje, bool esError)
    {
        lblMensaje.Text = mensaje;
        if (esError)
            lblMensaje.ForeColor = Tema.Error;
        else
            lblMensaje.ForeColor = Tema.Oliva;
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
        pnlRecibido.Invalidate();
    }

    // Subtotal, descuento, total y devuelta se ven como campos hundidos (de solo lectura)
    private void lblValor_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Label etiqueta)
            Tema.DibujarBordeCampo(etiqueta, e.Graphics, false);
    }
}
