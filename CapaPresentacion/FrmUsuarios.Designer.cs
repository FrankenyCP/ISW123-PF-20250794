namespace CapaPresentacion
{
    partial class FrmUsuarios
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
            dgvUsuarios = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colUsuario = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            pnlResumen = new Panel();
            lblResumen = new Label();
            pnlFiltros = new Panel();
            chkInactivos = new CheckBox();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            pnlFicha = new Panel();
            lblFichaTitulo = new Label();
            lblFichaAyuda = new Label();
            lblNombre = new Label();
            pnlNombre = new Panel();
            txtNombre = new TextBox();
            lblUsuario = new Label();
            pnlUsuario = new Panel();
            txtUsuario = new TextBox();
            lblRol = new Label();
            cboRol = new ComboBox();
            lblContrasena = new Label();
            pnlContrasena = new Panel();
            txtContrasena = new TextBox();
            lblConfirmar = new Label();
            pnlConfirmar = new Panel();
            txtConfirmar = new TextBox();
            chkActivo = new CheckBox();
            lblMensaje = new Label();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnDesactivar = new Button();
            pnlLista.SuspendLayout();
            pnlTabla.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlFiltros.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlFicha.SuspendLayout();
            pnlNombre.SuspendLayout();
            pnlUsuario.SuspendLayout();
            pnlContrasena.SuspendLayout();
            pnlConfirmar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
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
            pnlTabla.Controls.Add(dgvUsuarios);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Location = new Point(0, 76);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Padding = new Padding(24, 0, 24, 0);
            pnlTabla.Size = new Size(740, 636);
            pnlTabla.TabIndex = 1;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AllowUserToResizeRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { colNombre, colUsuario, colRol, colEstado });
            dgvUsuarios.Dock = DockStyle.Fill;
            dgvUsuarios.Location = new Point(24, 0);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(692, 636);
            dgvUsuarios.TabIndex = 0;
            dgvUsuarios.SelectionChanged += dgvUsuarios_SelectionChanged;
            // 
            // colNombre
            // 
            colNombre.FillWeight = 40F;
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            colNombre.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colUsuario
            // 
            colUsuario.FillWeight = 22F;
            colUsuario.HeaderText = "Usuario";
            colUsuario.Name = "colUsuario";
            colUsuario.ReadOnly = true;
            colUsuario.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colRol
            // 
            colRol.FillWeight = 20F;
            colRol.HeaderText = "Rol";
            colRol.Name = "colRol";
            colRol.ReadOnly = true;
            colRol.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEstado
            // 
            colEstado.FillWeight = 18F;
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
            chkInactivos.Location = new Point(344, 26);
            chkInactivos.Name = "chkInactivos";
            chkInactivos.Size = new Size(170, 24);
            chkInactivos.TabIndex = 1;
            chkInactivos.Text = "Incluir desactivados";
            chkInactivos.UseVisualStyleBackColor = true;
            chkInactivos.CheckedChanged += Filtros_Cambiaron;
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
            txtBuscar.Size = new Size(282, 22);
            txtBuscar.TabIndex = 0;
            txtBuscar.PlaceholderText = "Buscar por nombre o usuario…";
            txtBuscar.TextChanged += Filtros_Cambiaron;
            txtBuscar.Enter += txtCampo_FocoCambio;
            txtBuscar.Leave += txtCampo_FocoCambio;
            // 
            // pnlFicha
            // 
            pnlFicha.Controls.Add(btnDesactivar);
            pnlFicha.Controls.Add(btnNuevo);
            pnlFicha.Controls.Add(btnGuardar);
            pnlFicha.Controls.Add(lblMensaje);
            pnlFicha.Controls.Add(chkActivo);
            pnlFicha.Controls.Add(pnlConfirmar);
            pnlFicha.Controls.Add(lblConfirmar);
            pnlFicha.Controls.Add(pnlContrasena);
            pnlFicha.Controls.Add(lblContrasena);
            pnlFicha.Controls.Add(cboRol);
            pnlFicha.Controls.Add(lblRol);
            pnlFicha.Controls.Add(pnlUsuario);
            pnlFicha.Controls.Add(lblUsuario);
            pnlFicha.Controls.Add(pnlNombre);
            pnlFicha.Controls.Add(lblNombre);
            pnlFicha.Controls.Add(lblFichaAyuda);
            pnlFicha.Controls.Add(lblFichaTitulo);
            pnlFicha.BackColor = Color.White;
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
            lblFichaTitulo.Text = "Nuevo usuario";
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
            lblNombre.Text = "Nombre completo";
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
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(334, 22);
            txtNombre.TabIndex = 0;
            txtNombre.MaxLength = 80;
            txtNombre.TextChanged += txtCampo_TextChanged;
            txtNombre.Enter += txtCampo_FocoCambio;
            txtNombre.Leave += txtCampo_FocoCambio;
            // 
            // lblUsuario
            // 
            lblUsuario.Font = new Font("Segoe UI Semibold", 9F);
            lblUsuario.ForeColor = Color.FromArgb(30, 28, 26);
            lblUsuario.Location = new Point(24, 182);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(352, 22);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Usuario (con el que entra al sistema)";
            // 
            // pnlUsuario
            // 
            pnlUsuario.BackColor = Color.White;
            pnlUsuario.Controls.Add(txtUsuario);
            pnlUsuario.Location = new Point(24, 206);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Padding = new Padding(9, 8, 9, 8);
            pnlUsuario.Size = new Size(352, 43);
            pnlUsuario.TabIndex = 5;
            pnlUsuario.Click += pnlCampo_Click;
            pnlUsuario.Paint += pnlCampo_Paint;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Dock = DockStyle.Fill;
            txtUsuario.Font = new Font("Segoe UI", 9.5F);
            txtUsuario.ForeColor = Color.FromArgb(30, 28, 26);
            txtUsuario.Location = new Point(9, 8);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(334, 22);
            txtUsuario.TabIndex = 0;
            txtUsuario.MaxLength = 30;
            txtUsuario.PlaceholderText = "Ej.: cajero2";
            txtUsuario.TextChanged += txtCampo_TextChanged;
            txtUsuario.Enter += txtCampo_FocoCambio;
            txtUsuario.Leave += txtCampo_FocoCambio;
            // 
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI Semibold", 9F);
            lblRol.ForeColor = Color.FromArgb(30, 28, 26);
            lblRol.Location = new Point(24, 264);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(352, 22);
            lblRol.TabIndex = 6;
            lblRol.Text = "Rol";
            // 
            // cboRol
            // 
            cboRol.Cursor = Cursors.Hand;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.FlatStyle = FlatStyle.Flat;
            cboRol.Font = new Font("Segoe UI", 9.5F);
            cboRol.ForeColor = Color.FromArgb(30, 28, 26);
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(24, 288);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(352, 29);
            cboRol.TabIndex = 7;
            // 
            // lblContrasena
            // 
            lblContrasena.Font = new Font("Segoe UI Semibold", 9F);
            lblContrasena.ForeColor = Color.FromArgb(30, 28, 26);
            lblContrasena.Location = new Point(24, 332);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(352, 22);
            lblContrasena.TabIndex = 8;
            lblContrasena.Text = "Contraseña";
            // 
            // pnlContrasena
            // 
            pnlContrasena.BackColor = Color.White;
            pnlContrasena.Controls.Add(txtContrasena);
            pnlContrasena.Location = new Point(24, 356);
            pnlContrasena.Name = "pnlContrasena";
            pnlContrasena.Padding = new Padding(9, 8, 9, 8);
            pnlContrasena.Size = new Size(352, 43);
            pnlContrasena.TabIndex = 9;
            pnlContrasena.Click += pnlCampo_Click;
            pnlContrasena.Paint += pnlCampo_Paint;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.White;
            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.Dock = DockStyle.Fill;
            txtContrasena.Font = new Font("Segoe UI", 9.5F);
            txtContrasena.ForeColor = Color.FromArgb(30, 28, 26);
            txtContrasena.Location = new Point(9, 8);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(334, 22);
            txtContrasena.TabIndex = 0;
            txtContrasena.MaxLength = 50;
            txtContrasena.UseSystemPasswordChar = true;
            txtContrasena.TextChanged += txtCampo_TextChanged;
            txtContrasena.Enter += txtCampo_FocoCambio;
            txtContrasena.Leave += txtCampo_FocoCambio;
            // 
            // lblConfirmar
            // 
            lblConfirmar.Font = new Font("Segoe UI Semibold", 9F);
            lblConfirmar.ForeColor = Color.FromArgb(30, 28, 26);
            lblConfirmar.Location = new Point(24, 414);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(352, 22);
            lblConfirmar.TabIndex = 10;
            lblConfirmar.Text = "Confirmar contraseña";
            // 
            // pnlConfirmar
            // 
            pnlConfirmar.BackColor = Color.White;
            pnlConfirmar.Controls.Add(txtConfirmar);
            pnlConfirmar.Location = new Point(24, 438);
            pnlConfirmar.Name = "pnlConfirmar";
            pnlConfirmar.Padding = new Padding(9, 8, 9, 8);
            pnlConfirmar.Size = new Size(352, 43);
            pnlConfirmar.TabIndex = 11;
            pnlConfirmar.Click += pnlCampo_Click;
            pnlConfirmar.Paint += pnlCampo_Paint;
            // 
            // txtConfirmar
            // 
            txtConfirmar.BackColor = Color.White;
            txtConfirmar.BorderStyle = BorderStyle.None;
            txtConfirmar.Dock = DockStyle.Fill;
            txtConfirmar.Font = new Font("Segoe UI", 9.5F);
            txtConfirmar.ForeColor = Color.FromArgb(30, 28, 26);
            txtConfirmar.Location = new Point(9, 8);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(334, 22);
            txtConfirmar.TabIndex = 0;
            txtConfirmar.MaxLength = 50;
            txtConfirmar.UseSystemPasswordChar = true;
            txtConfirmar.TextChanged += txtCampo_TextChanged;
            txtConfirmar.Enter += txtCampo_FocoCambio;
            txtConfirmar.Leave += txtCampo_FocoCambio;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Cursor = Cursors.Hand;
            chkActivo.Font = new Font("Segoe UI", 9F);
            chkActivo.ForeColor = Color.FromArgb(30, 28, 26);
            chkActivo.Location = new Point(24, 496);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(190, 24);
            chkActivo.TabIndex = 12;
            chkActivo.Text = "Puede entrar al sistema";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 9F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(24, 528);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(352, 44);
            lblMensaje.TabIndex = 13;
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
            btnGuardar.Location = new Point(24, 580);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(352, 45);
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
            btnNuevo.Font = new Font("Segoe UI", 9.5F);
            btnNuevo.ForeColor = Color.FromArgb(30, 28, 26);
            btnNuevo.Location = new Point(24, 635);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(171, 45);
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
            btnDesactivar.Font = new Font("Segoe UI", 9.5F);
            btnDesactivar.ForeColor = Color.FromArgb(184, 58, 58);
            btnDesactivar.Location = new Point(205, 635);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(171, 45);
            btnDesactivar.TabIndex = 16;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1140, 760);
            Controls.Add(pnlLista);
            Controls.Add(pnlFicha);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmUsuarios";
            Text = "Usuarios";
            Load += FrmUsuarios_Load;
            pnlLista.ResumeLayout(false);
            pnlTabla.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlFicha.ResumeLayout(false);
            pnlFicha.PerformLayout();
            pnlNombre.ResumeLayout(false);
            pnlNombre.PerformLayout();
            pnlUsuario.ResumeLayout(false);
            pnlUsuario.PerformLayout();
            pnlContrasena.ResumeLayout(false);
            pnlContrasena.PerformLayout();
            pnlConfirmar.ResumeLayout(false);
            pnlConfirmar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLista;
        private Panel pnlTabla;
        private DataGridView dgvUsuarios;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colUsuario;
        private DataGridViewTextBoxColumn colRol;
        private DataGridViewTextBoxColumn colEstado;
        private Panel pnlResumen;
        private Label lblResumen;
        private Panel pnlFiltros;
        private CheckBox chkInactivos;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private Panel pnlFicha;
        private Label lblFichaTitulo;
        private Label lblFichaAyuda;
        private Label lblNombre;
        private Panel pnlNombre;
        private TextBox txtNombre;
        private Label lblUsuario;
        private Panel pnlUsuario;
        private TextBox txtUsuario;
        private Label lblRol;
        private ComboBox cboRol;
        private Label lblContrasena;
        private Panel pnlContrasena;
        private TextBox txtContrasena;
        private Label lblConfirmar;
        private Panel pnlConfirmar;
        private TextBox txtConfirmar;
        private CheckBox chkActivo;
        private Label lblMensaje;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnDesactivar;
    }
}
