namespace CapaPresentacion
{
    partial class FrmProductos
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
            pnlTabla = new Panel();
            dgvProductos = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colDisponible = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            pnlResumen = new Panel();
            lblResumen = new Label();
            pnlFiltros = new Panel();
            chkInactivos = new CheckBox();
            cboFiltroCategoria = new ComboBox();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            pnlFicha = new Panel();
            btnDesactivar = new Button();
            btnArmarCombo = new Button();
            btnNuevo = new Button();
            btnGuardar = new Button();
            lblMensaje = new Label();
            chkActivo = new CheckBox();
            lblMedida = new Label();
            nudDisponible = new NumericUpDown();
            lblDisponible = new Label();
            nudPrecio = new NumericUpDown();
            lblPrecio = new Label();
            cboTipo = new ComboBox();
            lblTipo = new Label();
            cboCategoria = new ComboBox();
            lblCategoria = new Label();
            pnlNombre = new Panel();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblFichaAyuda = new Label();
            lblFichaTitulo = new Label();
            pnlLista.SuspendLayout();
            pnlTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            pnlResumen.SuspendLayout();
            pnlFiltros.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlFicha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDisponible).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            pnlNombre.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLista
            // 
            pnlLista.BackColor = Color.White;
            pnlLista.Controls.Add(pnlTabla);
            pnlLista.Controls.Add(pnlResumen);
            pnlLista.Controls.Add(pnlFiltros);
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Location = new Point(0, 0);
            pnlLista.Name = "pnlLista";
            pnlLista.Size = new Size(740, 760);
            pnlLista.TabIndex = 0;
            // 
            // pnlTabla
            // 
            pnlTabla.Controls.Add(dgvProductos);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Location = new Point(0, 76);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Padding = new Padding(24, 0, 24, 0);
            pnlTabla.Size = new Size(740, 636);
            pnlTabla.TabIndex = 1;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AllowUserToResizeRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { colNombre, colCategoria, colTipo, colPrecio, colDisponible, colEstado });
            dgvProductos.Dock = DockStyle.Fill;
            dgvProductos.Location = new Point(24, 0);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(692, 636);
            dgvProductos.TabIndex = 0;
            dgvProductos.SelectionChanged += dgvProductos_SelectionChanged;
            // 
            // colNombre
            // 
            colNombre.FillWeight = 34F;
            colNombre.HeaderText = "Producto";
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            colNombre.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colCategoria
            // 
            colCategoria.FillWeight = 14F;
            colCategoria.HeaderText = "Categoría";
            colCategoria.Name = "colCategoria";
            colCategoria.ReadOnly = true;
            colCategoria.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTipo
            // 
            colTipo.FillWeight = 18F;
            colTipo.HeaderText = "Tipo";
            colTipo.Name = "colTipo";
            colTipo.ReadOnly = true;
            colTipo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPrecio
            // 
            colPrecio.FillWeight = 13F;
            colPrecio.HeaderText = "Precio";
            colPrecio.Name = "colPrecio";
            colPrecio.ReadOnly = true;
            colPrecio.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDisponible
            // 
            colDisponible.FillWeight = 10F;
            colDisponible.HeaderText = "Quedan";
            colDisponible.Name = "colDisponible";
            colDisponible.ReadOnly = true;
            colDisponible.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEstado
            // 
            colEstado.FillWeight = 13F;
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            colEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlResumen
            // 
            pnlResumen.Controls.Add(lblResumen);
            pnlResumen.Dock = DockStyle.Bottom;
            pnlResumen.Location = new Point(0, 712);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(740, 48);
            pnlResumen.TabIndex = 2;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 9F);
            lblResumen.ForeColor = Color.FromArgb(120, 114, 106);
            lblResumen.Location = new Point(24, 14);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(70, 20);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Cargando…";
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(chkInactivos);
            pnlFiltros.Controls.Add(cboFiltroCategoria);
            pnlFiltros.Controls.Add(pnlBuscar);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(740, 76);
            pnlFiltros.TabIndex = 0;
            // 
            // chkInactivos
            // 
            chkInactivos.AutoSize = true;
            chkInactivos.Cursor = Cursors.Hand;
            chkInactivos.Font = new Font("Segoe UI", 9F);
            chkInactivos.ForeColor = Color.FromArgb(30, 28, 26);
            chkInactivos.Location = new Point(552, 26);
            chkInactivos.Name = "chkInactivos";
            chkInactivos.Size = new Size(176, 24);
            chkInactivos.TabIndex = 2;
            chkInactivos.Text = "Incluir fuera del menú";
            chkInactivos.UseVisualStyleBackColor = true;
            chkInactivos.CheckedChanged += Filtros_Cambiaron;
            // 
            // cboFiltroCategoria
            // 
            cboFiltroCategoria.Cursor = Cursors.Hand;
            cboFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroCategoria.FlatStyle = FlatStyle.Flat;
            cboFiltroCategoria.Font = new Font("Segoe UI", 9.5F);
            cboFiltroCategoria.ForeColor = Color.FromArgb(30, 28, 26);
            cboFiltroCategoria.FormattingEnabled = true;
            cboFiltroCategoria.Location = new Point(340, 23);
            cboFiltroCategoria.Name = "cboFiltroCategoria";
            cboFiltroCategoria.Size = new Size(196, 29);
            cboFiltroCategoria.TabIndex = 1;
            cboFiltroCategoria.Format += Combo_Format;
            cboFiltroCategoria.SelectedIndexChanged += Filtros_Cambiaron;
            // 
            // pnlBuscar
            // 
            pnlBuscar.BackColor = Color.White;
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Location = new Point(24, 16);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Padding = new Padding(9, 8, 9, 8);
            pnlBuscar.Size = new Size(300, 43);
            pnlBuscar.TabIndex = 0;
            pnlBuscar.Click += pnlCampo_Click;
            pnlBuscar.Paint += pnlCampo_Paint;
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
            txtBuscar.PlaceholderText = "Buscar por nombre…";
            txtBuscar.Size = new Size(282, 22);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += Filtros_Cambiaron;
            txtBuscar.Enter += txtCampo_FocoCambio;
            txtBuscar.Leave += txtCampo_FocoCambio;
            // 
            // pnlFicha
            // 
            pnlFicha.BackColor = Color.White;
            pnlFicha.Controls.Add(btnArmarCombo);
            pnlFicha.Controls.Add(btnDesactivar);
            pnlFicha.Controls.Add(btnNuevo);
            pnlFicha.Controls.Add(btnGuardar);
            pnlFicha.Controls.Add(lblMensaje);
            pnlFicha.Controls.Add(chkActivo);
            pnlFicha.Controls.Add(lblMedida);
            pnlFicha.Controls.Add(nudDisponible);
            pnlFicha.Controls.Add(lblDisponible);
            pnlFicha.Controls.Add(nudPrecio);
            pnlFicha.Controls.Add(lblPrecio);
            pnlFicha.Controls.Add(cboTipo);
            pnlFicha.Controls.Add(lblTipo);
            pnlFicha.Controls.Add(cboCategoria);
            pnlFicha.Controls.Add(lblCategoria);
            pnlFicha.Controls.Add(pnlNombre);
            pnlFicha.Controls.Add(lblNombre);
            pnlFicha.Controls.Add(lblFichaAyuda);
            pnlFicha.Controls.Add(lblFichaTitulo);
            pnlFicha.Dock = DockStyle.Right;
            pnlFicha.Location = new Point(740, 0);
            pnlFicha.Name = "pnlFicha";
            pnlFicha.Size = new Size(400, 760);
            pnlFicha.TabIndex = 1;
            pnlFicha.Paint += pnlFicha_Paint;
            // 
            // lblFichaTitulo
            // 
            lblFichaTitulo.Font = new Font("Segoe UI Semibold", 13F);
            lblFichaTitulo.ForeColor = Color.FromArgb(30, 28, 26);
            lblFichaTitulo.Location = new Point(24, 22);
            lblFichaTitulo.Name = "lblFichaTitulo";
            lblFichaTitulo.Size = new Size(352, 34);
            lblFichaTitulo.TabIndex = 0;
            lblFichaTitulo.Text = "Nuevo producto";
            // 
            // lblFichaAyuda
            // 
            lblFichaAyuda.Font = new Font("Segoe UI", 9F);
            lblFichaAyuda.ForeColor = Color.FromArgb(120, 114, 106);
            lblFichaAyuda.Location = new Point(24, 58);
            lblFichaAyuda.Name = "lblFichaAyuda";
            lblFichaAyuda.Size = new Size(352, 40);
            lblFichaAyuda.TabIndex = 1;
            lblFichaAyuda.Text = "Complete los datos y pulse Guardar.";
            // 
            // lblNombre
            // 
            lblNombre.Font = new Font("Segoe UI Semibold", 9F);
            lblNombre.ForeColor = Color.FromArgb(30, 28, 26);
            lblNombre.Location = new Point(24, 100);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(352, 22);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // pnlNombre
            // 
            pnlNombre.BackColor = Color.White;
            pnlNombre.Controls.Add(txtNombre);
            pnlNombre.Location = new Point(24, 124);
            pnlNombre.Name = "pnlNombre";
            pnlNombre.Padding = new Padding(9, 8, 9, 8);
            pnlNombre.Size = new Size(352, 43);
            pnlNombre.TabIndex = 3;
            pnlNombre.Click += pnlCampo_Click;
            pnlNombre.Paint += pnlCampo_Paint;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.Dock = DockStyle.Fill;
            txtNombre.Font = new Font("Segoe UI", 9.5F);
            txtNombre.ForeColor = Color.FromArgb(30, 28, 26);
            txtNombre.Location = new Point(9, 8);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(334, 22);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            txtNombre.Enter += txtCampo_FocoCambio;
            txtNombre.Leave += txtCampo_FocoCambio;
            // 
            // lblCategoria
            // 
            lblCategoria.Font = new Font("Segoe UI Semibold", 9F);
            lblCategoria.ForeColor = Color.FromArgb(30, 28, 26);
            lblCategoria.Location = new Point(24, 182);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(352, 22);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoría";
            // 
            // cboCategoria
            // 
            cboCategoria.Cursor = Cursors.Hand;
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FlatStyle = FlatStyle.Flat;
            cboCategoria.Font = new Font("Segoe UI", 9.5F);
            cboCategoria.ForeColor = Color.FromArgb(30, 28, 26);
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(24, 206);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(352, 29);
            cboCategoria.TabIndex = 5;
            cboCategoria.Format += Combo_Format;
            // 
            // lblTipo
            // 
            lblTipo.Font = new Font("Segoe UI Semibold", 9F);
            lblTipo.ForeColor = Color.FromArgb(30, 28, 26);
            lblTipo.Location = new Point(24, 250);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(352, 22);
            lblTipo.TabIndex = 6;
            lblTipo.Text = "Tipo";
            // 
            // cboTipo
            // 
            cboTipo.Cursor = Cursors.Hand;
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FlatStyle = FlatStyle.Flat;
            cboTipo.Font = new Font("Segoe UI", 9.5F);
            cboTipo.ForeColor = Color.FromArgb(30, 28, 26);
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(24, 274);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(352, 29);
            cboTipo.TabIndex = 7;
            cboTipo.Format += Combo_Format;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            // 
            // lblPrecio
            // 
            lblPrecio.Font = new Font("Segoe UI Semibold", 9F);
            lblPrecio.ForeColor = Color.FromArgb(30, 28, 26);
            lblPrecio.Location = new Point(24, 318);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(160, 22);
            lblPrecio.TabIndex = 8;
            lblPrecio.Text = "Precio (RD$)";
            // 
            // nudPrecio
            // 
            nudPrecio.BorderStyle = BorderStyle.FixedSingle;
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Font = new Font("Consolas", 10.5F);
            nudPrecio.ForeColor = Color.FromArgb(30, 28, 26);
            nudPrecio.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudPrecio.Location = new Point(24, 342);
            nudPrecio.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(160, 28);
            nudPrecio.TabIndex = 9;
            nudPrecio.TextAlign = HorizontalAlignment.Right;
            nudPrecio.ThousandsSeparator = true;
            // 
            // lblDisponible
            // 
            lblDisponible.Font = new Font("Segoe UI Semibold", 9F);
            lblDisponible.ForeColor = Color.FromArgb(30, 28, 26);
            lblDisponible.Location = new Point(200, 318);
            lblDisponible.Name = "lblDisponible";
            lblDisponible.Size = new Size(176, 22);
            lblDisponible.TabIndex = 10;
            lblDisponible.Text = "Disponibles hoy";
            // 
            // nudDisponible
            // 
            nudDisponible.BorderStyle = BorderStyle.FixedSingle;
            nudDisponible.Font = new Font("Consolas", 10.5F);
            nudDisponible.ForeColor = Color.FromArgb(30, 28, 26);
            nudDisponible.Location = new Point(200, 342);
            nudDisponible.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudDisponible.Name = "nudDisponible";
            nudDisponible.Size = new Size(90, 28);
            nudDisponible.TabIndex = 11;
            nudDisponible.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMedida
            // 
            lblMedida.Font = new Font("Segoe UI", 9F);
            lblMedida.ForeColor = Color.FromArgb(120, 114, 106);
            lblMedida.Location = new Point(296, 346);
            lblMedida.Name = "lblMedida";
            lblMedida.Size = new Size(80, 22);
            lblMedida.TabIndex = 12;
            lblMedida.Text = "porciones";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Cursor = Cursors.Hand;
            chkActivo.Font = new Font("Segoe UI", 9F);
            chkActivo.ForeColor = Color.FromArgb(30, 28, 26);
            chkActivo.Location = new Point(24, 392);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(178, 24);
            chkActivo.TabIndex = 13;
            chkActivo.Text = "Disponible en el menú";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 9F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(24, 428);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(352, 48);
            lblMensaje.TabIndex = 14;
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
            btnGuardar.Location = new Point(24, 484);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(352, 45);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(230, 226, 218);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnNuevo.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnNuevo.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9.5F);
            btnNuevo.ForeColor = Color.FromArgb(30, 28, 26);
            btnNuevo.Location = new Point(24, 539);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(171, 45);
            btnNuevo.TabIndex = 16;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnDesactivar
            // 
            btnDesactivar.BackColor = Color.FromArgb(230, 226, 218);
            btnDesactivar.Cursor = Cursors.Hand;
            btnDesactivar.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnDesactivar.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnDesactivar.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnDesactivar.FlatStyle = FlatStyle.Flat;
            btnDesactivar.Font = new Font("Segoe UI", 9.5F);
            btnDesactivar.ForeColor = Color.FromArgb(184, 58, 58);
            btnDesactivar.Location = new Point(205, 539);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(171, 45);
            btnDesactivar.TabIndex = 17;
            btnDesactivar.Text = "Sacar del menú";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // btnArmarCombo
            // 
            btnArmarCombo.BackColor = Color.White;
            btnArmarCombo.Cursor = Cursors.Hand;
            btnArmarCombo.FlatAppearance.BorderColor = Color.DarkGreen;
            btnArmarCombo.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 228, 212);
            btnArmarCombo.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 242, 233);
            btnArmarCombo.FlatStyle = FlatStyle.Flat;
            btnArmarCombo.Font = new Font("Segoe UI Semibold", 9.5F);
            btnArmarCombo.ForeColor = Color.DarkGreen;
            btnArmarCombo.Location = new Point(24, 594);
            btnArmarCombo.Name = "btnArmarCombo";
            btnArmarCombo.Size = new Size(352, 45);
            btnArmarCombo.TabIndex = 18;
            btnArmarCombo.Text = "Armar combo nuevo…";
            btnArmarCombo.UseVisualStyleBackColor = false;
            btnArmarCombo.Click += btnArmarCombo_Click;
            // 
            // FrmProductos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1140, 760);
            Controls.Add(pnlLista);
            Controls.Add(pnlFicha);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmProductos";
            Text = "Menú y porciones";
            Load += FrmProductos_Load;
            pnlLista.ResumeLayout(false);
            pnlTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlFicha.ResumeLayout(false);
            pnlFicha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDisponible).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            pnlNombre.ResumeLayout(false);
            pnlNombre.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLista;
        private Panel pnlTabla;
        private DataGridView dgvProductos;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colDisponible;
        private DataGridViewTextBoxColumn colEstado;
        private Panel pnlResumen;
        private Label lblResumen;
        private Panel pnlFiltros;
        private CheckBox chkInactivos;
        private ComboBox cboFiltroCategoria;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private Panel pnlFicha;
        private Button btnDesactivar;
        private Button btnArmarCombo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Label lblMensaje;
        private CheckBox chkActivo;
        private Label lblMedida;
        private NumericUpDown nudDisponible;
        private Label lblDisponible;
        private NumericUpDown nudPrecio;
        private Label lblPrecio;
        private ComboBox cboTipo;
        private Label lblTipo;
        private ComboBox cboCategoria;
        private Label lblCategoria;
        private Panel pnlNombre;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblFichaAyuda;
        private Label lblFichaTitulo;
    }
}