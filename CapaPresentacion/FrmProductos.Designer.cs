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
            pnlFiltros = new Panel();
            grpFiltros = new GroupBox();
            lblBuscarT = new Label();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            lblCategoriaT = new Label();
            cboFiltroCategoria = new ComboBox();
            chkInactivos = new CheckBox();
            grpLista = new GroupBox();
            dgvProductos = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colDisponible = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            pnlResumen = new Panel();
            grpResumen = new GroupBox();
            lblMostrandoT = new Label();
            lblMostrando = new Label();
            lblEnMenuT = new Label();
            lblEnMenu = new Label();
            lblAgotadosT = new Label();
            lblAgotados = new Label();
            lblPorAgotarseT = new Label();
            lblPorAgotarse = new Label();
            pnlFicha = new Panel();
            grpFicha = new GroupBox();
            lblFichaAyuda = new Label();
            lblNombre = new Label();
            pnlNombre = new Panel();
            txtNombre = new TextBox();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblPrecio = new Label();
            nudPrecio = new NumericUpDown();
            lblDisponible = new Label();
            nudDisponible = new NumericUpDown();
            lblMedida = new Label();
            chkActivo = new CheckBox();
            lblMensaje = new Label();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnDesactivar = new Button();
            btnArmarCombo = new Button();
            pnlLista.SuspendLayout();
            pnlFiltros.SuspendLayout();
            grpFiltros.SuspendLayout();
            pnlBuscar.SuspendLayout();
            grpLista.SuspendLayout();
            pnlResumen.SuspendLayout();
            grpResumen.SuspendLayout();
            pnlFicha.SuspendLayout();
            grpFicha.SuspendLayout();
            pnlNombre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDisponible).BeginInit();
            SuspendLayout();
            // 
            // pnlLista
            // 
            pnlLista.Controls.Add(grpLista);
            pnlLista.Controls.Add(pnlResumen);
            pnlLista.Controls.Add(pnlFiltros);
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Location = new Point(12, 10);
            pnlLista.Name = "pnlLista";
            pnlLista.Padding = new Padding(0, 0, 8, 0);
            pnlLista.Size = new Size(736, 740);
            pnlLista.TabIndex = 0;
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(grpFiltros);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(728, 70);
            pnlFiltros.TabIndex = 0;
            // 
            // grpFiltros
            // 
            grpFiltros.Controls.Add(lblBuscarT);
            grpFiltros.Controls.Add(pnlBuscar);
            grpFiltros.Controls.Add(lblCategoriaT);
            grpFiltros.Controls.Add(cboFiltroCategoria);
            grpFiltros.Controls.Add(chkInactivos);
            grpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpFiltros.Location = new Point(0, 0);
            grpFiltros.Size = new Size(728, 64);
            grpFiltros.TabIndex = 0;
            grpFiltros.Font = new Font("Segoe UI Semibold", 9.75F);
            grpFiltros.ForeColor = Color.FromArgb(30, 28, 26);
            grpFiltros.Name = "grpFiltros";
            grpFiltros.TabStop = false;
            grpFiltros.Text = "Filtros";
            // 
            // lblBuscarT
            // 
            lblBuscarT.Font = new Font("Segoe UI", 9F);
            lblBuscarT.ForeColor = Color.FromArgb(30, 28, 26);
            lblBuscarT.Location = new Point(12, 26);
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
            pnlBuscar.Location = new Point(70, 23);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Padding = new Padding(8, 6, 8, 4);
            pnlBuscar.Size = new Size(214, 32);
            pnlBuscar.TabIndex = 0;
            pnlBuscar.Click += pnlCampo_Click;
            pnlBuscar.Paint += pnlCampo_Paint;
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
            txtBuscar.PlaceholderText = "Nombre del producto…";
            txtBuscar.Size = new Size(198, 20);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += Filtros_Cambiaron;
            txtBuscar.KeyPress += txtSoloLetras_KeyPress;
            txtBuscar.Enter += txtCampo_FocoCambio;
            txtBuscar.Leave += txtCampo_FocoCambio;
            // 
            // lblCategoriaT
            // 
            lblCategoriaT.Font = new Font("Segoe UI", 9F);
            lblCategoriaT.ForeColor = Color.FromArgb(30, 28, 26);
            lblCategoriaT.Location = new Point(292, 26);
            lblCategoriaT.Name = "lblCategoriaT";
            lblCategoriaT.Size = new Size(88, 26);
            lblCategoriaT.TabIndex = 0;
            lblCategoriaT.Text = "Categoría:";
            lblCategoriaT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboFiltroCategoria
            // 
            cboFiltroCategoria.Cursor = Cursors.Hand;
            cboFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroCategoria.Font = new Font("Segoe UI", 9F);
            cboFiltroCategoria.ForeColor = Color.FromArgb(30, 28, 26);
            cboFiltroCategoria.FormattingEnabled = true;
            cboFiltroCategoria.Location = new Point(382, 25);
            cboFiltroCategoria.Name = "cboFiltroCategoria";
            cboFiltroCategoria.Size = new Size(164, 28);
            cboFiltroCategoria.TabIndex = 1;
            cboFiltroCategoria.Format += Combo_Format;
            cboFiltroCategoria.SelectedIndexChanged += Filtros_Cambiaron;
            // 
            // chkInactivos
            // 
            chkInactivos.AutoSize = true;
            chkInactivos.Cursor = Cursors.Hand;
            chkInactivos.Font = new Font("Segoe UI", 9F);
            chkInactivos.ForeColor = Color.FromArgb(30, 28, 26);
            chkInactivos.Location = new Point(556, 28);
            chkInactivos.Name = "chkInactivos";
            chkInactivos.Size = new Size(166, 24);
            chkInactivos.TabIndex = 2;
            chkInactivos.Text = "Incluir fuera del menú";
            chkInactivos.UseVisualStyleBackColor = true;
            chkInactivos.CheckedChanged += Filtros_Cambiaron;
            // 
            // grpLista
            // 
            grpLista.Controls.Add(dgvProductos);
            grpLista.Dock = DockStyle.Fill;
            grpLista.Location = new Point(0, 70);
            grpLista.Padding = new Padding(8, 6, 8, 8);
            grpLista.Size = new Size(728, 600);
            grpLista.TabIndex = 1;
            grpLista.Font = new Font("Segoe UI Semibold", 9.75F);
            grpLista.ForeColor = Color.FromArgb(30, 28, 26);
            grpLista.Name = "grpLista";
            grpLista.TabStop = false;
            grpLista.Text = "Productos";
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AllowUserToResizeRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { colNombre, colCategoria, colTipo, colPrecio, colDisponible, colEstado });
            dgvProductos.Dock = DockStyle.Fill;
            dgvProductos.Font = new Font("Segoe UI", 9F);
            dgvProductos.Location = new Point(8, 28);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(712, 564);
            dgvProductos.TabIndex = 0;
            dgvProductos.SelectionChanged += dgvProductos_SelectionChanged;
            // 
            // colNombre
            // 
            colNombre.FillWeight = 32F;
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
            colPrecio.FillWeight = 14F;
            colPrecio.HeaderText = "Precio (RD$)";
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
            colEstado.FillWeight = 16F;
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            colEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlResumen
            // 
            pnlResumen.Controls.Add(grpResumen);
            pnlResumen.Dock = DockStyle.Bottom;
            pnlResumen.Location = new Point(0, 670);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(728, 70);
            pnlResumen.TabIndex = 2;
            // 
            // grpResumen
            // 
            grpResumen.Controls.Add(lblMostrandoT);
            grpResumen.Controls.Add(lblMostrando);
            grpResumen.Controls.Add(lblEnMenuT);
            grpResumen.Controls.Add(lblEnMenu);
            grpResumen.Controls.Add(lblAgotadosT);
            grpResumen.Controls.Add(lblAgotados);
            grpResumen.Controls.Add(lblPorAgotarseT);
            grpResumen.Controls.Add(lblPorAgotarse);
            grpResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpResumen.Location = new Point(0, 6);
            grpResumen.Size = new Size(728, 64);
            grpResumen.TabIndex = 0;
            grpResumen.Font = new Font("Segoe UI Semibold", 9.75F);
            grpResumen.ForeColor = Color.FromArgb(30, 28, 26);
            grpResumen.Name = "grpResumen";
            grpResumen.TabStop = false;
            grpResumen.Text = "Resumen del menú";
            // 
            // lblMostrandoT
            // 
            lblMostrandoT.Font = new Font("Segoe UI", 9F);
            lblMostrandoT.ForeColor = Color.FromArgb(30, 28, 26);
            lblMostrandoT.Location = new Point(12, 27);
            lblMostrandoT.Name = "lblMostrandoT";
            lblMostrandoT.Size = new Size(100, 26);
            lblMostrandoT.TabIndex = 0;
            lblMostrandoT.Text = "Mostrando:";
            lblMostrandoT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMostrando
            // 
            lblMostrando.BackColor = Color.White;
            lblMostrando.Padding = new Padding(0, 0, 6, 0);
            lblMostrando.Paint += lblValor_Paint;
            lblMostrando.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblMostrando.ForeColor = Color.FromArgb(30, 28, 26);
            lblMostrando.Location = new Point(114, 24);
            lblMostrando.Name = "lblMostrando";
            lblMostrando.Size = new Size(56, 30);
            lblMostrando.TabIndex = 0;
            lblMostrando.Text = "0";
            lblMostrando.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblEnMenuT
            // 
            lblEnMenuT.Font = new Font("Segoe UI", 9F);
            lblEnMenuT.ForeColor = Color.FromArgb(30, 28, 26);
            lblEnMenuT.Location = new Point(186, 27);
            lblEnMenuT.Name = "lblEnMenuT";
            lblEnMenuT.Size = new Size(104, 26);
            lblEnMenuT.TabIndex = 0;
            lblEnMenuT.Text = "En el menú:";
            lblEnMenuT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEnMenu
            // 
            lblEnMenu.BackColor = Color.White;
            lblEnMenu.Padding = new Padding(0, 0, 6, 0);
            lblEnMenu.Paint += lblValor_Paint;
            lblEnMenu.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblEnMenu.ForeColor = Color.FromArgb(30, 28, 26);
            lblEnMenu.Location = new Point(292, 24);
            lblEnMenu.Name = "lblEnMenu";
            lblEnMenu.Size = new Size(56, 30);
            lblEnMenu.TabIndex = 0;
            lblEnMenu.Text = "0";
            lblEnMenu.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAgotadosT
            // 
            lblAgotadosT.Font = new Font("Segoe UI", 9F);
            lblAgotadosT.ForeColor = Color.FromArgb(30, 28, 26);
            lblAgotadosT.Location = new Point(364, 27);
            lblAgotadosT.Name = "lblAgotadosT";
            lblAgotadosT.Size = new Size(92, 26);
            lblAgotadosT.TabIndex = 0;
            lblAgotadosT.Text = "Agotados:";
            lblAgotadosT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAgotados
            // 
            lblAgotados.BackColor = Color.White;
            lblAgotados.Padding = new Padding(0, 0, 6, 0);
            lblAgotados.Paint += lblValor_Paint;
            lblAgotados.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblAgotados.ForeColor = Color.FromArgb(30, 28, 26);
            lblAgotados.Location = new Point(458, 24);
            lblAgotados.Name = "lblAgotados";
            lblAgotados.Size = new Size(56, 30);
            lblAgotados.TabIndex = 0;
            lblAgotados.Text = "0";
            lblAgotados.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPorAgotarseT
            // 
            lblPorAgotarseT.Font = new Font("Segoe UI", 9F);
            lblPorAgotarseT.ForeColor = Color.FromArgb(30, 28, 26);
            lblPorAgotarseT.Location = new Point(530, 27);
            lblPorAgotarseT.Name = "lblPorAgotarseT";
            lblPorAgotarseT.Size = new Size(110, 26);
            lblPorAgotarseT.TabIndex = 0;
            lblPorAgotarseT.Text = "Por agotarse:";
            lblPorAgotarseT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPorAgotarse
            // 
            lblPorAgotarse.BackColor = Color.White;
            lblPorAgotarse.Padding = new Padding(0, 0, 6, 0);
            lblPorAgotarse.Paint += lblValor_Paint;
            lblPorAgotarse.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblPorAgotarse.ForeColor = Color.FromArgb(30, 28, 26);
            lblPorAgotarse.Location = new Point(642, 24);
            lblPorAgotarse.Name = "lblPorAgotarse";
            lblPorAgotarse.Size = new Size(56, 30);
            lblPorAgotarse.TabIndex = 0;
            lblPorAgotarse.Text = "0";
            lblPorAgotarse.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlFicha
            // 
            pnlFicha.Controls.Add(grpFicha);
            pnlFicha.Dock = DockStyle.Right;
            pnlFicha.Location = new Point(748, 10);
            pnlFicha.Name = "pnlFicha";
            pnlFicha.Size = new Size(380, 740);
            pnlFicha.TabIndex = 1;
            // 
            // grpFicha
            // 
            grpFicha.Controls.Add(lblFichaAyuda);
            grpFicha.Controls.Add(lblNombre);
            grpFicha.Controls.Add(pnlNombre);
            grpFicha.Controls.Add(lblCategoria);
            grpFicha.Controls.Add(cboCategoria);
            grpFicha.Controls.Add(lblTipo);
            grpFicha.Controls.Add(cboTipo);
            grpFicha.Controls.Add(lblPrecio);
            grpFicha.Controls.Add(nudPrecio);
            grpFicha.Controls.Add(lblDisponible);
            grpFicha.Controls.Add(nudDisponible);
            grpFicha.Controls.Add(lblMedida);
            grpFicha.Controls.Add(chkActivo);
            grpFicha.Controls.Add(lblMensaje);
            grpFicha.Controls.Add(btnGuardar);
            grpFicha.Controls.Add(btnNuevo);
            grpFicha.Controls.Add(btnDesactivar);
            grpFicha.Controls.Add(btnArmarCombo);
            grpFicha.Dock = DockStyle.Fill;
            grpFicha.Location = new Point(0, 0);
            grpFicha.Size = new Size(380, 740);
            grpFicha.TabIndex = 0;
            grpFicha.Font = new Font("Segoe UI Semibold", 9.75F);
            grpFicha.ForeColor = Color.FromArgb(30, 28, 26);
            grpFicha.Name = "grpFicha";
            grpFicha.TabStop = false;
            grpFicha.Text = "Nuevo producto";
            // 
            // lblFichaAyuda
            // 
            lblFichaAyuda.Font = new Font("Segoe UI", 8.5F);
            lblFichaAyuda.ForeColor = Color.FromArgb(120, 114, 106);
            lblFichaAyuda.Location = new Point(12, 24);
            lblFichaAyuda.Name = "lblFichaAyuda";
            lblFichaAyuda.Size = new Size(356, 36);
            lblFichaAyuda.TabIndex = 0;
            lblFichaAyuda.Text = "Complete los datos y pulse Guardar.";
            lblFichaAyuda.TextAlign = ContentAlignment.TopLeft;
            // 
            // lblNombre
            // 
            lblNombre.Font = new Font("Segoe UI", 9F);
            lblNombre.ForeColor = Color.FromArgb(30, 28, 26);
            lblNombre.Location = new Point(12, 62);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(356, 22);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlNombre
            // 
            pnlNombre.BackColor = Color.White;
            pnlNombre.Controls.Add(txtNombre);
            pnlNombre.Location = new Point(12, 84);
            pnlNombre.Name = "pnlNombre";
            pnlNombre.Padding = new Padding(8, 6, 8, 4);
            pnlNombre.Size = new Size(356, 32);
            pnlNombre.TabIndex = 2;
            pnlNombre.Click += pnlCampo_Click;
            pnlNombre.Paint += pnlCampo_Paint;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.Dock = DockStyle.Fill;
            txtNombre.Font = new Font("Segoe UI", 9F);
            txtNombre.ForeColor = Color.FromArgb(30, 28, 26);
            txtNombre.Location = new Point(8, 6);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(340, 20);
            txtNombre.TabIndex = 0;
            txtNombre.MaxLength = 60;
            txtNombre.TextChanged += txtNombre_TextChanged;
            txtNombre.Enter += txtCampo_FocoCambio;
            txtNombre.Leave += txtCampo_FocoCambio;
            // 
            // lblCategoria
            // 
            lblCategoria.Font = new Font("Segoe UI", 9F);
            lblCategoria.ForeColor = Color.FromArgb(30, 28, 26);
            lblCategoria.Location = new Point(12, 124);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(356, 22);
            lblCategoria.TabIndex = 3;
            lblCategoria.Text = "Categoría:";
            lblCategoria.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboCategoria
            // 
            cboCategoria.Cursor = Cursors.Hand;
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Font = new Font("Segoe UI", 9F);
            cboCategoria.ForeColor = Color.FromArgb(30, 28, 26);
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(12, 146);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(356, 28);
            cboCategoria.TabIndex = 4;
            cboCategoria.Format += Combo_Format;
            // 
            // lblTipo
            // 
            lblTipo.Font = new Font("Segoe UI", 9F);
            lblTipo.ForeColor = Color.FromArgb(30, 28, 26);
            lblTipo.Location = new Point(12, 184);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(356, 22);
            lblTipo.TabIndex = 5;
            lblTipo.Text = "Tipo:";
            lblTipo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboTipo
            // 
            cboTipo.Cursor = Cursors.Hand;
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Font = new Font("Segoe UI", 9F);
            cboTipo.ForeColor = Color.FromArgb(30, 28, 26);
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(12, 206);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(356, 28);
            cboTipo.TabIndex = 6;
            cboTipo.Format += Combo_Format;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            // 
            // lblPrecio
            // 
            lblPrecio.Font = new Font("Segoe UI", 9F);
            lblPrecio.ForeColor = Color.FromArgb(30, 28, 26);
            lblPrecio.Location = new Point(12, 244);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(160, 22);
            lblPrecio.TabIndex = 7;
            lblPrecio.Text = "Precio (RD$):";
            lblPrecio.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudPrecio
            // 
            nudPrecio.BorderStyle = BorderStyle.Fixed3D;
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            nudPrecio.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudPrecio.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudPrecio.ThousandsSeparator = true;
            nudPrecio.ForeColor = Color.DarkGreen;
            nudPrecio.Location = new Point(12, 266);
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(160, 27);
            nudPrecio.TabIndex = 8;
            nudPrecio.TextAlign = HorizontalAlignment.Right;
            // 
            // lblDisponible
            // 
            lblDisponible.Font = new Font("Segoe UI", 9F);
            lblDisponible.ForeColor = Color.FromArgb(30, 28, 26);
            lblDisponible.Location = new Point(184, 244);
            lblDisponible.Name = "lblDisponible";
            lblDisponible.Size = new Size(184, 22);
            lblDisponible.TabIndex = 9;
            lblDisponible.Text = "Disponibles hoy:";
            lblDisponible.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudDisponible
            // 
            nudDisponible.BorderStyle = BorderStyle.Fixed3D;
            nudDisponible.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            nudDisponible.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudDisponible.ForeColor = Color.FromArgb(30, 28, 26);
            nudDisponible.Location = new Point(184, 266);
            nudDisponible.Name = "nudDisponible";
            nudDisponible.Size = new Size(90, 27);
            nudDisponible.TabIndex = 10;
            nudDisponible.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMedida
            // 
            lblMedida.Font = new Font("Segoe UI", 9F);
            lblMedida.ForeColor = Color.FromArgb(120, 114, 106);
            lblMedida.Location = new Point(280, 268);
            lblMedida.Name = "lblMedida";
            lblMedida.Size = new Size(88, 24);
            lblMedida.TabIndex = 11;
            lblMedida.Text = "porciones";
            lblMedida.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Cursor = Cursors.Hand;
            chkActivo.Font = new Font("Segoe UI", 9F);
            chkActivo.ForeColor = Color.FromArgb(30, 28, 26);
            chkActivo.Location = new Point(12, 306);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(178, 24);
            chkActivo.TabIndex = 12;
            chkActivo.Text = "Disponible en el menú";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 8.5F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(12, 334);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(356, 42);
            lblMensaje.TabIndex = 13;
            lblMensaje.Text = "";
            lblMensaje.TextAlign = ContentAlignment.TopLeft;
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
            btnGuardar.Location = new Point(12, 380);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(356, 40);
            btnGuardar.TabIndex = 14;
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
            btnNuevo.Font = new Font("Segoe UI", 9F);
            btnNuevo.ForeColor = Color.FromArgb(30, 28, 26);
            btnNuevo.Location = new Point(12, 426);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(174, 36);
            btnNuevo.TabIndex = 15;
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
            btnDesactivar.Font = new Font("Segoe UI", 9F);
            btnDesactivar.ForeColor = Color.FromArgb(184, 58, 58);
            btnDesactivar.Location = new Point(194, 426);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(174, 36);
            btnDesactivar.TabIndex = 16;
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
            btnArmarCombo.Font = new Font("Segoe UI Semibold", 9F);
            btnArmarCombo.ForeColor = Color.DarkGreen;
            btnArmarCombo.Location = new Point(12, 468);
            btnArmarCombo.Name = "btnArmarCombo";
            btnArmarCombo.Size = new Size(356, 36);
            btnArmarCombo.TabIndex = 17;
            btnArmarCombo.Text = "Armar combo nuevo…";
            btnArmarCombo.UseVisualStyleBackColor = false;
            btnArmarCombo.Click += btnArmarCombo_Click;
            // 
            // FrmProductos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1140, 760);
            Controls.Add(pnlLista);
            Controls.Add(pnlFicha);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmProductos";
            Padding = new Padding(12, 10, 12, 10);
            Text = "Menú y porciones";
            Load += FrmProductos_Load;
            pnlLista.ResumeLayout(false);
            pnlFiltros.ResumeLayout(false);
            grpFiltros.ResumeLayout(false);
            grpFiltros.PerformLayout();
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            grpLista.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            grpResumen.ResumeLayout(false);
            pnlFicha.ResumeLayout(false);
            grpFicha.ResumeLayout(false);
            grpFicha.PerformLayout();
            pnlNombre.ResumeLayout(false);
            pnlNombre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDisponible).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLista;
        private Panel pnlFiltros;
        private GroupBox grpFiltros;
        private Label lblBuscarT;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private Label lblCategoriaT;
        private ComboBox cboFiltroCategoria;
        private CheckBox chkInactivos;
        private GroupBox grpLista;
        private DataGridView dgvProductos;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colDisponible;
        private DataGridViewTextBoxColumn colEstado;
        private Panel pnlResumen;
        private GroupBox grpResumen;
        private Label lblMostrandoT;
        private Label lblMostrando;
        private Label lblEnMenuT;
        private Label lblEnMenu;
        private Label lblAgotadosT;
        private Label lblAgotados;
        private Label lblPorAgotarseT;
        private Label lblPorAgotarse;
        private Panel pnlFicha;
        private GroupBox grpFicha;
        private Label lblFichaAyuda;
        private Label lblNombre;
        private Panel pnlNombre;
        private TextBox txtNombre;
        private Label lblCategoria;
        private ComboBox cboCategoria;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblPrecio;
        private NumericUpDown nudPrecio;
        private Label lblDisponible;
        private NumericUpDown nudDisponible;
        private Label lblMedida;
        private CheckBox chkActivo;
        private Label lblMensaje;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnDesactivar;
        private Button btnArmarCombo;
    }
}
