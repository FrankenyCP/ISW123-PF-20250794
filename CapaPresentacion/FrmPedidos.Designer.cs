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
            pnlLista = new Panel();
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
            pnlResumen = new Panel();
            lblResumen = new Label();
            pnlFiltros = new Panel();
            dtpFecha = new DateTimePicker();
            cboEstado = new ComboBox();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            btnActualizar = new Button();
            pnlLista.SuspendLayout();
            pnlAcciones.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlFiltros.SuspendLayout();
            pnlBuscar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            SuspendLayout();
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(btnActualizar);
            pnlFiltros.Controls.Add(pnlBuscar);
            pnlFiltros.Controls.Add(cboEstado);
            pnlFiltros.Controls.Add(dtpFecha);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(1140, 76);
            pnlFiltros.TabIndex = 0;
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "dddd d 'de' MMMM yyyy";
            dtpFecha.Font = new Font("Segoe UI", 9.5F);
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(24, 23);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(280, 29);
            dtpFecha.TabIndex = 0;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // cboEstado
            // 
            cboEstado.Cursor = Cursors.Hand;
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FlatStyle = FlatStyle.Flat;
            cboEstado.Font = new Font("Segoe UI", 9.5F);
            cboEstado.ForeColor = Color.FromArgb(30, 28, 26);
            cboEstado.FormattingEnabled = true;
            cboEstado.Location = new Point(320, 23);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(190, 29);
            cboEstado.TabIndex = 1;
            cboEstado.SelectedIndexChanged += Filtros_Cambiaron;
            // 
            // pnlBuscar
            // 
            pnlBuscar.BackColor = Color.White;
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Location = new Point(526, 16);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Padding = new Padding(9, 8, 9, 8);
            pnlBuscar.Size = new Size(300, 43);
            pnlBuscar.TabIndex = 2;
            pnlBuscar.Click += pnlBuscar_Click;
            pnlBuscar.Paint += pnlBuscar_Paint;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.None;
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.Font = new Font("Segoe UI", 9.5F);
            txtBuscar.ForeColor = Color.FromArgb(30, 28, 26);
            txtBuscar.Location = new Point(9, 8);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "N.º de pedido, carnet o cajero";
            txtBuscar.Size = new Size(282, 22);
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
            btnActualizar.Font = new Font("Segoe UI", 9.5F);
            btnActualizar.ForeColor = Color.FromArgb(30, 28, 26);
            btnActualizar.Location = new Point(842, 17);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(130, 41);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // pnlResumen
            // 
            pnlResumen.Controls.Add(lblResumen);
            pnlResumen.Dock = DockStyle.Top;
            pnlResumen.Location = new Point(0, 76);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(1140, 50);
            pnlResumen.TabIndex = 1;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI Semibold", 11F);
            lblResumen.ForeColor = Color.FromArgb(30, 28, 26);
            lblResumen.Location = new Point(24, 10);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(100, 25);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Cargando…";
            // 
            // pnlLista
            // 
            pnlLista.Controls.Add(dgvPedidos);
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Location = new Point(0, 126);
            pnlLista.Name = "pnlLista";
            pnlLista.Padding = new Padding(24, 0, 24, 0);
            pnlLista.Size = new Size(1140, 552);
            pnlLista.TabIndex = 2;
            // 
            // dgvPedidos
            // 
            dgvPedidos.AllowUserToAddRows = false;
            dgvPedidos.AllowUserToDeleteRows = false;
            dgvPedidos.AllowUserToResizeRows = false;
            dgvPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedidos.BackgroundColor = Color.White;
            dgvPedidos.BorderStyle = BorderStyle.None;
            dgvPedidos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPedidos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPedidos.Columns.AddRange(new DataGridViewColumn[] { colNumero, colHora, colCajero, colCliente, colEstado, colTotal });
            dgvPedidos.Dock = DockStyle.Fill;
            dgvPedidos.Location = new Point(24, 0);
            dgvPedidos.MultiSelect = false;
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.ReadOnly = true;
            dgvPedidos.RowHeadersVisible = false;
            dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidos.Size = new Size(1092, 552);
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
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlAcciones
            // 
            pnlAcciones.Controls.Add(btnEntregar);
            pnlAcciones.Controls.Add(btnTicket);
            pnlAcciones.Controls.Add(lblDetalle);
            pnlAcciones.Dock = DockStyle.Bottom;
            pnlAcciones.Location = new Point(0, 678);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Size = new Size(1140, 82);
            pnlAcciones.TabIndex = 3;
            pnlAcciones.Paint += pnlAcciones_Paint;
            // 
            // lblDetalle
            // 
            lblDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDetalle.Font = new Font("Segoe UI", 9F);
            lblDetalle.ForeColor = Color.FromArgb(120, 114, 106);
            lblDetalle.Location = new Point(24, 14);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(690, 54);
            lblDetalle.TabIndex = 0;
            lblDetalle.Text = "Seleccione un pedido. Doble clic para ver su ticket.";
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
            btnTicket.Location = new Point(730, 18);
            btnTicket.Name = "btnTicket";
            btnTicket.Size = new Size(170, 46);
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
            btnEntregar.Location = new Point(912, 18);
            btnEntregar.Name = "btnEntregar";
            btnEntregar.Size = new Size(204, 46);
            btnEntregar.TabIndex = 2;
            btnEntregar.Text = "Marcar entregado";
            btnEntregar.UseVisualStyleBackColor = false;
            btnEntregar.Click += btnEntregar_Click;
            // 
            // FrmPedidos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1140, 760);
            Controls.Add(pnlLista);
            Controls.Add(pnlAcciones);
            Controls.Add(pnlResumen);
            Controls.Add(pnlFiltros);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmPedidos";
            Text = "Pedidos del día";
            Load += FrmPedidos_Load;
            pnlLista.ResumeLayout(false);
            pnlAcciones.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLista;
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
        private Panel pnlResumen;
        private Label lblResumen;
        private Panel pnlFiltros;
        private DateTimePicker dtpFecha;
        private ComboBox cboEstado;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private Button btnActualizar;
    }
}
