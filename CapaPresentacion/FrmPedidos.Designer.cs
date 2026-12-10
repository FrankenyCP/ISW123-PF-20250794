namespace CapaPresentacion
{
    partial class FrmPedidos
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
            pnlArriba = new Panel();
            grpFiltros = new GroupBox();
            lblFechaT = new Label();
            dtpFecha = new DateTimePicker();
            lblEstadoT = new Label();
            cboEstado = new ComboBox();
            lblBuscarT = new Label();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            btnActualizar = new Button();
            grpResumen = new GroupBox();
            lblPedidosT = new Label();
            lblPedidos = new Label();
            lblVendidoT = new Label();
            lblVendido = new Label();
            lblPorEntregarT = new Label();
            lblPorEntregar = new Label();
            lblCanceladosT = new Label();
            lblCancelados = new Label();
            grpLista = new GroupBox();
            dgvPedidos = new DataGridView();
            colNumero = new DataGridViewTextBoxColumn();
            colHora = new DataGridViewTextBoxColumn();
            colCajero = new DataGridViewTextBoxColumn();
            colCliente = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            pnlAcciones = new Panel();
            lblDetalle = new Label();
            btnTicket = new Button();
            btnEntregar = new Button();
            pnlArriba.SuspendLayout();
            grpFiltros.SuspendLayout();
            pnlBuscar.SuspendLayout();
            grpResumen.SuspendLayout();
            grpLista.SuspendLayout();
            pnlAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            SuspendLayout();
            // 
            // pnlArriba
            // 
            pnlArriba.Controls.Add(grpFiltros);
            pnlArriba.Controls.Add(grpResumen);
            pnlArriba.Dock = DockStyle.Top;
            pnlArriba.Location = new Point(12, 10);
            pnlArriba.Name = "pnlArriba";
            pnlArriba.Size = new Size(1116, 142);
            pnlArriba.TabIndex = 0;
            // 
            // grpFiltros
            // 
            grpFiltros.Controls.Add(lblFechaT);
            grpFiltros.Controls.Add(dtpFecha);
            grpFiltros.Controls.Add(lblEstadoT);
            grpFiltros.Controls.Add(cboEstado);
            grpFiltros.Controls.Add(lblBuscarT);
            grpFiltros.Controls.Add(pnlBuscar);
            grpFiltros.Controls.Add(btnActualizar);
            grpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpFiltros.Location = new Point(0, 0);
            grpFiltros.Size = new Size(1116, 64);
            grpFiltros.TabIndex = 0;
            grpFiltros.Font = new Font("Segoe UI Semibold", 9.75F);
            grpFiltros.ForeColor = Color.FromArgb(30, 28, 26);
            grpFiltros.Name = "grpFiltros";
            grpFiltros.TabStop = false;
            grpFiltros.Text = "Filtros";
            // 
            // lblFechaT
            // 
            lblFechaT.Font = new Font("Segoe UI", 9F);
            lblFechaT.ForeColor = Color.FromArgb(30, 28, 26);
            lblFechaT.Location = new Point(12, 26);
            lblFechaT.Name = "lblFechaT";
            lblFechaT.Size = new Size(52, 26);
            lblFechaT.TabIndex = 0;
            lblFechaT.Text = "Fecha:";
            lblFechaT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "dddd d 'de' MMMM yyyy";
            dtpFecha.Font = new Font("Segoe UI", 9F);
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(66, 25);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(250, 27);
            dtpFecha.TabIndex = 0;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // lblEstadoT
            // 
            lblEstadoT.Font = new Font("Segoe UI", 9F);
            lblEstadoT.ForeColor = Color.FromArgb(30, 28, 26);
            lblEstadoT.Location = new Point(334, 26);
            lblEstadoT.Name = "lblEstadoT";
            lblEstadoT.Size = new Size(56, 26);
            lblEstadoT.TabIndex = 0;
            lblEstadoT.Text = "Estado:";
            lblEstadoT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboEstado
            // 
            cboEstado.Cursor = Cursors.Hand;
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Font = new Font("Segoe UI", 9F);
            cboEstado.ForeColor = Color.FromArgb(30, 28, 26);
            cboEstado.FormattingEnabled = true;
            cboEstado.Location = new Point(392, 25);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(170, 28);
            cboEstado.TabIndex = 1;
            cboEstado.SelectedIndexChanged += Filtros_Cambiaron;
            // 
            // lblBuscarT
            // 
            lblBuscarT.Font = new Font("Segoe UI", 9F);
            lblBuscarT.ForeColor = Color.FromArgb(30, 28, 26);
            lblBuscarT.Location = new Point(580, 26);
            lblBuscarT.Name = "lblBuscarT";
            lblBuscarT.Size = new Size(56, 26);
            lblBuscarT.TabIndex = 0;
            lblBuscarT.Text = "Buscar:";
            lblBuscarT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBuscar
            // 
            pnlBuscar.BackColor = Color.White;
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Location = new Point(638, 23);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Padding = new Padding(8, 6, 8, 4);
            pnlBuscar.Size = new Size(280, 32);
            pnlBuscar.TabIndex = 2;
            pnlBuscar.Click += pnlBuscar_Click;
            pnlBuscar.Paint += pnlBuscar_Paint;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.None;
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.Font = new Font("Segoe UI", 9F);
            txtBuscar.ForeColor = Color.FromArgb(30, 28, 26);
            txtBuscar.Location = new Point(8, 6);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "N.º de pedido o cajero";
            txtBuscar.Size = new Size(264, 20);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += Filtros_Cambiaron;
            txtBuscar.Enter += txtBuscar_FocoCambio;
            txtBuscar.Leave += txtBuscar_FocoCambio;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(230, 226, 218);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnActualizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F);
            btnActualizar.ForeColor = Color.FromArgb(30, 28, 26);
            btnActualizar.Location = new Point(932, 23);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(120, 32);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // grpResumen
            // 
            grpResumen.Controls.Add(lblPedidosT);
            grpResumen.Controls.Add(lblPedidos);
            grpResumen.Controls.Add(lblVendidoT);
            grpResumen.Controls.Add(lblVendido);
            grpResumen.Controls.Add(lblPorEntregarT);
            grpResumen.Controls.Add(lblPorEntregar);
            grpResumen.Controls.Add(lblCanceladosT);
            grpResumen.Controls.Add(lblCancelados);
            grpResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpResumen.Location = new Point(0, 72);
            grpResumen.Size = new Size(1116, 64);
            grpResumen.TabIndex = 1;
            grpResumen.Font = new Font("Segoe UI Semibold", 9.75F);
            grpResumen.ForeColor = Color.FromArgb(30, 28, 26);
            grpResumen.Name = "grpResumen";
            grpResumen.TabStop = false;
            grpResumen.Text = "Resumen del día";
            // 
            // lblPedidosT
            // 
            lblPedidosT.Font = new Font("Segoe UI", 9F);
            lblPedidosT.ForeColor = Color.FromArgb(30, 28, 26);
            lblPedidosT.Location = new Point(12, 27);
            lblPedidosT.Name = "lblPedidosT";
            lblPedidosT.Size = new Size(64, 26);
            lblPedidosT.TabIndex = 0;
            lblPedidosT.Text = "Pedidos:";
            lblPedidosT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPedidos
            // 
            lblPedidos.BackColor = Color.White;
            lblPedidos.Padding = new Padding(0, 0, 6, 0);
            lblPedidos.Paint += lblValor_Paint;
            lblPedidos.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblPedidos.ForeColor = Color.FromArgb(30, 28, 26);
            lblPedidos.Location = new Point(78, 24);
            lblPedidos.Name = "lblPedidos";
            lblPedidos.Size = new Size(70, 30);
            lblPedidos.TabIndex = 0;
            lblPedidos.Text = "0";
            lblPedidos.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVendidoT
            // 
            lblVendidoT.Font = new Font("Segoe UI", 9F);
            lblVendidoT.ForeColor = Color.FromArgb(30, 28, 26);
            lblVendidoT.Location = new Point(172, 27);
            lblVendidoT.Name = "lblVendidoT";
            lblVendidoT.Size = new Size(104, 26);
            lblVendidoT.TabIndex = 0;
            lblVendidoT.Text = "Vendido (RD$):";
            lblVendidoT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVendido
            // 
            lblVendido.BackColor = Color.White;
            lblVendido.Padding = new Padding(0, 0, 6, 0);
            lblVendido.Paint += lblValor_Paint;
            lblVendido.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblVendido.ForeColor = Color.DarkGreen;
            lblVendido.Location = new Point(278, 24);
            lblVendido.Name = "lblVendido";
            lblVendido.Size = new Size(150, 30);
            lblVendido.TabIndex = 0;
            lblVendido.Text = "0";
            lblVendido.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPorEntregarT
            // 
            lblPorEntregarT.Font = new Font("Segoe UI", 9F);
            lblPorEntregarT.ForeColor = Color.FromArgb(30, 28, 26);
            lblPorEntregarT.Location = new Point(452, 27);
            lblPorEntregarT.Name = "lblPorEntregarT";
            lblPorEntregarT.Size = new Size(96, 26);
            lblPorEntregarT.TabIndex = 0;
            lblPorEntregarT.Text = "Por entregar:";
            lblPorEntregarT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPorEntregar
            // 
            lblPorEntregar.BackColor = Color.White;
            lblPorEntregar.Padding = new Padding(0, 0, 6, 0);
            lblPorEntregar.Paint += lblValor_Paint;
            lblPorEntregar.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblPorEntregar.ForeColor = Color.FromArgb(30, 28, 26);
            lblPorEntregar.Location = new Point(550, 24);
            lblPorEntregar.Name = "lblPorEntregar";
            lblPorEntregar.Size = new Size(60, 30);
            lblPorEntregar.TabIndex = 0;
            lblPorEntregar.Text = "0";
            lblPorEntregar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCanceladosT
            // 
            lblCanceladosT.Font = new Font("Segoe UI", 9F);
            lblCanceladosT.ForeColor = Color.FromArgb(30, 28, 26);
            lblCanceladosT.Location = new Point(634, 27);
            lblCanceladosT.Name = "lblCanceladosT";
            lblCanceladosT.Size = new Size(88, 26);
            lblCanceladosT.TabIndex = 0;
            lblCanceladosT.Text = "Cancelados:";
            lblCanceladosT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCancelados
            // 
            lblCancelados.BackColor = Color.White;
            lblCancelados.Padding = new Padding(0, 0, 6, 0);
            lblCancelados.Paint += lblValor_Paint;
            lblCancelados.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblCancelados.ForeColor = Color.FromArgb(30, 28, 26);
            lblCancelados.Location = new Point(724, 24);
            lblCancelados.Name = "lblCancelados";
            lblCancelados.Size = new Size(60, 30);
            lblCancelados.TabIndex = 0;
            lblCancelados.Text = "0";
            lblCancelados.TextAlign = ContentAlignment.MiddleRight;
            // 
            // grpLista
            // 
            grpLista.Controls.Add(dgvPedidos);
            grpLista.Dock = DockStyle.Fill;
            grpLista.Location = new Point(12, 152);
            grpLista.Padding = new Padding(8, 6, 8, 8);
            grpLista.Size = new Size(1116, 542);
            grpLista.TabIndex = 1;
            grpLista.Font = new Font("Segoe UI Semibold", 9.75F);
            grpLista.ForeColor = Color.FromArgb(30, 28, 26);
            grpLista.Name = "grpLista";
            grpLista.TabStop = false;
            grpLista.Text = "Pedidos";
            // 
            // dgvPedidos
            // 
            dgvPedidos.AllowUserToAddRows = false;
            dgvPedidos.AllowUserToDeleteRows = false;
            dgvPedidos.AllowUserToResizeRows = false;
            dgvPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedidos.BackgroundColor = Color.White;
            dgvPedidos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvPedidos.Columns.AddRange(new DataGridViewColumn[] { colNumero, colHora, colCajero, colCliente, colEstado, colTotal });
            dgvPedidos.Dock = DockStyle.Fill;
            dgvPedidos.Font = new Font("Segoe UI", 9F);
            dgvPedidos.Location = new Point(8, 28);
            dgvPedidos.MultiSelect = false;
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.ReadOnly = true;
            dgvPedidos.RowHeadersVisible = false;
            dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidos.Size = new Size(1100, 506);
            dgvPedidos.TabIndex = 0;
            dgvPedidos.CellDoubleClick += dgvPedidos_CellDoubleClick;
            dgvPedidos.SelectionChanged += dgvPedidos_SelectionChanged;
            // 
            // colNumero
            // 
            colNumero.FillWeight = 10F;
            colNumero.HeaderText = "N.º";
            colNumero.Name = "colNumero";
            colNumero.ReadOnly = true;
            colNumero.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colHora
            // 
            colHora.FillWeight = 12F;
            colHora.HeaderText = "Hora";
            colHora.Name = "colHora";
            colHora.ReadOnly = true;
            colHora.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colCajero
            // 
            colCajero.FillWeight = 22F;
            colCajero.HeaderText = "Cajero";
            colCajero.Name = "colCajero";
            colCajero.ReadOnly = true;
            colCajero.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colCliente
            // 
            colCliente.FillWeight = 24F;
            colCliente.HeaderText = "Cliente";
            colCliente.Name = "colCliente";
            colCliente.ReadOnly = true;
            colCliente.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEstado
            // 
            colEstado.FillWeight = 14F;
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            colEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTotal
            // 
            colTotal.FillWeight = 16F;
            colTotal.HeaderText = "Total (RD$)";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlAcciones
            // 
            pnlAcciones.Controls.Add(lblDetalle);
            pnlAcciones.Controls.Add(btnTicket);
            pnlAcciones.Controls.Add(btnEntregar);
            pnlAcciones.Dock = DockStyle.Bottom;
            pnlAcciones.Location = new Point(12, 694);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Size = new Size(1116, 56);
            pnlAcciones.TabIndex = 2;
            // 
            // lblDetalle
            // 
            lblDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDetalle.Font = new Font("Segoe UI", 9F);
            lblDetalle.ForeColor = Color.FromArgb(120, 114, 106);
            lblDetalle.Location = new Point(0, 10);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(730, 40);
            lblDetalle.TabIndex = 0;
            lblDetalle.Text = "Seleccione un pedido. Doble clic para ver su ticket.";
            lblDetalle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTicket
            // 
            btnTicket.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTicket.BackColor = Color.FromArgb(230, 226, 218);
            btnTicket.Cursor = Cursors.Hand;
            btnTicket.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnTicket.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnTicket.FlatStyle = FlatStyle.Flat;
            btnTicket.Font = new Font("Segoe UI", 9.5F);
            btnTicket.ForeColor = Color.FromArgb(30, 28, 26);
            btnTicket.Location = new Point(746, 10);
            btnTicket.Name = "btnTicket";
            btnTicket.Size = new Size(160, 40);
            btnTicket.TabIndex = 1;
            btnTicket.Text = "Ver ticket";
            btnTicket.UseVisualStyleBackColor = false;
            btnTicket.Click += btnTicket_Click;
            // 
            // btnEntregar
            // 
            btnEntregar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEntregar.BackColor = Color.DarkGreen;
            btnEntregar.Cursor = Cursors.Hand;
            btnEntregar.FlatAppearance.BorderSize = 0;
            btnEntregar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnEntregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnEntregar.FlatStyle = FlatStyle.Flat;
            btnEntregar.Font = new Font("Segoe UI Semibold", 10F);
            btnEntregar.ForeColor = Color.White;
            btnEntregar.Location = new Point(916, 10);
            btnEntregar.Name = "btnEntregar";
            btnEntregar.Size = new Size(200, 40);
            btnEntregar.TabIndex = 2;
            btnEntregar.Text = "Marcar entregado";
            btnEntregar.UseVisualStyleBackColor = false;
            btnEntregar.Click += btnEntregar_Click;
            // 
            // FrmPedidos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1140, 760);
            Controls.Add(grpLista);
            Controls.Add(pnlAcciones);
            Controls.Add(pnlArriba);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmPedidos";
            Padding = new Padding(12, 10, 12, 10);
            Text = "Pedidos del día";
            Load += FrmPedidos_Load;
            pnlArriba.ResumeLayout(false);
            grpFiltros.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            grpResumen.ResumeLayout(false);
            grpLista.ResumeLayout(false);
            pnlAcciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlArriba;
        private GroupBox grpFiltros;
        private Label lblFechaT;
        private DateTimePicker dtpFecha;
        private Label lblEstadoT;
        private ComboBox cboEstado;
        private Label lblBuscarT;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private Button btnActualizar;
        private GroupBox grpResumen;
        private Label lblPedidosT;
        private Label lblPedidos;
        private Label lblVendidoT;
        private Label lblVendido;
        private Label lblPorEntregarT;
        private Label lblPorEntregar;
        private Label lblCanceladosT;
        private Label lblCancelados;
        private GroupBox grpLista;
        private DataGridView dgvPedidos;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colHora;
        private DataGridViewTextBoxColumn colCajero;
        private DataGridViewTextBoxColumn colCliente;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridViewTextBoxColumn colTotal;
        private Panel pnlAcciones;
        private Label lblDetalle;
        private Button btnTicket;
        private Button btnEntregar;
    }
}
