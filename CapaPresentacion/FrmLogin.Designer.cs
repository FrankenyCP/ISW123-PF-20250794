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
            lblInstruccion = new Label();
            lblSistema = new Label();
            lblUsuario = new Label();
            pnlUsuario = new Panel();
            txtUsuario = new TextBox();
            lblContrasena = new Label();
            pnlContrasena = new Panel();
            txtContrasena = new TextBox();
            lblMensaje = new Label();
            btnIniciar = new Button();
            btnCancelar = new Button();
            ssEstado = new StatusStrip();
            tslTerminal = new ToolStripStatusLabel();
            tslUsuario = new ToolStripStatusLabel();
            tslConexion = new ToolStripStatusLabel();
            tslVersion = new ToolStripStatusLabel();
            picLogo = new PictureBox();
            pnlDivisor = new Panel();
            pnlEncabezado.SuspendLayout();
            pnlUsuario.SuspendLayout();
            pnlContrasena.SuspendLayout();
            ssEstado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Gray;
            pnlEncabezado.Controls.Add(lblInstruccion);
            pnlEncabezado.Controls.Add(lblSistema);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Margin = new Padding(3, 4, 3, 4);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(864, 77);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblInstruccion
            // 
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 9F);
            lblInstruccion.ForeColor = Color.FromArgb(201, 191, 178);
            lblInstruccion.Location = new Point(310, 46);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(205, 20);
            lblInstruccion.TabIndex = 1;
            lblInstruccion.Text = "Inicie sesión para abrir la caja";
            // 
            // lblSistema
            // 
            lblSistema.AutoSize = true;
            lblSistema.Font = new Font("Segoe UI Semibold", 12F);
            lblSistema.ForeColor = Color.FromArgb(244, 242, 237);
            lblSistema.Location = new Point(305, 9);
            lblSistema.Name = "lblSistema";
            lblSistema.Size = new Size(210, 28);
            lblSistema.TabIndex = 0;
            lblSistema.Text = "Cafetería Universitaria";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI Semibold", 9.5F);
            lblUsuario.ForeColor = Color.FromArgb(30, 28, 26);
            lblUsuario.Location = new Point(21, 96);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(69, 21);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario:";
            // 
            // pnlUsuario
            // 
            pnlUsuario.BackColor = Color.White;
            pnlUsuario.Controls.Add(txtUsuario);
            pnlUsuario.Location = new Point(23, 123);
            pnlUsuario.Margin = new Padding(3, 4, 3, 4);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Padding = new Padding(9, 8, 9, 8);
            pnlUsuario.Size = new Size(323, 43);
            pnlUsuario.TabIndex = 2;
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
            txtUsuario.Margin = new Padding(3, 4, 3, 4);
            txtUsuario.MaxLength = 30;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(305, 22);
            txtUsuario.TabIndex = 0;
            txtUsuario.TextChanged += txtCampo_TextChanged;
            txtUsuario.Enter += txtCampo_FocoCambio;
            txtUsuario.Leave += txtCampo_FocoCambio;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Font = new Font("Segoe UI Semibold", 9.5F);
            lblContrasena.ForeColor = Color.FromArgb(30, 28, 26);
            lblContrasena.Location = new Point(21, 176);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(96, 21);
            lblContrasena.TabIndex = 3;
            lblContrasena.Text = "Contraseña:";
            // 
            // pnlContrasena
            // 
            pnlContrasena.BackColor = Color.White;
            pnlContrasena.Controls.Add(txtContrasena);
            pnlContrasena.Location = new Point(23, 203);
            pnlContrasena.Margin = new Padding(3, 4, 3, 4);
            pnlContrasena.Name = "pnlContrasena";
            pnlContrasena.Padding = new Padding(9, 8, 9, 8);
            pnlContrasena.Size = new Size(323, 43);
            pnlContrasena.TabIndex = 4;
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
            txtContrasena.Margin = new Padding(3, 4, 3, 4);
            txtContrasena.MaxLength = 50;
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(305, 22);
            txtContrasena.TabIndex = 0;
            txtContrasena.UseSystemPasswordChar = true;
            txtContrasena.TextChanged += txtCampo_TextChanged;
            txtContrasena.Enter += txtCampo_FocoCambio;
            txtContrasena.Leave += txtCampo_FocoCambio;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI Semibold", 9F);
            lblMensaje.ForeColor = Color.FromArgb(184, 58, 58);
            lblMensaje.Location = new Point(21, 253);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(437, 24);
            lblMensaje.TabIndex = 5;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.DarkGreen;
            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.FlatAppearance.MouseDownBackColor = Color.FromArgb(156, 68, 36);
            btnIniciar.FlatAppearance.MouseOverBackColor = Color.FromArgb(178, 78, 42);
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Font = new Font("Segoe UI Semibold", 9.5F);
            btnIniciar.ForeColor = Color.White;
            btnIniciar.Location = new Point(175, 312);
            btnIniciar.Margin = new Padding(3, 4, 3, 4);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(131, 45);
            btnIniciar.TabIndex = 6;
            btnIniciar.Text = "Iniciar sesión";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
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
            btnCancelar.Location = new Point(21, 312);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(131, 45);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // ssEstado
            // 
            ssEstado.BackColor = Color.FromArgb(226, 221, 213);
            ssEstado.Font = new Font("Segoe UI", 9F);
            ssEstado.ImageScalingSize = new Size(20, 20);
            ssEstado.Items.AddRange(new ToolStripItem[] { tslTerminal, tslUsuario, tslConexion, tslVersion });
            ssEstado.Location = new Point(0, 477);
            ssEstado.Name = "ssEstado";
            ssEstado.Padding = new Padding(1, 0, 16, 0);
            ssEstado.Size = new Size(864, 30);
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
            tslConexion.Size = new Size(597, 24);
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
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(497, 147);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(260, 260);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 9;
            picLogo.TabStop = false;
            // 
            // pnlDivisor
            // 
            pnlDivisor.BackColor = Color.FromArgb(214, 209, 199);
            pnlDivisor.Location = new Point(390, 105);
            pnlDivisor.Margin = new Padding(3, 4, 3, 4);
            pnlDivisor.Name = "pnlDivisor";
            pnlDivisor.Size = new Size(1, 345);
            pnlDivisor.TabIndex = 10;
            // 
            // FrmLogin
            // 
            AcceptButton = btnIniciar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(864, 507);
            Controls.Add(pnlDivisor);
            Controls.Add(picLogo);
            Controls.Add(ssEstado);
            Controls.Add(btnCancelar);
            Controls.Add(btnIniciar);
            Controls.Add(lblMensaje);
            Controls.Add(pnlContrasena);
            Controls.Add(lblContrasena);
            Controls.Add(pnlUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FrmLogin";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cafetería Universitaria — Iniciar sesión";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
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
        private Label lblInstruccion;
        private Label lblSistema;
        private Label lblUsuario;
        private Panel pnlUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private Panel pnlContrasena;
        private TextBox txtContrasena;
        private Label lblMensaje;
        private Button btnIniciar;
        private Button btnCancelar;
        private StatusStrip ssEstado;
        private ToolStripStatusLabel tslTerminal;
        private ToolStripStatusLabel tslUsuario;
        private ToolStripStatusLabel tslConexion;
        private ToolStripStatusLabel tslVersion;
        private PictureBox picLogo;
        private Panel pnlDivisor;
    }
}
