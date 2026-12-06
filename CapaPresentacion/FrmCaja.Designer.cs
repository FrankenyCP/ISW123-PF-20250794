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
            grpProductos = new GroupBox();
            flpProductos = new FlowLayoutPanel();
            pnlAviso = new Panel();
            lblAviso = new Label();
            flpCategorias = new FlowLayoutPanel();
            pnlPedido = new Panel();
            grpPedido = new GroupBox();
            dgvPedido = new DataGridView();
            colProducto = new DataGridViewTextBoxColumn();
            colMenos = new DataGridViewLinkColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colMas = new DataGridViewLinkColumn();
            colImporte = new DataGridViewTextBoxColumn();
            colQuitar = new DataGridViewLinkColumn();
            pnlResumen = new Panel();
            grpCliente = new GroupBox();
            lblCliente = new Label();
            cboCliente = new ComboBox();
            grpCobro = new GroupBox();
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
            lblAtajos = new Label();
            pnlVenta.SuspendLayout();
            grpProductos.SuspendLayout();
            pnlAviso.SuspendLayout();
            pnlPedido.SuspendLayout();
            grpPedido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedido).BeginInit();
            pnlResumen.SuspendLayout();
            grpCliente.SuspendLayout();
            grpCobro.SuspendLayout();
            pnlRecibido.SuspendLayout();
            SuspendLayout();
            // 
            // pnlVenta
            // 
            pnlVenta.BackColor = Color.FromArgb(244, 242, 237);
            pnlVenta.Controls.Add(grpProductos);
            pnlVenta.Controls.Add(pnlAviso);
            pnlVenta.Controls.Add(flpCategorias);
            pnlVenta.Dock = DockStyle.Fill;
            pnlVenta.Location = new Point(0, 0);
            pnlVenta.Name = "pnlVenta";
            pnlVenta.Padding = new Padding(12, 10, 6, 10);
            pnlVenta.Size = new Size(700, 760);
            pnlVenta.TabIndex = 0;
            // 
            // grpProductos
            // 
            grpProductos.Controls.Add(flpProductos);
            grpProductos.Dock = DockStyle.Fill;
            grpProductos.Font = new Font("Segoe UI Semibold", 9.75F);
            grpProductos.ForeColor = Color.FromArgb(30, 28, 26);
            grpProductos.Location = new Point(12, 54);
            grpProductos.Name = "grpProductos";
            grpProductos.Padding = new Padding(8, 6, 4, 8);
            grpProductos.Size = new Size(682, 652);
            grpProductos.TabIndex = 1;
            grpProductos.TabStop = false;
            grpProductos.Text = "Productos";
            // 
            // flpProductos
            // 
            flpProductos.AutoScroll = true;
            flpProductos.Dock = DockStyle.Fill;
            flpProductos.Font = new Font("Segoe UI", 9F);
            flpProductos.Location = new Point(8, 28);
            flpProductos.Name = "flpProductos";
            flpProductos.Size = new Size(670, 616);
            flpProductos.TabIndex = 0;
            // 
            // pnlAviso
            // 
            pnlAviso.BackColor = Color.FromArgb(252, 243, 226);
            pnlAviso.Controls.Add(lblAviso);
            pnlAviso.Dock = DockStyle.Bottom;
            pnlAviso.Location = new Point(12, 706);
            pnlAviso.Name = "pnlAviso";
            pnlAviso.Size = new Size(682, 44);
            pnlAviso.TabIndex = 2;
            pnlAviso.Visible = false;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.Font = new Font("Segoe UI Semibold", 9F);
            lblAviso.ForeColor = Color.FromArgb(176, 112, 24);
            lblAviso.Location = new Point(12, 12);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(46, 20);
            lblAviso.TabIndex = 0;
            lblAviso.Text = "Aviso";
            // 
            // flpCategorias
            // 
            flpCategorias.Dock = DockStyle.Top;
            flpCategorias.Location = new Point(12, 10);
            flpCategorias.Name = "flpCategorias";
            flpCategorias.Size = new Size(682, 44);
            flpCategorias.TabIndex = 0;
            flpCategorias.WrapContents = false;
            // 
            // pnlPedido
            // 
            pnlPedido.BackColor = Color.FromArgb(244, 242, 237);
            pnlPedido.Controls.Add(grpPedido);
            pnlPedido.Controls.Add(pnlResumen);
            pnlPedido.Dock = DockStyle.Right;
            pnlPedido.Location = new Point(700, 0);
            pnlPedido.Name = "pnlPedido";
            pnlPedido.Padding = new Padding(6, 10, 12, 10);
            pnlPedido.Size = new Size(440, 760);
            pnlPedido.TabIndex = 1;
            // 
            // grpPedido
            // 
            grpPedido.Controls.Add(dgvPedido);
            grpPedido.Dock = DockStyle.Fill;
            grpPedido.Font = new Font("Segoe UI Semibold", 9.75F);
            grpPedido.ForeColor = Color.FromArgb(30, 28, 26);
            grpPedido.Location = new Point(6, 10);
            grpPedido.Name = "grpPedido";
            grpPedido.Padding = new Padding(8, 6, 8, 8);
            grpPedido.Size = new Size(422, 250);
            grpPedido.TabIndex = 0;
            grpPedido.TabStop = false;
            grpPedido.Text = "Pedido nuevo";
            // 
            // dgvPedido
            // 
            dgvPedido.AllowUserToAddRows = false;
            dgvPedido.AllowUserToDeleteRows = false;
            dgvPedido.AllowUserToResizeRows = false;
            dgvPedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedido.BackgroundColor = Color.White;
            dgvPedido.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvPedido.ColumnHeadersHeight = 29;
            dgvPedido.Columns.AddRange(new DataGridViewColumn[] { colProducto, colMenos, colCantidad, colMas, colImporte, colQuitar });
            dgvPedido.Dock = DockStyle.Fill;
            dgvPedido.Font = new Font("Segoe UI", 9F);
            dgvPedido.Location = new Point(8, 28);
            dgvPedido.MultiSelect = false;
            dgvPedido.Name = "dgvPedido";
            dgvPedido.ReadOnly = true;
            dgvPedido.RowHeadersVisible = false;
            dgvPedido.RowHeadersWidth = 51;
            dgvPedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedido.Size = new Size(406, 214);
            dgvPedido.TabIndex = 0;
            dgvPedido.CellContentClick += dgvPedido_CellContentClick;
            // 
            // colProducto
            // 
            colProducto.FillWeight = 46F;
            colProducto.HeaderText = "Producto";
            colProducto.MinimumWidth = 6;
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
            colMenos.MinimumWidth = 6;
            colMenos.Name = "colMenos";
            colMenos.ReadOnly = true;
            colMenos.Text = "−";
            colMenos.TrackVisitedState = false;
            colMenos.UseColumnTextForLinkValue = true;
            // 
            // colCantidad
            // 
            colCantidad.FillWeight = 9F;
            colCantidad.HeaderText = "Cant";
            colCantidad.MinimumWidth = 6;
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
            colMas.MinimumWidth = 6;
            colMas.Name = "colMas";
            colMas.ReadOnly = true;
            colMas.Text = "+";
            colMas.TrackVisitedState = false;
            colMas.UseColumnTextForLinkValue = true;
            // 
            // colImporte
            // 
            colImporte.FillWeight = 22F;
            colImporte.HeaderText = "Importe";
            colImporte.MinimumWidth = 6;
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
            colQuitar.MinimumWidth = 6;
            colQuitar.Name = "colQuitar";
            colQuitar.ReadOnly = true;
            colQuitar.Text = "✕";
            colQuitar.TrackVisitedState = false;
            colQuitar.UseColumnTextForLinkValue = true;
            // 
            // pnlResumen
            // 
            pnlResumen.Controls.Add(grpCliente);
            pnlResumen.Controls.Add(grpCobro);
            pnlResumen.Controls.Add(btnCancelarPedido);
            pnlResumen.Controls.Add(btnCobrar);
            pnlResumen.Controls.Add(lblAtajos);
            pnlResumen.Dock = DockStyle.Bottom;
            pnlResumen.Location = new Point(6, 260);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(422, 490);
            pnlResumen.TabIndex = 1;
            // 
            // grpCliente
            // 
            grpCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpCliente.Controls.Add(lblCliente);
            grpCliente.Controls.Add(cboCliente);
            grpCliente.Font = new Font("Segoe UI Semibold", 9.75F);
            grpCliente.ForeColor = Color.FromArgb(30, 28, 26);
            grpCliente.Location = new Point(0, 8);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(420, 62);
            grpCliente.TabIndex = 0;
            grpCliente.TabStop = false;
            grpCliente.Text = "Cliente";
            // 
            // lblCliente
            // 
            lblCliente.Font = new Font("Segoe UI", 9F);
            lblCliente.ForeColor = Color.FromArgb(30, 28, 26);
            lblCliente.Location = new Point(12, 24);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(112, 28);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Tipo de cliente:";
            lblCliente.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboCliente
            // 
            cboCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboCliente.Cursor = Cursors.Hand;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Font = new Font("Segoe UI", 9.5F);
            cboCliente.ForeColor = Color.FromArgb(30, 28, 26);
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(128, 24);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(282, 29);
            cboCliente.TabIndex = 0;
            cboCliente.SelectedIndexChanged += cboCliente_SelectedIndexChanged;
            cboCliente.Format += cboCliente_Format;
            // 
            // grpCobro
            // 
            grpCobro.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpCobro.Controls.Add(lblSubtotalT);
            grpCobro.Controls.Add(lblSubtotal);
            grpCobro.Controls.Add(lblDescuentoT);
            grpCobro.Controls.Add(lblDescuento);
            grpCobro.Controls.Add(lblTotalT);
            grpCobro.Controls.Add(lblTotal);
            grpCobro.Controls.Add(lblRecibidoT);
            grpCobro.Controls.Add(pnlRecibido);
            grpCobro.Controls.Add(btnExacto);
            grpCobro.Controls.Add(btn100);
            grpCobro.Controls.Add(btn200);
            grpCobro.Controls.Add(btn500);
            grpCobro.Controls.Add(btn1000);
            grpCobro.Controls.Add(btn2000);
            grpCobro.Controls.Add(lblDevueltaT);
            grpCobro.Controls.Add(lblDevuelta);
            grpCobro.Controls.Add(lblMensaje);
            grpCobro.Font = new Font("Segoe UI Semibold", 9.75F);
            grpCobro.ForeColor = Color.FromArgb(30, 28, 26);
            grpCobro.Location = new Point(0, 78);
            grpCobro.Name = "grpCobro";
            grpCobro.Size = new Size(420, 334);
            grpCobro.TabIndex = 1;
            grpCobro.TabStop = false;
            grpCobro.Text = "Cobro (RD$)";
            // 
            // lblSubtotalT
            // 
            lblSubtotalT.Font = new Font("Segoe UI", 9F);
            lblSubtotalT.ForeColor = Color.FromArgb(30, 28, 26);
            lblSubtotalT.Location = new Point(12, 28);
            lblSubtotalT.Name = "lblSubtotalT";
            lblSubtotalT.Size = new Size(200, 26);
            lblSubtotalT.TabIndex = 0;
            lblSubtotalT.Text = "Subtotal:";
            lblSubtotalT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSubtotal.BackColor = Color.White;
            lblSubtotal.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblSubtotal.ForeColor = Color.FromArgb(30, 28, 26);
            lblSubtotal.Location = new Point(234, 26);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Padding = new Padding(0, 0, 8, 0);
            lblSubtotal.Size = new Size(176, 28);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            lblSubtotal.Paint += lblValor_Paint;
            // 
            // lblDescuentoT
            // 
            lblDescuentoT.Font = new Font("Segoe UI", 9F);
            lblDescuentoT.ForeColor = Color.FromArgb(30, 28, 26);
            lblDescuentoT.Location = new Point(12, 60);
            lblDescuentoT.Name = "lblDescuentoT";
            lblDescuentoT.Size = new Size(216, 26);
            lblDescuentoT.TabIndex = 0;
            lblDescuentoT.Text = "Descuento:";
            lblDescuentoT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescuento
            // 
            lblDescuento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDescuento.BackColor = Color.White;
            lblDescuento.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblDescuento.ForeColor = Color.FromArgb(184, 58, 58);
            lblDescuento.Location = new Point(234, 58);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Padding = new Padding(0, 0, 8, 0);
            lblDescuento.Size = new Size(176, 28);
            lblDescuento.TabIndex = 0;
            lblDescuento.Text = "- 0.00";
            lblDescuento.TextAlign = ContentAlignment.MiddleRight;
            lblDescuento.Paint += lblValor_Paint;
            // 
            // lblTotalT
            // 
            lblTotalT.Font = new Font("Segoe UI Semibold", 13F);
            lblTotalT.ForeColor = Color.FromArgb(30, 28, 26);
            lblTotalT.Location = new Point(12, 98);
            lblTotalT.Name = "lblTotalT";
            lblTotalT.Size = new Size(120, 32);
            lblTotalT.TabIndex = 0;
            lblTotalT.Text = "TOTAL:";
            lblTotalT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotal.BackColor = Color.White;
            lblTotal.Font = new Font("Consolas", 17F, FontStyle.Bold);
            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.Location = new Point(194, 92);
            lblTotal.Name = "lblTotal";
            lblTotal.Padding = new Padding(0, 0, 8, 0);
            lblTotal.Size = new Size(216, 42);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            lblTotal.Paint += lblValor_Paint;
            // 
            // lblRecibidoT
            // 
            lblRecibidoT.Font = new Font("Segoe UI", 9F);
            lblRecibidoT.ForeColor = Color.FromArgb(30, 28, 26);
            lblRecibidoT.Location = new Point(12, 146);
            lblRecibidoT.Name = "lblRecibidoT";
            lblRecibidoT.Size = new Size(200, 28);
            lblRecibidoT.TabIndex = 0;
            lblRecibidoT.Text = "Recibido:";
            lblRecibidoT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlRecibido
            // 
            pnlRecibido.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlRecibido.BackColor = Color.White;
            pnlRecibido.Controls.Add(txtRecibido);
            pnlRecibido.Location = new Point(234, 142);
            pnlRecibido.Name = "pnlRecibido";
            pnlRecibido.Padding = new Padding(8, 6, 8, 4);
            pnlRecibido.Size = new Size(176, 34);
            pnlRecibido.TabIndex = 0;
            pnlRecibido.Click += pnlCampo_Click;
            pnlRecibido.Paint += pnlCampo_Paint;
            // 
            // txtRecibido
            // 
            txtRecibido.BackColor = Color.White;
            txtRecibido.BorderStyle = BorderStyle.None;
            txtRecibido.Dock = DockStyle.Fill;
            txtRecibido.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            txtRecibido.ForeColor = Color.FromArgb(30, 28, 26);
            txtRecibido.Location = new Point(8, 6);
            txtRecibido.MaxLength = 12;
            txtRecibido.Name = "txtRecibido";
            txtRecibido.PlaceholderText = "0.00";
            txtRecibido.Size = new Size(160, 21);
            txtRecibido.TabIndex = 0;
            txtRecibido.TextAlign = HorizontalAlignment.Right;
            txtRecibido.TextChanged += txtRecibido_TextChanged;
            txtRecibido.Enter += txtCampo_FocoCambio;
            txtRecibido.KeyPress += txtRecibido_KeyPress;
            txtRecibido.Leave += txtCampo_FocoCambio;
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
            btnExacto.Location = new Point(12, 186);
            btnExacto.Name = "btnExacto";
            btnExacto.Size = new Size(128, 30);
            btnExacto.TabIndex = 1;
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
            btn100.Location = new Point(146, 186);
            btn100.Name = "btn100";
            btn100.Size = new Size(128, 30);
            btn100.TabIndex = 2;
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
            btn200.Location = new Point(280, 186);
            btn200.Name = "btn200";
            btn200.Size = new Size(128, 30);
            btn200.TabIndex = 3;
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
            btn500.Location = new Point(12, 220);
            btn500.Name = "btn500";
            btn500.Size = new Size(128, 30);
            btn500.TabIndex = 4;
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
            btn1000.Location = new Point(146, 220);
            btn1000.Name = "btn1000";
            btn1000.Size = new Size(128, 30);
            btn1000.TabIndex = 5;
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
            btn2000.Location = new Point(280, 220);
            btn2000.Name = "btn2000";
            btn2000.Size = new Size(128, 30);
            btn2000.TabIndex = 6;
            btn2000.Tag = "2000";
            btn2000.Text = "2,000";
            btn2000.UseVisualStyleBackColor = false;
            btn2000.Click += btnRapido_Click;
            // 
            // lblDevueltaT
            // 
            lblDevueltaT.Font = new Font("Segoe UI Semibold", 10F);
            lblDevueltaT.ForeColor = Color.FromArgb(30, 28, 26);
            lblDevueltaT.Location = new Point(12, 262);
            lblDevueltaT.Name = "lblDevueltaT";
            lblDevueltaT.Size = new Size(170, 30);
            lblDevueltaT.TabIndex = 0;
            lblDevueltaT.Text = "Devuelta:";
            lblDevueltaT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDevuelta
            // 
            lblDevuelta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDevuelta.BackColor = Color.White;
            lblDevuelta.Font = new Font("Consolas", 12F, FontStyle.Bold);
            lblDevuelta.ForeColor = Color.FromArgb(30, 28, 26);
            lblDevuelta.Location = new Point(194, 258);
            lblDevuelta.Name = "lblDevuelta";
            lblDevuelta.Padding = new Padding(0, 0, 8, 0);
            lblDevuelta.Size = new Size(216, 36);
            lblDevuelta.TabIndex = 0;
            lblDevuelta.Text = "0.00";
            lblDevuelta.TextAlign = ContentAlignment.MiddleRight;
            lblDevuelta.Paint += lblValor_Paint;
            // 
            // lblMensaje
            // 
            lblMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMensaje.Font = new Font("Segoe UI", 8.5F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(12, 296);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(398, 32);
            lblMensaje.TabIndex = 0;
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
            btnCancelarPedido.Location = new Point(0, 420);
            btnCancelarPedido.Name = "btnCancelarPedido";
            btnCancelarPedido.Size = new Size(160, 44);
            btnCancelarPedido.TabIndex = 3;
            btnCancelarPedido.Text = "Cancelar pedido";
            btnCancelarPedido.UseVisualStyleBackColor = false;
            btnCancelarPedido.Click += btnCancelarPedido_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCobrar.BackColor = Color.DarkGreen;
            btnCobrar.Cursor = Cursors.Hand;
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnCobrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Segoe UI Semibold", 11F);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Location = new Point(168, 420);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(252, 44);
            btnCobrar.TabIndex = 2;
            btnCobrar.Text = "COBRAR  (F5)";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // lblAtajos
            // 
            lblAtajos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAtajos.Font = new Font("Segoe UI", 8.25F);
            lblAtajos.ForeColor = Color.FromArgb(120, 114, 106);
            lblAtajos.Location = new Point(0, 466);
            lblAtajos.Name = "lblAtajos";
            lblAtajos.Size = new Size(420, 22);
            lblAtajos.TabIndex = 0;
            lblAtajos.Text = "F2 pedido nuevo  ·  F5 cobrar";
            lblAtajos.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FrmCaja
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1140, 760);
            Controls.Add(pnlVenta);
            Controls.Add(pnlPedido);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmCaja";
            Text = "Caja";
            Load += FrmCaja_Load;
            pnlVenta.ResumeLayout(false);
            grpProductos.ResumeLayout(false);
            pnlAviso.ResumeLayout(false);
            pnlAviso.PerformLayout();
            pnlPedido.ResumeLayout(false);
            grpPedido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPedido).EndInit();
            pnlResumen.ResumeLayout(false);
            grpCliente.ResumeLayout(false);
            grpCobro.ResumeLayout(false);
            pnlRecibido.ResumeLayout(false);
            pnlRecibido.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlVenta;
        private GroupBox grpProductos;
        private FlowLayoutPanel flpProductos;
        private Panel pnlAviso;
        private Label lblAviso;
        private FlowLayoutPanel flpCategorias;
        private Panel pnlPedido;
        private GroupBox grpPedido;
        private DataGridView dgvPedido;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewLinkColumn colMenos;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewLinkColumn colMas;
        private DataGridViewTextBoxColumn colImporte;
        private DataGridViewLinkColumn colQuitar;
        private Panel pnlResumen;
        private GroupBox grpCliente;
        private Label lblCliente;
        private ComboBox cboCliente;
        private GroupBox grpCobro;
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
        private Label lblAtajos;
    }
}
