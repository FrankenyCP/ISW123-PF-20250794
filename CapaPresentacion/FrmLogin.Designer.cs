namespace CapaPresentacion
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            pnlEncabezado = new Panel();
            lblSistema = new Label();
            lblInstruccion = new Label();
            grpAcceso = new GroupBox();
            lblUsuario = new Label();
            pnlUsuario = new Panel();
            txtUsuario = new TextBox();
            lblContrasena = new Label();
            pnlContrasena = new Panel();
            txtContrasena = new TextBox();
            lblMensaje = new Label();
            btnCancelar = new Button();
            btnIniciar = new Button();
            pnlDivisor = new Panel();
            picLogo = new PictureBox();
            lblUniversidad = new Label();
            lblCurso = new Label();
            ssEstado = new StatusStrip();
            tslTerminal = new ToolStripStatusLabel();
            tslUsuario = new ToolStripStatusLabel();
            tslConexion = new ToolStripStatusLabel();
            tslVersion = new ToolStripStatusLabel();
            pnlEncabezado.SuspendLayout();
            grpAcceso.SuspendLayout();
            pnlUsuario.SuspendLayout();
            pnlContrasena.SuspendLayout();
            ssEstado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Gray;
            pnlEncabezado.Controls.Add(lblSistema);
            pnlEncabezado.Controls.Add(lblInstruccion);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(760, 72);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSistema
            // 
            lblSistema.Font = new Font("Segoe UI Semibold", 14F);
            lblSistema.ForeColor = Color.FromArgb(244, 242, 237);
            lblSistema.Location = new Point(22, 8);
            lblSistema.Name = "lblSistema";
            lblSistema.Size = new Size(500, 32);
            lblSistema.TabIndex = 0;
            lblSistema.Text = "Cafetería Universitaria";
            lblSistema.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInstruccion
            // 
            lblInstruccion.Font = new Font("Segoe UI", 9F);
            lblInstruccion.ForeColor = Color.FromArgb(232, 228, 220);
            lblInstruccion.Location = new Point(24, 40);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(500, 22);
            lblInstruccion.TabIndex = 1;
            lblInstruccion.Text = "Inicie sesión para abrir la caja";
            lblInstruccion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpAcceso
            // 
            grpAcceso.Controls.Add(lblUsuario);
            grpAcceso.Controls.Add(pnlUsuario);
            grpAcceso.Controls.Add(lblContrasena);
            grpAcceso.Controls.Add(pnlContrasena);
            grpAcceso.Controls.Add(lblMensaje);
            grpAcceso.Location = new Point(24, 92);
            grpAcceso.Size = new Size(344, 224);
            grpAcceso.TabIndex = 1;
            grpAcceso.Font = new Font("Segoe UI Semibold", 9.75F);
            grpAcceso.ForeColor = Color.FromArgb(30, 28, 26);
            grpAcceso.Name = "grpAcceso";
            grpAcceso.TabStop = false;
            grpAcceso.Text = "Acceso al sistema";
            // 
            // lblUsuario
            // 
            lblUsuario.Font = new Font("Segoe UI", 9.5F);
            lblUsuario.ForeColor = Color.FromArgb(30, 28, 26);
            lblUsuario.Location = new Point(16, 26);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(312, 24);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario:";
            lblUsuario.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlUsuario
            // 
            pnlUsuario.BackColor = Color.White;
            pnlUsuario.Controls.Add(txtUsuario);
            pnlUsuario.Location = new Point(16, 52);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Padding = new Padding(8, 6, 8, 4);
            pnlUsuario.Size = new Size(312, 34);
            pnlUsuario.TabIndex = 0;
            pnlUsuario.Click += pnlCampo_Click;
            pnlUsuario.Paint += pnlCampo_Paint;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Dock = DockStyle.Fill;
            txtUsuario.Font = new Font("Segoe UI", 10F);
            txtUsuario.ForeColor = Color.FromArgb(30, 28, 26);
            txtUsuario.Location = new Point(8, 6);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(296, 20);
            txtUsuario.TabIndex = 0;
            txtUsuario.MaxLength = 30;
            txtUsuario.TextChanged += txtCampo_TextChanged;
            txtUsuario.Enter += txtCampo_FocoCambio;
            txtUsuario.Leave += txtCampo_FocoCambio;
            // 
            // lblContrasena
            // 
            lblContrasena.Font = new Font("Segoe UI", 9.5F);
            lblContrasena.ForeColor = Color.FromArgb(30, 28, 26);
            lblContrasena.Location = new Point(16, 94);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(312, 24);
            lblContrasena.TabIndex = 1;
            lblContrasena.Text = "Contraseña:";
            lblContrasena.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContrasena
            // 
            pnlContrasena.BackColor = Color.White;
            pnlContrasena.Controls.Add(txtContrasena);
            pnlContrasena.Location = new Point(16, 120);
            pnlContrasena.Name = "pnlContrasena";
            pnlContrasena.Padding = new Padding(8, 6, 8, 4);
            pnlContrasena.Size = new Size(312, 34);
            pnlContrasena.TabIndex = 1;
            pnlContrasena.Click += pnlCampo_Click;
            pnlContrasena.Paint += pnlCampo_Paint;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.White;
            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.Dock = DockStyle.Fill;
            txtContrasena.Font = new Font("Segoe UI", 10F);
            txtContrasena.ForeColor = Color.FromArgb(30, 28, 26);
            txtContrasena.Location = new Point(8, 6);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(296, 20);
            txtContrasena.TabIndex = 0;
            txtContrasena.MaxLength = 50;
            txtContrasena.UseSystemPasswordChar = true;
            txtContrasena.TextChanged += txtCampo_TextChanged;
            txtContrasena.Enter += txtCampo_FocoCambio;
            txtContrasena.Leave += txtCampo_FocoCambio;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI Semibold", 9F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(16, 162);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(312, 48);
            lblMensaje.TabIndex = 2;
            lblMensaje.Text = "";
            lblMensaje.TextAlign = ContentAlignment.TopLeft;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(230, 226, 218);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnCancelar.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F);
            btnCancelar.ForeColor = Color.FromArgb(30, 28, 26);
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(24, 332);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(164, 40);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.DarkGreen;
            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnIniciar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Font = new Font("Segoe UI Semibold", 9.5F);
            btnIniciar.ForeColor = Color.White;
            btnIniciar.Location = new Point(204, 332);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(164, 40);
            btnIniciar.TabIndex = 2;
            btnIniciar.Text = "Iniciar sesión";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // pnlDivisor
            // 
            pnlDivisor.BackColor = Color.FromArgb(214, 209, 199);
            pnlDivisor.Location = new Point(392, 100);
            pnlDivisor.Name = "pnlDivisor";
            pnlDivisor.Size = new Size(1, 272);
            pnlDivisor.TabIndex = 10;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(483, 96);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(170, 170);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 9;
            picLogo.TabStop = false;
            // 
            // lblUniversidad
            // 
            lblUniversidad.Font = new Font("Segoe UI Semibold", 11F);
            lblUniversidad.ForeColor = Color.FromArgb(30, 28, 26);
            lblUniversidad.Location = new Point(400, 280);
            lblUniversidad.Name = "lblUniversidad";
            lblUniversidad.Size = new Size(336, 26);
            lblUniversidad.TabIndex = 11;
            lblUniversidad.Text = "Universidad Central del Este";
            lblUniversidad.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCurso
            // 
            lblCurso.Font = new Font("Segoe UI", 9F);
            lblCurso.ForeColor = Color.FromArgb(120, 114, 106);
            lblCurso.Location = new Point(400, 306);
            lblCurso.Name = "lblCurso";
            lblCurso.Size = new Size(336, 22);
            lblCurso.TabIndex = 12;
            lblCurso.Text = "Sistema de caja de la cafetería";
            lblCurso.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ssEstado
            // 
            ssEstado.BackColor = Color.FromArgb(226, 221, 213);
            ssEstado.Font = new Font("Segoe UI", 9F);
            ssEstado.ImageScalingSize = new Size(20, 20);
            ssEstado.Items.AddRange(new ToolStripItem[] { tslTerminal, tslUsuario, tslConexion, tslVersion });
            ssEstado.Location = new Point(0, 402);
            ssEstado.Name = "ssEstado";
            ssEstado.Padding = new Padding(1, 0, 16, 0);
            ssEstado.Size = new Size(760, 30);
            ssEstado.SizingGrip = false;
            ssEstado.TabIndex = 8;
            ssEstado.Paint += ssEstado_Paint;
            // 
            // tslTerminal
            // 
            tslTerminal.ForeColor = Color.FromArgb(30, 28, 26);
            tslTerminal.Name = "tslTerminal";
            tslTerminal.Size = new Size(130, 24);
            tslTerminal.Text = "Terminal: CAJA-01";
            // 
            // tslUsuario
            // 
            tslUsuario.BorderSides = ToolStripStatusLabelBorderSides.Left;
            tslUsuario.BorderStyle = Border3DStyle.Etched;
            tslUsuario.ForeColor = Color.FromArgb(30, 28, 26);
            tslUsuario.Name = "tslUsuario";
            tslUsuario.Size = new Size(85, 24);
            tslUsuario.Text = "Usuario: —";
            // 
            // tslConexion
            // 
            tslConexion.BorderSides = ToolStripStatusLabelBorderSides.Left;
            tslConexion.BorderStyle = Border3DStyle.Etched;
            tslConexion.ForeColor = Color.FromArgb(61, 122, 82);
            tslConexion.Name = "tslConexion";
            tslConexion.Size = new Size(493, 24);
            tslConexion.Spring = true;
            tslConexion.Text = "SQL Server: Conectado";
            tslConexion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tslVersion
            // 
            tslVersion.ForeColor = Color.FromArgb(94, 90, 84);
            tslVersion.Name = "tslVersion";
            tslVersion.Size = new Size(35, 24);
            tslVersion.Text = "v1.0";
            // 
            // FrmLogin
            // 
            AcceptButton = btnIniciar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            CancelButton = btnCancelar;
            ClientSize = new Size(760, 432);
            Controls.Add(grpAcceso);
            Controls.Add(btnCancelar);
            Controls.Add(btnIniciar);
            Controls.Add(pnlDivisor);
            Controls.Add(picLogo);
            Controls.Add(lblUniversidad);
            Controls.Add(lblCurso);
            Controls.Add(ssEstado);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cafetería Universitaria — Iniciar sesión";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpAcceso.ResumeLayout(false);
            grpAcceso.PerformLayout();
            pnlUsuario.ResumeLayout(false);
            pnlUsuario.PerformLayout();
            pnlContrasena.ResumeLayout(false);
            pnlContrasena.PerformLayout();
            ssEstado.ResumeLayout(false);
            ssEstado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSistema;
        private Label lblInstruccion;
        private GroupBox grpAcceso;
        private Label lblUsuario;
        private Panel pnlUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private Panel pnlContrasena;
        private TextBox txtContrasena;
        private Label lblMensaje;
        private Button btnCancelar;
        private Button btnIniciar;
        private Panel pnlDivisor;
        private PictureBox picLogo;
        private Label lblUniversidad;
        private Label lblCurso;
        private StatusStrip ssEstado;
        private ToolStripStatusLabel tslTerminal;
        private ToolStripStatusLabel tslUsuario;
        private ToolStripStatusLabel tslConexion;
        private ToolStripStatusLabel tslVersion;
    }
}
