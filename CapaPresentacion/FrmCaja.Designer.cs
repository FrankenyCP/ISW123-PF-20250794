namespace CapaPresentacion
{
    partial class FrmCaja
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlVenta = new Panel();
            flpProductos = new FlowLayoutPanel();
            pnlAviso = new Panel();
            lblAviso = new Label();
            flpCategorias = new FlowLayoutPanel();
            pnlPedido = new Panel();
            dgvPedido = new DataGridView();
            colProducto = new DataGridViewTextBoxColumn();
            colMenos = new DataGridViewLinkColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colMas = new DataGridViewLinkColumn();
            colImporte = new DataGridViewTextBoxColumn();
            colQuitar = new DataGridViewLinkColumn();
            pnlCobro = new Panel();
            lblCliente = new Label();
            cboCliente = new ComboBox();
            lblCarnet = new Label();
            pnlCarnet = new Panel();
            txtCarnet = new TextBox();
            lblSubtotalT = new Label();
            lblSubtotal = new Label();
            lblDescuentoT = new Label();
            lblDescuento = new Label();
            lblTotalT = new Label();
            lblTotal = new Label();
            lblRecibidoT = new Label();
            pnlRecibido = new Panel();
            txtRecibido = new TextBox();
            btnExacto = new Button();
            btn100 = new Button();
            btn200 = new Button();
            btn500 = new Button();
            btn1000 = new Button();
            btn2000 = new Button();
            lblDevueltaT = new Label();
            lblDevuelta = new Label();
            lblMensaje = new Label();
            btnCancelarPedido = new Button();
            btnCobrar = new Button();
            pnlPedidoTitulo = new Panel();
            lblAtajos = new Label();
            lblPedidoTitulo = new Label();
            pnlVenta.SuspendLayout();
            pnlAviso.SuspendLayout();
            pnlPedido.SuspendLayout();
            pnlCobro.SuspendLayout();
            pnlCarnet.SuspendLayout();
            pnlRecibido.SuspendLayout();
            pnlPedidoTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedido).BeginInit();
            SuspendLayout();
            // 
            // pnlVenta
            // 
            pnlVenta.BackColor = Color.FromArgb(244, 242, 237);
            pnlVenta.Controls.Add(flpProductos);
            pnlVenta.Controls.Add(pnlAviso);
            pnlVenta.Controls.Add(flpCategorias);
            pnlVenta.Dock = DockStyle.Fill;
            pnlVenta.Location = new Point(0, 0);
            pnlVenta.Name = "pnlVenta";
            pnlVenta.Size = new Size(720, 760);
            pnlVenta.TabIndex = 0;
            // 
            // flpCategorias
            // 
            flpCategorias.Dock = DockStyle.Top;
            flpCategorias.Location = new Point(0, 0);
            flpCategorias.Name = "flpCategorias";
            flpCategorias.Padding = new Padding(20, 14, 20, 0);
            flpCategorias.Size = new Size(720, 64);
            flpCategorias.TabIndex = 0;
            flpCategorias.WrapContents = false;
            // 
            // flpProductos
            // 
            flpProductos.AutoScroll = true;
            flpProductos.Dock = DockStyle.Fill;
            flpProductos.Location = new Point(0, 64);
            flpProductos.Name = "flpProductos";
            flpProductos.Padding = new Padding(20, 6, 8, 20);
            flpProductos.Size = new Size(720, 652);
            flpProductos.TabIndex = 1;
            // 
            // pnlAviso
            // 
            pnlAviso.BackColor = Color.FromArgb(252, 243, 226);
            pnlAviso.Controls.Add(lblAviso);
            pnlAviso.Dock = DockStyle.Bottom;
            pnlAviso.Location = new Point(0, 716);
            pnlAviso.Name = "pnlAviso";
            pnlAviso.Size = new Size(720, 44);
            pnlAviso.TabIndex = 2;
            pnlAviso.Visible = false;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.Font = new Font("Segoe UI Semibold", 9.5F);
            lblAviso.ForeColor = Color.FromArgb(176, 112, 24);
            lblAviso.Location = new Point(20, 12);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(60, 21);
            lblAviso.TabIndex = 0;
            lblAviso.Text = "Aviso";
            // 
            // pnlPedido
            // 
            pnlPedido.BackColor = Color.White;
            pnlPedido.Controls.Add(dgvPedido);
            pnlPedido.Controls.Add(pnlCobro);
            pnlPedido.Controls.Add(pnlPedidoTitulo);
            pnlPedido.Dock = DockStyle.Right;
            pnlPedido.Location = new Point(720, 0);
            pnlPedido.Name = "pnlPedido";
            pnlPedido.Padding = new Padding(20, 8, 20, 14);
            pnlPedido.Size = new Size(420, 760);
            pnlPedido.TabIndex = 1;
            pnlPedido.Paint += pnlPedido_Paint;
            // 
            // pnlPedidoTitulo
            // 
            pnlPedidoTitulo.Controls.Add(lblAtajos);
            pnlPedidoTitulo.Controls.Add(lblPedidoTitulo);
            pnlPedidoTitulo.Dock = DockStyle.Top;
            pnlPedidoTitulo.Location = new Point(20, 8);
            pnlPedidoTitulo.Name = "pnlPedidoTitulo";
            pnlPedidoTitulo.Size = new Size(380, 52);
            pnlPedidoTitulo.TabIndex = 0;
            // 
            // lblPedidoTitulo
            // 
            lblPedidoTitulo.AutoSize = true;
            lblPedidoTitulo.Font = new Font("Segoe UI Semibold", 13F);
            lblPedidoTitulo.ForeColor = Color.FromArgb(30, 28, 26);
            lblPedidoTitulo.Location = new Point(0, 10);
            lblPedidoTitulo.Name = "lblPedidoTitulo";
            lblPedidoTitulo.Size = new Size(140, 30);
            lblPedidoTitulo.TabIndex = 0;
            lblPedidoTitulo.Text = "Pedido nuevo";
            // 
            // lblAtajos
            // 
            lblAtajos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAtajos.Font = new Font("Segoe UI", 8.5F);
            lblAtajos.ForeColor = Color.FromArgb(120, 114, 106);
            lblAtajos.Location = new Point(200, 16);
            lblAtajos.Name = "lblAtajos";
            lblAtajos.Size = new Size(180, 20);
            lblAtajos.TabIndex = 1;
            lblAtajos.Text = "F2 nuevo  ·  F5 cobrar";
            lblAtajos.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvPedido
            // 
            dgvPedido.AllowUserToAddRows = false;
            dgvPedido.AllowUserToDeleteRows = false;
            dgvPedido.AllowUserToResizeRows = false;
            dgvPedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedido.BackgroundColor = Color.White;
            dgvPedido.BorderStyle = BorderStyle.None;
            dgvPedido.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPedido.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPedido.Columns.AddRange(new DataGridViewColumn[] { colProducto, colMenos, colCantidad, colMas, colImporte, colQuitar });
            dgvPedido.Dock = DockStyle.Fill;
            dgvPedido.Location = new Point(20, 60);
            dgvPedido.MultiSelect = false;
            dgvPedido.Name = "dgvPedido";
            dgvPedido.ReadOnly = true;
            dgvPedido.RowHeadersVisible = false;
            dgvPedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedido.Size = new Size(380, 246);
            dgvPedido.TabIndex = 1;
            dgvPedido.CellContentClick += dgvPedido_CellContentClick;
            // 
            // colProducto
            // 
            colProducto.FillWeight = 46F;
            colProducto.HeaderText = "Producto";
            colProducto.Name = "colProducto";
            colProducto.ReadOnly = true;
            colProducto.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMenos
            // 
            colMenos.ActiveLinkColor = Color.DarkGreen;
            colMenos.FillWeight = 7F;
            colMenos.HeaderText = "";
            colMenos.LinkBehavior = LinkBehavior.NeverUnderline;
            colMenos.LinkColor = Color.DarkGreen;
            colMenos.Name = "colMenos";
            colMenos.ReadOnly = true;
            colMenos.SortMode = DataGridViewColumnSortMode.NotSortable;
            colMenos.Text = "−";
            colMenos.TrackVisitedState = false;
            colMenos.UseColumnTextForLinkValue = true;
            // 
            // colCantidad
            // 
            colCantidad.FillWeight = 9F;
            colCantidad.HeaderText = "Cant";
            colCantidad.Name = "colCantidad";
            colCantidad.ReadOnly = true;
            colCantidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMas
            // 
            colMas.ActiveLinkColor = Color.DarkGreen;
            colMas.FillWeight = 7F;
            colMas.HeaderText = "";
            colMas.LinkBehavior = LinkBehavior.NeverUnderline;
            colMas.LinkColor = Color.DarkGreen;
            colMas.Name = "colMas";
            colMas.ReadOnly = true;
            colMas.SortMode = DataGridViewColumnSortMode.NotSortable;
            colMas.Text = "+";
            colMas.TrackVisitedState = false;
            colMas.UseColumnTextForLinkValue = true;
            // 
            // colImporte
            // 
            colImporte.FillWeight = 22F;
            colImporte.HeaderText = "Importe";
            colImporte.Name = "colImporte";
            colImporte.ReadOnly = true;
            colImporte.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colQuitar
            // 
            colQuitar.ActiveLinkColor = Color.DarkGreen;
            colQuitar.FillWeight = 7F;
            colQuitar.HeaderText = "";
            colQuitar.LinkBehavior = LinkBehavior.NeverUnderline;
            colQuitar.LinkColor = Color.FromArgb(184, 58, 58);
            colQuitar.Name = "colQuitar";
            colQuitar.ReadOnly = true;
            colQuitar.SortMode = DataGridViewColumnSortMode.NotSortable;
            colQuitar.Text = "✕";
            colQuitar.TrackVisitedState = false;
            colQuitar.UseColumnTextForLinkValue = true;
            // 
            // pnlCobro
            // 
            pnlCobro.Controls.Add(btnCobrar);
            pnlCobro.Controls.Add(btnCancelarPedido);
            pnlCobro.Controls.Add(lblMensaje);
            pnlCobro.Controls.Add(lblDevuelta);
            pnlCobro.Controls.Add(lblDevueltaT);
            pnlCobro.Controls.Add(btn2000);
            pnlCobro.Controls.Add(btn1000);
            pnlCobro.Controls.Add(btn500);
            pnlCobro.Controls.Add(btn200);
            pnlCobro.Controls.Add(btn100);
            pnlCobro.Controls.Add(btnExacto);
            pnlCobro.Controls.Add(pnlRecibido);
            pnlCobro.Controls.Add(lblRecibidoT);
            pnlCobro.Controls.Add(lblTotal);
            pnlCobro.Controls.Add(lblTotalT);
            pnlCobro.Controls.Add(lblDescuento);
            pnlCobro.Controls.Add(lblDescuentoT);
            pnlCobro.Controls.Add(lblSubtotal);
            pnlCobro.Controls.Add(lblSubtotalT);
            pnlCobro.Controls.Add(pnlCarnet);
            pnlCobro.Controls.Add(lblCarnet);
            pnlCobro.Controls.Add(cboCliente);
            pnlCobro.Controls.Add(lblCliente);
            pnlCobro.Dock = DockStyle.Bottom;
            pnlCobro.Location = new Point(20, 306);
            pnlCobro.Name = "pnlCobro";
            pnlCobro.Size = new Size(380, 440);
            pnlCobro.TabIndex = 2;
            pnlCobro.Paint += pnlCobro_Paint;
            // 
            // lblCliente
            // 
            lblCliente.Font = new Font("Segoe UI Semibold", 9F);
            lblCliente.ForeColor = Color.FromArgb(30, 28, 26);
            lblCliente.Location = new Point(0, 12);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(84, 26);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente";
            lblCliente.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboCliente
            // 
            cboCliente.Cursor = Cursors.Hand;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.FlatStyle = FlatStyle.Flat;
            cboCliente.Font = new Font("Segoe UI", 9.5F);
            cboCliente.ForeColor = Color.FromArgb(30, 28, 26);
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(90, 10);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(290, 29);
            cboCliente.TabIndex = 0;
            cboCliente.Format += cboCliente_Format;
            cboCliente.SelectedIndexChanged += cboCliente_SelectedIndexChanged;
            // 
            // lblCarnet
            // 
            lblCarnet.Font = new Font("Segoe UI Semibold", 9F);
            lblCarnet.ForeColor = Color.FromArgb(30, 28, 26);
            lblCarnet.Location = new Point(0, 56);
            lblCarnet.Name = "lblCarnet";
            lblCarnet.Size = new Size(84, 26);
            lblCarnet.TabIndex = 0;
            lblCarnet.Text = "Carnet";
            lblCarnet.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCarnet
            // 
            pnlCarnet.BackColor = Color.White;
            pnlCarnet.Controls.Add(txtCarnet);
            pnlCarnet.Location = new Point(90, 50);
            pnlCarnet.Name = "pnlCarnet";
            pnlCarnet.Padding = new Padding(9, 8, 9, 8);
            pnlCarnet.Size = new Size(290, 40);
            pnlCarnet.TabIndex = 1;
            pnlCarnet.Click += pnlCampo_Click;
            pnlCarnet.Paint += pnlCampo_Paint;
            // 
            // txtCarnet
            // 
            txtCarnet.BackColor = Color.White;
            txtCarnet.BorderStyle = BorderStyle.None;
            txtCarnet.Dock = DockStyle.Fill;
            txtCarnet.Font = new Font("Segoe UI", 9.5F);
            txtCarnet.ForeColor = Color.FromArgb(30, 28, 26);
            txtCarnet.Location = new Point(9, 8);
            txtCarnet.MaxLength = 20;
            txtCarnet.Name = "txtCarnet";
            txtCarnet.PlaceholderText = "Matrícula del estudiante";
            txtCarnet.Size = new Size(272, 22);
            txtCarnet.TabIndex = 0;
            txtCarnet.TextChanged += txtCarnet_TextChanged;
            txtCarnet.Enter += txtCampo_FocoCambio;
            txtCarnet.Leave += txtCampo_FocoCambio;
            // 
            // lblSubtotalT
            // 
            lblSubtotalT.Font = new Font("Segoe UI", 9.5F);
            lblSubtotalT.ForeColor = Color.FromArgb(30, 28, 26);
            lblSubtotalT.Location = new Point(0, 100);
            lblSubtotalT.Name = "lblSubtotalT";
            lblSubtotalT.Size = new Size(180, 24);
            lblSubtotalT.TabIndex = 0;
            lblSubtotalT.Text = "Subtotal";
            lblSubtotalT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Consolas", 10.5F);
            lblSubtotal.ForeColor = Color.FromArgb(30, 28, 26);
            lblSubtotal.Location = new Point(180, 100);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(200, 24);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "RD$ 0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDescuentoT
            // 
            lblDescuentoT.Font = new Font("Segoe UI", 9.5F);
            lblDescuentoT.ForeColor = Color.FromArgb(30, 28, 26);
            lblDescuentoT.Location = new Point(0, 126);
            lblDescuentoT.Name = "lblDescuentoT";
            lblDescuentoT.Size = new Size(180, 24);
            lblDescuentoT.TabIndex = 0;
            lblDescuentoT.Text = "Descuento";
            lblDescuentoT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescuento
            // 
            lblDescuento.Font = new Font("Consolas", 10.5F);
            lblDescuento.ForeColor = Color.FromArgb(30, 28, 26);
            lblDescuento.Location = new Point(180, 126);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(200, 24);
            lblDescuento.TabIndex = 0;
            lblDescuento.Text = "- RD$ 0.00";
            lblDescuento.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalT
            // 
            lblTotalT.Font = new Font("Segoe UI Semibold", 14F);
            lblTotalT.ForeColor = Color.FromArgb(30, 28, 26);
            lblTotalT.Location = new Point(0, 162);
            lblTotalT.Name = "lblTotalT";
            lblTotalT.Size = new Size(120, 34);
            lblTotalT.TabIndex = 0;
            lblTotalT.Text = "TOTAL";
            lblTotalT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Consolas", 18F, FontStyle.Bold);
            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.Location = new Point(120, 156);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(260, 44);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "RD$ 0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRecibidoT
            // 
            lblRecibidoT.Font = new Font("Segoe UI Semibold", 9F);
            lblRecibidoT.ForeColor = Color.FromArgb(30, 28, 26);
            lblRecibidoT.Location = new Point(0, 214);
            lblRecibidoT.Name = "lblRecibidoT";
            lblRecibidoT.Size = new Size(180, 26);
            lblRecibidoT.TabIndex = 0;
            lblRecibidoT.Text = "Recibido (RD$)";
            lblRecibidoT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlRecibido
            // 
            pnlRecibido.BackColor = Color.White;
            pnlRecibido.Controls.Add(txtRecibido);
            pnlRecibido.Location = new Point(190, 207);
            pnlRecibido.Name = "pnlRecibido";
            pnlRecibido.Padding = new Padding(9, 8, 9, 8);
            pnlRecibido.Size = new Size(190, 40);
            pnlRecibido.TabIndex = 2;
            pnlRecibido.Click += pnlCampo_Click;
            pnlRecibido.Paint += pnlCampo_Paint;
            // 
            // txtRecibido
            // 
            txtRecibido.BackColor = Color.White;
            txtRecibido.BorderStyle = BorderStyle.None;
            txtRecibido.Dock = DockStyle.Fill;
            txtRecibido.Font = new Font("Consolas", 12F);
            txtRecibido.ForeColor = Color.FromArgb(30, 28, 26);
            txtRecibido.Location = new Point(9, 8);
            txtRecibido.MaxLength = 12;
            txtRecibido.Name = "txtRecibido";
            txtRecibido.PlaceholderText = "0.00";
            txtRecibido.Size = new Size(172, 22);
            txtRecibido.TabIndex = 0;
            txtRecibido.TextAlign = HorizontalAlignment.Right;
            txtRecibido.TextChanged += txtRecibido_TextChanged;
            txtRecibido.Enter += txtCampo_FocoCambio;
            txtRecibido.Leave += txtCampo_FocoCambio;
            txtRecibido.KeyPress += txtRecibido_KeyPress;
            // 
            // btnExacto
            // 
            btnExacto.BackColor = Color.FromArgb(230, 226, 218);
            btnExacto.Cursor = Cursors.Hand;
            btnExacto.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnExacto.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnExacto.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnExacto.FlatStyle = FlatStyle.Flat;
            btnExacto.Font = new Font("Segoe UI Semibold", 9F);
            btnExacto.ForeColor = Color.FromArgb(30, 28, 26);
            btnExacto.Location = new Point(0, 256);
            btnExacto.Name = "btnExacto";
            btnExacto.Size = new Size(124, 32);
            btnExacto.TabIndex = 3;
            btnExacto.Tag = "0";
            btnExacto.Text = "Exacto";
            btnExacto.UseVisualStyleBackColor = false;
            btnExacto.Click += btnRapido_Click;
            // 
            // btn100
            // 
            btn100.BackColor = Color.FromArgb(230, 226, 218);
            btn100.Cursor = Cursors.Hand;
            btn100.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btn100.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btn100.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btn100.FlatStyle = FlatStyle.Flat;
            btn100.Font = new Font("Consolas", 10F);
            btn100.ForeColor = Color.FromArgb(30, 28, 26);
            btn100.Location = new Point(128, 256);
            btn100.Name = "btn100";
            btn100.Size = new Size(124, 32);
            btn100.TabIndex = 4;
            btn100.Tag = "100";
            btn100.Text = "100";
            btn100.UseVisualStyleBackColor = false;
            btn100.Click += btnRapido_Click;
            // 
            // btn200
            // 
            btn200.BackColor = Color.FromArgb(230, 226, 218);
            btn200.Cursor = Cursors.Hand;
            btn200.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btn200.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btn200.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btn200.FlatStyle = FlatStyle.Flat;
            btn200.Font = new Font("Consolas", 10F);
            btn200.ForeColor = Color.FromArgb(30, 28, 26);
            btn200.Location = new Point(256, 256);
            btn200.Name = "btn200";
            btn200.Size = new Size(124, 32);
            btn200.TabIndex = 5;
            btn200.Tag = "200";
            btn200.Text = "200";
            btn200.UseVisualStyleBackColor = false;
            btn200.Click += btnRapido_Click;
            // 
            // btn500
            // 
            btn500.BackColor = Color.FromArgb(230, 226, 218);
            btn500.Cursor = Cursors.Hand;
            btn500.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btn500.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btn500.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btn500.FlatStyle = FlatStyle.Flat;
            btn500.Font = new Font("Consolas", 10F);
            btn500.ForeColor = Color.FromArgb(30, 28, 26);
            btn500.Location = new Point(0, 292);
            btn500.Name = "btn500";
            btn500.Size = new Size(124, 32);
            btn500.TabIndex = 6;
            btn500.Tag = "500";
            btn500.Text = "500";
            btn500.UseVisualStyleBackColor = false;
            btn500.Click += btnRapido_Click;
            // 
            // btn1000
            // 
            btn1000.BackColor = Color.FromArgb(230, 226, 218);
            btn1000.Cursor = Cursors.Hand;
            btn1000.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btn1000.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btn1000.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btn1000.FlatStyle = FlatStyle.Flat;
            btn1000.Font = new Font("Consolas", 10F);
            btn1000.ForeColor = Color.FromArgb(30, 28, 26);
            btn1000.Location = new Point(128, 292);
            btn1000.Name = "btn1000";
            btn1000.Size = new Size(124, 32);
            btn1000.TabIndex = 7;
            btn1000.Tag = "1000";
            btn1000.Text = "1,000";
            btn1000.UseVisualStyleBackColor = false;
            btn1000.Click += btnRapido_Click;
            // 
            // btn2000
            // 
            btn2000.BackColor = Color.FromArgb(230, 226, 218);
            btn2000.Cursor = Cursors.Hand;
            btn2000.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btn2000.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btn2000.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btn2000.FlatStyle = FlatStyle.Flat;
            btn2000.Font = new Font("Consolas", 10F);
            btn2000.ForeColor = Color.FromArgb(30, 28, 26);
            btn2000.Location = new Point(256, 292);
            btn2000.Name = "btn2000";
            btn2000.Size = new Size(124, 32);
            btn2000.TabIndex = 8;
            btn2000.Tag = "2000";
            btn2000.Text = "2,000";
            btn2000.UseVisualStyleBackColor = false;
            btn2000.Click += btnRapido_Click;
            // 
            // lblDevueltaT
            // 
            lblDevueltaT.Font = new Font("Segoe UI Semibold", 10F);
            lblDevueltaT.ForeColor = Color.FromArgb(30, 28, 26);
            lblDevueltaT.Location = new Point(0, 334);
            lblDevueltaT.Name = "lblDevueltaT";
            lblDevueltaT.Size = new Size(180, 28);
            lblDevueltaT.TabIndex = 0;
            lblDevueltaT.Text = "Devuelta";
            lblDevueltaT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDevuelta
            // 
            lblDevuelta.Font = new Font("Consolas", 12F, FontStyle.Bold);
            lblDevuelta.ForeColor = Color.FromArgb(30, 28, 26);
            lblDevuelta.Location = new Point(180, 334);
            lblDevuelta.Name = "lblDevuelta";
            lblDevuelta.Size = new Size(200, 28);
            lblDevuelta.TabIndex = 0;
            lblDevuelta.Text = "RD$ 0.00";
            lblDevuelta.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 8.5F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(0, 366);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(380, 22);
            lblMensaje.TabIndex = 0;
            lblMensaje.Text = "";
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCancelarPedido
            // 
            btnCancelarPedido.BackColor = Color.FromArgb(230, 226, 218);
            btnCancelarPedido.Cursor = Cursors.Hand;
            btnCancelarPedido.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnCancelarPedido.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnCancelarPedido.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnCancelarPedido.FlatStyle = FlatStyle.Flat;
            btnCancelarPedido.Font = new Font("Segoe UI", 9.5F);
            btnCancelarPedido.ForeColor = Color.FromArgb(184, 58, 58);
            btnCancelarPedido.Location = new Point(0, 392);
            btnCancelarPedido.Name = "btnCancelarPedido";
            btnCancelarPedido.Size = new Size(150, 46);
            btnCancelarPedido.TabIndex = 10;
            btnCancelarPedido.Text = "Cancelar pedido";
            btnCancelarPedido.UseVisualStyleBackColor = false;
            btnCancelarPedido.Click += btnCancelarPedido_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.DarkGreen;
            btnCobrar.Cursor = Cursors.Hand;
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnCobrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Segoe UI Semibold", 11F);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Location = new Point(160, 392);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(220, 46);
            btnCobrar.TabIndex = 9;
            btnCobrar.Text = "COBRAR  (F5)";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // FrmCaja
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1140, 760);
            Controls.Add(pnlVenta);
            Controls.Add(pnlPedido);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmCaja";
            Text = "Caja";
            Load += FrmCaja_Load;
            pnlVenta.ResumeLayout(false);
            pnlAviso.ResumeLayout(false);
            pnlAviso.PerformLayout();
            pnlPedido.ResumeLayout(false);
            pnlCobro.ResumeLayout(false);
            pnlCarnet.ResumeLayout(false);
            pnlCarnet.PerformLayout();
            pnlRecibido.ResumeLayout(false);
            pnlRecibido.PerformLayout();
            pnlPedidoTitulo.ResumeLayout(false);
            pnlPedidoTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedido).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlVenta;
        private FlowLayoutPanel flpProductos;
        private Panel pnlAviso;
        private Label lblAviso;
        private FlowLayoutPanel flpCategorias;
        private Panel pnlPedido;
        private DataGridView dgvPedido;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewLinkColumn colMenos;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewLinkColumn colMas;
        private DataGridViewTextBoxColumn colImporte;
        private DataGridViewLinkColumn colQuitar;
        private Panel pnlCobro;
        private Label lblCliente;
        private ComboBox cboCliente;
        private Label lblCarnet;
        private Panel pnlCarnet;
        private TextBox txtCarnet;
        private Label lblSubtotalT;
        private Label lblSubtotal;
        private Label lblDescuentoT;
        private Label lblDescuento;
        private Label lblTotalT;
        private Label lblTotal;
        private Label lblRecibidoT;
        private Panel pnlRecibido;
        private TextBox txtRecibido;
        private Button btnExacto;
        private Button btn100;
        private Button btn200;
        private Button btn500;
        private Button btn1000;
        private Button btn2000;
        private Label lblDevueltaT;
        private Label lblDevuelta;
        private Label lblMensaje;
        private Button btnCancelarPedido;
        private Button btnCobrar;
        private Panel pnlPedidoTitulo;
        private Label lblAtajos;
        private Label lblPedidoTitulo;
    }
}
