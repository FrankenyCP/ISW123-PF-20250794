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
            pnlFiltros = new Panel();
            grpFiltros = new GroupBox();
            lblBuscarT = new Label();
            pnlBuscar = new Panel();
            txtBuscar = new TextBox();
            chkInactivos = new CheckBox();
            grpLista = new GroupBox();
            dgvUsuarios = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colUsuario = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            pnlResumen = new Panel();
            grpResumen = new GroupBox();
            lblActivosT = new Label();
            lblActivos = new Label();
            lblAdminsT = new Label();
            lblAdmins = new Label();
            lblDesactivadosT = new Label();
            lblDesactivados = new Label();
            pnlFicha = new Panel();
            grpFicha = new GroupBox();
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
            pnlFiltros.SuspendLayout();
            grpFiltros.SuspendLayout();
            pnlBuscar.SuspendLayout();
            grpLista.SuspendLayout();
            pnlResumen.SuspendLayout();
            grpResumen.SuspendLayout();
            pnlFicha.SuspendLayout();
            grpFicha.SuspendLayout();
            pnlNombre.SuspendLayout();
            pnlUsuario.SuspendLayout();
            pnlContrasena.SuspendLayout();
            pnlConfirmar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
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
            pnlBuscar.Size = new Size(260, 32);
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
            txtBuscar.PlaceholderText = "Nombre o usuario…";
            txtBuscar.Size = new Size(244, 20);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += Filtros_Cambiaron;
            txtBuscar.Enter += txtCampo_FocoCambio;
            txtBuscar.Leave += txtCampo_FocoCambio;
            // 
            // chkInactivos
            // 
            chkInactivos.AutoSize = true;
            chkInactivos.Cursor = Cursors.Hand;
            chkInactivos.Font = new Font("Segoe UI", 9F);
            chkInactivos.ForeColor = Color.FromArgb(30, 28, 26);
            chkInactivos.Location = new Point(348, 28);
            chkInactivos.Name = "chkInactivos";
            chkInactivos.Size = new Size(170, 24);
            chkInactivos.TabIndex = 1;
            chkInactivos.Text = "Incluir desactivados";
            chkInactivos.UseVisualStyleBackColor = true;
            chkInactivos.CheckedChanged += Filtros_Cambiaron;
            // 
            // grpLista
            // 
            grpLista.Controls.Add(dgvUsuarios);
            grpLista.Dock = DockStyle.Fill;
            grpLista.Location = new Point(0, 70);
            grpLista.Padding = new Padding(8, 6, 8, 8);
            grpLista.Size = new Size(728, 600);
            grpLista.TabIndex = 1;
            grpLista.Font = new Font("Segoe UI Semibold", 9.75F);
            grpLista.ForeColor = Color.FromArgb(30, 28, 26);
            grpLista.Name = "grpLista";
            grpLista.TabStop = false;
            grpLista.Text = "Usuarios";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AllowUserToResizeRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { colNombre, colUsuario, colRol, colEstado });
            dgvUsuarios.Dock = DockStyle.Fill;
            dgvUsuarios.Font = new Font("Segoe UI", 9F);
            dgvUsuarios.Location = new Point(8, 28);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(712, 564);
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
            pnlResumen.Controls.Add(grpResumen);
            pnlResumen.Dock = DockStyle.Bottom;
            pnlResumen.Location = new Point(0, 670);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(728, 70);
            pnlResumen.TabIndex = 2;
            // 
            // grpResumen
            // 
            grpResumen.Controls.Add(lblActivosT);
            grpResumen.Controls.Add(lblActivos);
            grpResumen.Controls.Add(lblAdminsT);
            grpResumen.Controls.Add(lblAdmins);
            grpResumen.Controls.Add(lblDesactivadosT);
            grpResumen.Controls.Add(lblDesactivados);
            grpResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpResumen.Location = new Point(0, 6);
            grpResumen.Size = new Size(728, 64);
            grpResumen.TabIndex = 0;
            grpResumen.Font = new Font("Segoe UI Semibold", 9.75F);
            grpResumen.ForeColor = Color.FromArgb(30, 28, 26);
            grpResumen.Name = "grpResumen";
            grpResumen.TabStop = false;
            grpResumen.Text = "Resumen";
            // 
            // lblActivosT
            // 
            lblActivosT.Font = new Font("Segoe UI", 9F);
            lblActivosT.ForeColor = Color.FromArgb(30, 28, 26);
            lblActivosT.Location = new Point(12, 27);
            lblActivosT.Name = "lblActivosT";
            lblActivosT.Size = new Size(76, 26);
            lblActivosT.TabIndex = 0;
            lblActivosT.Text = "Activos:";
            lblActivosT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblActivos
            // 
            lblActivos.BackColor = Color.White;
            lblActivos.Padding = new Padding(0, 0, 6, 0);
            lblActivos.Paint += lblValor_Paint;
            lblActivos.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblActivos.ForeColor = Color.FromArgb(30, 28, 26);
            lblActivos.Location = new Point(90, 24);
            lblActivos.Name = "lblActivos";
            lblActivos.Size = new Size(56, 30);
            lblActivos.TabIndex = 0;
            lblActivos.Text = "0";
            lblActivos.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAdminsT
            // 
            lblAdminsT.Font = new Font("Segoe UI", 9F);
            lblAdminsT.ForeColor = Color.FromArgb(30, 28, 26);
            lblAdminsT.Location = new Point(166, 27);
            lblAdminsT.Name = "lblAdminsT";
            lblAdminsT.Size = new Size(128, 26);
            lblAdminsT.TabIndex = 0;
            lblAdminsT.Text = "Administradores:";
            lblAdminsT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAdmins
            // 
            lblAdmins.BackColor = Color.White;
            lblAdmins.Padding = new Padding(0, 0, 6, 0);
            lblAdmins.Paint += lblValor_Paint;
            lblAdmins.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblAdmins.ForeColor = Color.FromArgb(30, 28, 26);
            lblAdmins.Location = new Point(296, 24);
            lblAdmins.Name = "lblAdmins";
            lblAdmins.Size = new Size(56, 30);
            lblAdmins.TabIndex = 0;
            lblAdmins.Text = "0";
            lblAdmins.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDesactivadosT
            // 
            lblDesactivadosT.Font = new Font("Segoe UI", 9F);
            lblDesactivadosT.ForeColor = Color.FromArgb(30, 28, 26);
            lblDesactivadosT.Location = new Point(372, 27);
            lblDesactivadosT.Name = "lblDesactivadosT";
            lblDesactivadosT.Size = new Size(110, 26);
            lblDesactivadosT.TabIndex = 0;
            lblDesactivadosT.Text = "Desactivados:";
            lblDesactivadosT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDesactivados
            // 
            lblDesactivados.BackColor = Color.White;
            lblDesactivados.Padding = new Padding(0, 0, 6, 0);
            lblDesactivados.Paint += lblValor_Paint;
            lblDesactivados.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblDesactivados.ForeColor = Color.FromArgb(30, 28, 26);
            lblDesactivados.Location = new Point(484, 24);
            lblDesactivados.Name = "lblDesactivados";
            lblDesactivados.Size = new Size(56, 30);
            lblDesactivados.TabIndex = 0;
            lblDesactivados.Text = "0";
            lblDesactivados.TextAlign = ContentAlignment.MiddleRight;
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
            grpFicha.Controls.Add(lblUsuario);
            grpFicha.Controls.Add(pnlUsuario);
            grpFicha.Controls.Add(lblRol);
            grpFicha.Controls.Add(cboRol);
            grpFicha.Controls.Add(lblContrasena);
            grpFicha.Controls.Add(pnlContrasena);
            grpFicha.Controls.Add(lblConfirmar);
            grpFicha.Controls.Add(pnlConfirmar);
            grpFicha.Controls.Add(chkActivo);
            grpFicha.Controls.Add(lblMensaje);
            grpFicha.Controls.Add(btnGuardar);
            grpFicha.Controls.Add(btnNuevo);
            grpFicha.Controls.Add(btnDesactivar);
            grpFicha.Dock = DockStyle.Fill;
            grpFicha.Location = new Point(0, 0);
            grpFicha.Size = new Size(380, 740);
            grpFicha.TabIndex = 0;
            grpFicha.Font = new Font("Segoe UI Semibold", 9.75F);
            grpFicha.ForeColor = Color.FromArgb(30, 28, 26);
            grpFicha.Name = "grpFicha";
            grpFicha.TabStop = false;
            grpFicha.Text = "Nuevo usuario";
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
            lblNombre.Text = "Nombre completo:";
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
            txtNombre.MaxLength = 80;
            txtNombre.TextChanged += txtCampo_TextChanged;
            txtNombre.KeyPress += txtSoloLetras_KeyPress;
            txtNombre.Enter += txtCampo_FocoCambio;
            txtNombre.Leave += txtCampo_FocoCambio;
            // 
            // lblUsuario
            // 
            lblUsuario.Font = new Font("Segoe UI", 9F);
            lblUsuario.ForeColor = Color.FromArgb(30, 28, 26);
            lblUsuario.Location = new Point(12, 124);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(356, 22);
            lblUsuario.TabIndex = 3;
            lblUsuario.Text = "Usuario (con el que entra al sistema):";
            lblUsuario.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlUsuario
            // 
            pnlUsuario.BackColor = Color.White;
            pnlUsuario.Controls.Add(txtUsuario);
            pnlUsuario.Location = new Point(12, 146);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Padding = new Padding(8, 6, 8, 4);
            pnlUsuario.Size = new Size(356, 32);
            pnlUsuario.TabIndex = 4;
            pnlUsuario.Click += pnlCampo_Click;
            pnlUsuario.Paint += pnlCampo_Paint;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Dock = DockStyle.Fill;
            txtUsuario.Font = new Font("Segoe UI", 9F);
            txtUsuario.ForeColor = Color.FromArgb(30, 28, 26);
            txtUsuario.Location = new Point(8, 6);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Ej.: cajero2";
            txtUsuario.Size = new Size(340, 20);
            txtUsuario.TabIndex = 0;
            txtUsuario.Font = new Font("Consolas", 10F);
            txtUsuario.MaxLength = 30;
            txtUsuario.TextChanged += txtCampo_TextChanged;
            txtUsuario.Enter += txtCampo_FocoCambio;
            txtUsuario.Leave += txtCampo_FocoCambio;
            // 
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI", 9F);
            lblRol.ForeColor = Color.FromArgb(30, 28, 26);
            lblRol.Location = new Point(12, 186);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(356, 22);
            lblRol.TabIndex = 5;
            lblRol.Text = "Rol:";
            lblRol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboRol
            // 
            cboRol.Cursor = Cursors.Hand;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.Font = new Font("Segoe UI", 9F);
            cboRol.ForeColor = Color.FromArgb(30, 28, 26);
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(12, 208);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(356, 28);
            cboRol.TabIndex = 6;
            // 
            // lblContrasena
            // 
            lblContrasena.Font = new Font("Segoe UI", 9F);
            lblContrasena.ForeColor = Color.FromArgb(30, 28, 26);
            lblContrasena.Location = new Point(12, 246);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(356, 22);
            lblContrasena.TabIndex = 7;
            lblContrasena.Text = "Contraseña:";
            lblContrasena.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContrasena
            // 
            pnlContrasena.BackColor = Color.White;
            pnlContrasena.Controls.Add(txtContrasena);
            pnlContrasena.Location = new Point(12, 268);
            pnlContrasena.Name = "pnlContrasena";
            pnlContrasena.Padding = new Padding(8, 6, 8, 4);
            pnlContrasena.Size = new Size(356, 32);
            pnlContrasena.TabIndex = 8;
            pnlContrasena.Click += pnlCampo_Click;
            pnlContrasena.Paint += pnlCampo_Paint;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.White;
            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.Dock = DockStyle.Fill;
            txtContrasena.Font = new Font("Segoe UI", 9F);
            txtContrasena.ForeColor = Color.FromArgb(30, 28, 26);
            txtContrasena.Location = new Point(8, 6);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(340, 20);
            txtContrasena.TabIndex = 0;
            txtContrasena.MaxLength = 50;
            txtContrasena.UseSystemPasswordChar = true;
            txtContrasena.TextChanged += txtCampo_TextChanged;
            txtContrasena.Enter += txtCampo_FocoCambio;
            txtContrasena.Leave += txtCampo_FocoCambio;
            // 
            // lblConfirmar
            // 
            lblConfirmar.Font = new Font("Segoe UI", 9F);
            lblConfirmar.ForeColor = Color.FromArgb(30, 28, 26);
            lblConfirmar.Location = new Point(12, 308);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(356, 22);
            lblConfirmar.TabIndex = 9;
            lblConfirmar.Text = "Confirmar contraseña:";
            lblConfirmar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlConfirmar
            // 
            pnlConfirmar.BackColor = Color.White;
            pnlConfirmar.Controls.Add(txtConfirmar);
            pnlConfirmar.Location = new Point(12, 330);
            pnlConfirmar.Name = "pnlConfirmar";
            pnlConfirmar.Padding = new Padding(8, 6, 8, 4);
            pnlConfirmar.Size = new Size(356, 32);
            pnlConfirmar.TabIndex = 10;
            pnlConfirmar.Click += pnlCampo_Click;
            pnlConfirmar.Paint += pnlCampo_Paint;
            // 
            // txtConfirmar
            // 
            txtConfirmar.BackColor = Color.White;
            txtConfirmar.BorderStyle = BorderStyle.None;
            txtConfirmar.Dock = DockStyle.Fill;
            txtConfirmar.Font = new Font("Segoe UI", 9F);
            txtConfirmar.ForeColor = Color.FromArgb(30, 28, 26);
            txtConfirmar.Location = new Point(8, 6);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(340, 20);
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
            chkActivo.Location = new Point(12, 372);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(170, 24);
            chkActivo.TabIndex = 11;
            chkActivo.Text = "Puede entrar al sistema";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 8.5F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(12, 400);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(356, 42);
            lblMensaje.TabIndex = 12;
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
            btnGuardar.Location = new Point(12, 446);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(356, 40);
            btnGuardar.TabIndex = 13;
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
            btnNuevo.Location = new Point(12, 492);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(174, 36);
            btnNuevo.TabIndex = 14;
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
            btnDesactivar.Location = new Point(194, 492);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(174, 36);
            btnDesactivar.TabIndex = 15;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1140, 760);
            Controls.Add(pnlLista);
            Controls.Add(pnlFicha);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmUsuarios";
            Padding = new Padding(12, 10, 12, 10);
            Text = "Usuarios";
            Load += FrmUsuarios_Load;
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
        private Panel pnlFiltros;
        private GroupBox grpFiltros;
        private Label lblBuscarT;
        private Panel pnlBuscar;
        private TextBox txtBuscar;
        private CheckBox chkInactivos;
        private GroupBox grpLista;
        private DataGridView dgvUsuarios;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colUsuario;
        private DataGridViewTextBoxColumn colRol;
        private DataGridViewTextBoxColumn colEstado;
        private Panel pnlResumen;
        private GroupBox grpResumen;
        private Label lblActivosT;
        private Label lblActivos;
        private Label lblAdminsT;
        private Label lblAdmins;
        private Label lblDesactivadosT;
        private Label lblDesactivados;
        private Panel pnlFicha;
        private GroupBox grpFicha;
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
