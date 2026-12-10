namespace CapaPresentacion
{
    partial class FrmCombo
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
            grpProductos = new GroupBox();
            grpDatos = new GroupBox();
            pnlEncabezado = new Panel();
            lblInstruccion = new Label();
            lblTitulo = new Label();
            lblNombre = new Label();
            pnlNombre = new Panel();
            txtNombre = new TextBox();
            lblPrecio = new Label();
            nudPrecio = new NumericUpDown();
            lblProducto = new Label();
            cboProducto = new ComboBox();
            nudCantidad = new NumericUpDown();
            btnAgregar = new Button();
            dgvComponentes = new DataGridView();
            colProducto = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colSubtotal = new DataGridViewTextBoxColumn();
            colQuitar = new DataGridViewLinkColumn();
            lblCalculo = new Label();
            chkActivo = new CheckBox();
            lblMensaje = new Label();
            btnCancelar = new Button();
            btnGuardar = new Button();
            pnlEncabezado.SuspendLayout();
            pnlNombre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvComponentes).BeginInit();
            grpDatos.SuspendLayout();
            grpProductos.SuspendLayout();
            SuspendLayout();
            //
            // pnlEncabezado
            //
            pnlEncabezado.BackColor = Color.Gray;
            pnlEncabezado.Controls.Add(lblInstruccion);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(720, 68);
            pnlEncabezado.TabIndex = 0;
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 14F);
            lblTitulo.ForeColor = Color.FromArgb(244, 242, 237);
            lblTitulo.Location = new Point(22, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(160, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Armar combo";
            //
            // lblInstruccion
            //
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 9F);
            lblInstruccion.ForeColor = Color.FromArgb(201, 191, 178);
            lblInstruccion.Location = new Point(24, 40);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(380, 20);
            lblInstruccion.TabIndex = 1;
            lblInstruccion.Text = "Escoja los productos que lleva y póngale un precio especial.";
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(pnlNombre);
            grpDatos.Controls.Add(lblPrecio);
            grpDatos.Controls.Add(nudPrecio);
            grpDatos.Location = new Point(16, 80);
            grpDatos.Size = new Size(688, 90);
            grpDatos.TabIndex = 1;
            grpDatos.Font = new Font("Segoe UI Semibold", 9.75F);
            grpDatos.ForeColor = Color.FromArgb(30, 28, 26);
            grpDatos.Name = "grpDatos";
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del combo";
            //
            // lblNombre
            //
            lblNombre.Font = new Font("Segoe UI", 9F);
            lblNombre.ForeColor = Color.FromArgb(30, 28, 26);
            lblNombre.Location = new Point(12, 24);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(440, 22);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre del combo:";
            //
            // pnlNombre
            //
            pnlNombre.BackColor = Color.White;
            pnlNombre.Controls.Add(txtNombre);
            pnlNombre.Location = new Point(12, 48);
            pnlNombre.Name = "pnlNombre";
            pnlNombre.Padding = new Padding(8, 6, 8, 4);
            pnlNombre.Size = new Size(440, 32);
            pnlNombre.TabIndex = 2;
            pnlNombre.Click += pnlNombre_Click;
            pnlNombre.Paint += pnlNombre_Paint;
            //
            // txtNombre
            //
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.Dock = DockStyle.Fill;
            txtNombre.Font = new Font("Segoe UI", 9F);
            txtNombre.ForeColor = Color.FromArgb(30, 28, 26);
            txtNombre.Location = new Point(8, 6);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Ej.: Combo desayuno";
            txtNombre.Size = new Size(424, 20);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            txtNombre.Enter += txtNombre_FocoCambio;
            txtNombre.Leave += txtNombre_FocoCambio;
            //
            // lblPrecio
            //
            lblPrecio.Font = new Font("Segoe UI", 9F);
            lblPrecio.ForeColor = Color.FromArgb(30, 28, 26);
            lblPrecio.Location = new Point(468, 24);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(208, 22);
            lblPrecio.TabIndex = 3;
            lblPrecio.Text = "Precio del combo (RD$):";
            //
            // nudPrecio
            //
            nudPrecio.BorderStyle = BorderStyle.Fixed3D;
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            nudPrecio.ForeColor = Color.DarkGreen;
            nudPrecio.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudPrecio.Location = new Point(468, 50);
            nudPrecio.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(208, 27);
            nudPrecio.TabIndex = 4;
            nudPrecio.TextAlign = HorizontalAlignment.Right;
            nudPrecio.ThousandsSeparator = true;
            nudPrecio.ValueChanged += nudPrecio_ValueChanged;
            // 
            // grpProductos
            // 
            grpProductos.Controls.Add(lblProducto);
            grpProductos.Controls.Add(cboProducto);
            grpProductos.Controls.Add(nudCantidad);
            grpProductos.Controls.Add(btnAgregar);
            grpProductos.Controls.Add(dgvComponentes);
            grpProductos.Controls.Add(lblCalculo);
            grpProductos.Location = new Point(16, 178);
            grpProductos.Size = new Size(688, 298);
            grpProductos.TabIndex = 2;
            grpProductos.Font = new Font("Segoe UI Semibold", 9.75F);
            grpProductos.ForeColor = Color.FromArgb(30, 28, 26);
            grpProductos.Name = "grpProductos";
            grpProductos.TabStop = false;
            grpProductos.Text = "Productos que lleva";
            //
            // lblProducto
            //
            lblProducto.Font = new Font("Segoe UI", 9F);
            lblProducto.ForeColor = Color.FromArgb(30, 28, 26);
            lblProducto.Location = new Point(12, 24);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(436, 22);
            lblProducto.TabIndex = 5;
            lblProducto.Text = "Agregar producto y cantidad:";
            //
            // cboProducto
            //
            cboProducto.Cursor = Cursors.Hand;
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.FlatStyle = FlatStyle.Flat;
            cboProducto.Font = new Font("Segoe UI", 9F);
            cboProducto.ForeColor = Color.FromArgb(30, 28, 26);
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(12, 48);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(436, 28);
            cboProducto.TabIndex = 6;
            cboProducto.Format += cboProducto_Format;
            //
            // nudCantidad
            //
            nudCantidad.BorderStyle = BorderStyle.Fixed3D;
            nudCantidad.Font = new Font("Consolas", 10.5F);
            nudCantidad.ForeColor = Color.FromArgb(30, 28, 26);
            nudCantidad.Location = new Point(458, 49);
            nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(70, 27);
            nudCantidad.TabIndex = 7;
            nudCantidad.TextAlign = HorizontalAlignment.Right;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAgregar
            //
            btnAgregar.BackColor = Color.FromArgb(230, 226, 218);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnAgregar.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnAgregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 9F);
            btnAgregar.ForeColor = Color.FromArgb(30, 28, 26);
            btnAgregar.Location = new Point(540, 46);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(136, 32);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            //
            // dgvComponentes
            //
            dgvComponentes.AllowUserToAddRows = false;
            dgvComponentes.AllowUserToDeleteRows = false;
            dgvComponentes.AllowUserToResizeRows = false;
            dgvComponentes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComponentes.BackgroundColor = Color.White;
            dgvComponentes.BorderStyle = BorderStyle.FixedSingle;
            dgvComponentes.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvComponentes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvComponentes.Columns.AddRange(new DataGridViewColumn[] { colProducto, colCantidad, colPrecio, colSubtotal, colQuitar });
            dgvComponentes.Location = new Point(12, 86);
            dgvComponentes.MultiSelect = false;
            dgvComponentes.Name = "dgvComponentes";
            dgvComponentes.ReadOnly = true;
            dgvComponentes.RowHeadersVisible = false;
            dgvComponentes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComponentes.Size = new Size(664, 176);
            dgvComponentes.TabIndex = 9;
            dgvComponentes.CellContentClick += dgvComponentes_CellContentClick;
            //
            // colProducto
            //
            colProducto.FillWeight = 42F;
            colProducto.HeaderText = "Producto";
            colProducto.Name = "colProducto";
            colProducto.ReadOnly = true;
            colProducto.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colCantidad
            //
            colCantidad.FillWeight = 10F;
            colCantidad.HeaderText = "Cant.";
            colCantidad.Name = "colCantidad";
            colCantidad.ReadOnly = true;
            colCantidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colPrecio
            //
            colPrecio.FillWeight = 16F;
            colPrecio.HeaderText = "Precio";
            colPrecio.Name = "colPrecio";
            colPrecio.ReadOnly = true;
            colPrecio.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colSubtotal
            //
            colSubtotal.FillWeight = 16F;
            colSubtotal.HeaderText = "Subtotal";
            colSubtotal.Name = "colSubtotal";
            colSubtotal.ReadOnly = true;
            colSubtotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colQuitar
            //
            colQuitar.ActiveLinkColor = Color.FromArgb(184, 58, 58);
            colQuitar.FillWeight = 12F;
            colQuitar.HeaderText = "";
            colQuitar.LinkColor = Color.FromArgb(184, 58, 58);
            colQuitar.Name = "colQuitar";
            colQuitar.ReadOnly = true;
            colQuitar.Text = "Quitar";
            colQuitar.TrackVisitedState = false;
            colQuitar.UseColumnTextForLinkValue = true;
            //
            // lblCalculo
            //
            lblCalculo.Font = new Font("Consolas", 10F);
            lblCalculo.ForeColor = Color.FromArgb(61, 122, 82);
            lblCalculo.Location = new Point(12, 266);
            lblCalculo.Name = "lblCalculo";
            lblCalculo.Size = new Size(664, 24);
            lblCalculo.TabIndex = 10;
            lblCalculo.Text = "Por separado RD$ 0.00";
            //
            // chkActivo
            //
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Cursor = Cursors.Hand;
            chkActivo.Font = new Font("Segoe UI", 9F);
            chkActivo.ForeColor = Color.FromArgb(30, 28, 26);
            chkActivo.Location = new Point(24, 486);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(178, 24);
            chkActivo.TabIndex = 11;
            chkActivo.Text = "Disponible en el menú";
            chkActivo.UseVisualStyleBackColor = true;
            //
            // lblMensaje
            //
            lblMensaje.Font = new Font("Segoe UI", 9F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(24, 512);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(370, 48);
            lblMensaje.TabIndex = 12;
            //
            // btnCancelar
            //
            btnCancelar.BackColor = Color.FromArgb(230, 226, 218);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnCancelar.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F);
            btnCancelar.ForeColor = Color.FromArgb(30, 28, 26);
            btnCancelar.Location = new Point(406, 516);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(140, 40);
            btnCancelar.TabIndex = 14;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            //
            // btnGuardar
            //
            btnGuardar.BackColor = Color.DarkGreen;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI Semibold", 9.5F);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(556, 516);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(140, 40);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar combo";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            //
            // FrmCombo
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            CancelButton = btnCancelar;
            ClientSize = new Size(720, 572);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            Controls.Add(lblMensaje);
            Controls.Add(chkActivo);
            Controls.Add(grpDatos);
            Controls.Add(grpProductos);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCombo";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Combo";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlNombre.ResumeLayout(false);
            pnlNombre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvComponentes).EndInit();
            grpDatos.ResumeLayout(false);
            grpProductos.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpProductos;
        private GroupBox grpDatos;
        private Panel pnlEncabezado;
        private Label lblInstruccion;
        private Label lblTitulo;
        private Label lblNombre;
        private Panel pnlNombre;
        private TextBox txtNombre;
        private Label lblPrecio;
        private NumericUpDown nudPrecio;
        private Label lblProducto;
        private ComboBox cboProducto;
        private NumericUpDown nudCantidad;
        private Button btnAgregar;
        private DataGridView dgvComponentes;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colSubtotal;
        private DataGridViewLinkColumn colQuitar;
        private Label lblCalculo;
        private CheckBox chkActivo;
        private Label lblMensaje;
        private Button btnCancelar;
        private Button btnGuardar;
    }
}
