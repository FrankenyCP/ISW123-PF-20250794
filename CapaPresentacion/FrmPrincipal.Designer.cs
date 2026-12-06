namespace CapaPresentacion
{
    partial class FrmPrincipal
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            pnlMenu = new Panel();
            btnCierre = new Button();
            btnUsuarios = new Button();
            btnProductos = new Button();
            btnPedidos = new Button();
            btnCaja = new Button();
            pnlMarca = new Panel();
            lblMarca = new Label();
            picLogo = new PictureBox();
            btnCerrarTurno = new Button();
            btnCambiarCajero = new Button();
            btnSalir = new Button();
            pnlContenido = new Panel();
            pnlArea = new Panel();
            lblPendiente = new Label();
            pnlTitulo = new Panel();
            lblFecha = new Label();
            lblSeccion = new Label();
            ssEstado = new StatusStrip();
            tslTerminal = new ToolStripStatusLabel();
            tslUsuario = new ToolStripStatusLabel();
            tslConexion = new ToolStripStatusLabel();
            tslReloj = new ToolStripStatusLabel();
            tmrReloj = new System.Windows.Forms.Timer(components);
            pnlMenu.SuspendLayout();
            pnlMarca.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlContenido.SuspendLayout();
            pnlArea.SuspendLayout();
            pnlTitulo.SuspendLayout();
            ssEstado.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.Gray;
            pnlMenu.Controls.Add(btnCierre);
            pnlMenu.Controls.Add(btnUsuarios);
            pnlMenu.Controls.Add(btnProductos);
            pnlMenu.Controls.Add(btnPedidos);
            pnlMenu.Controls.Add(btnCaja);
            pnlMenu.Controls.Add(pnlMarca);
            pnlMenu.Controls.Add(btnCerrarTurno);
            pnlMenu.Controls.Add(btnCambiarCajero);
            pnlMenu.Controls.Add(btnSalir);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(260, 830);
            pnlMenu.TabIndex = 1;

            // 
            // btnCierre
            // 
            btnCierre.BackColor = Color.Gray;
            btnCierre.Cursor = Cursors.Hand;
            btnCierre.Dock = DockStyle.Top;
            btnCierre.FlatAppearance.BorderSize = 0;
            btnCierre.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnCierre.FlatStyle = FlatStyle.Flat;
            btnCierre.Font = new Font("Segoe UI Semibold", 10F);
            btnCierre.ForeColor = Color.White;
            btnCierre.Location = new Point(0, 340);
            btnCierre.Name = "btnCierre";
            btnCierre.Padding = new Padding(20, 0, 0, 0);
            btnCierre.Size = new Size(260, 50);
            btnCierre.TabIndex = 5;
            btnCierre.Text = "Cierre del día";
            btnCierre.TextAlign = ContentAlignment.MiddleLeft;
            btnCierre.UseVisualStyleBackColor = false;
            btnCierre.Click += btnCierre_Click;
            // 
            // btnUsuarios
            // 
            btnUsuarios.BackColor = Color.Gray;
            btnUsuarios.Cursor = Cursors.Hand;
            btnUsuarios.Dock = DockStyle.Top;
            btnUsuarios.FlatAppearance.BorderSize = 0;
            btnUsuarios.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.Font = new Font("Segoe UI Semibold", 10F);
            btnUsuarios.ForeColor = Color.White;
            btnUsuarios.Location = new Point(0, 290);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Padding = new Padding(20, 0, 0, 0);
            btnUsuarios.Size = new Size(260, 50);
            btnUsuarios.TabIndex = 4;
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            btnUsuarios.UseVisualStyleBackColor = false;
            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.Gray;
            btnProductos.Cursor = Cursors.Hand;
            btnProductos.Dock = DockStyle.Top;
            btnProductos.FlatAppearance.BorderSize = 0;
            btnProductos.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.Font = new Font("Segoe UI Semibold", 10F);
            btnProductos.ForeColor = Color.White;
            btnProductos.Location = new Point(0, 240);
            btnProductos.Name = "btnProductos";
            btnProductos.Padding = new Padding(20, 0, 0, 0);
            btnProductos.Size = new Size(260, 50);
            btnProductos.TabIndex = 3;
            btnProductos.Text = "Menú y porciones";
            btnProductos.TextAlign = ContentAlignment.MiddleLeft;
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnPedidos
            // 
            btnPedidos.BackColor = Color.Gray;
            btnPedidos.Cursor = Cursors.Hand;
            btnPedidos.Dock = DockStyle.Top;
            btnPedidos.FlatAppearance.BorderSize = 0;
            btnPedidos.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnPedidos.FlatStyle = FlatStyle.Flat;
            btnPedidos.Font = new Font("Segoe UI Semibold", 10F);
            btnPedidos.ForeColor = Color.White;
            btnPedidos.Location = new Point(0, 190);
            btnPedidos.Name = "btnPedidos";
            btnPedidos.Padding = new Padding(20, 0, 0, 0);
            btnPedidos.Size = new Size(260, 50);
            btnPedidos.TabIndex = 2;
            btnPedidos.Text = "Pedidos del día";
            btnPedidos.TextAlign = ContentAlignment.MiddleLeft;
            btnPedidos.UseVisualStyleBackColor = false;
            btnPedidos.Click += btnPedidos_Click;
            // 
            // btnCaja
            // 
            btnCaja.BackColor = Color.Gray;
            btnCaja.Cursor = Cursors.Hand;
            btnCaja.Dock = DockStyle.Top;
            btnCaja.FlatAppearance.BorderSize = 0;
            btnCaja.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnCaja.FlatStyle = FlatStyle.Flat;
            btnCaja.Font = new Font("Segoe UI Semibold", 10F);
            btnCaja.ForeColor = Color.White;
            btnCaja.Location = new Point(0, 140);
            btnCaja.Name = "btnCaja";
            btnCaja.Padding = new Padding(20, 0, 0, 0);
            btnCaja.Size = new Size(260, 50);
            btnCaja.TabIndex = 1;
            btnCaja.Text = "Caja        (F2)";
            btnCaja.TextAlign = ContentAlignment.MiddleLeft;
            btnCaja.UseVisualStyleBackColor = false;
            btnCaja.Click += btnCaja_Click;
            // 
            // pnlMarca
            // 
            pnlMarca.BackColor = Color.Gray;
            pnlMarca.Controls.Add(lblMarca);
            pnlMarca.Controls.Add(picLogo);
            pnlMarca.Dock = DockStyle.Top;
            pnlMarca.Location = new Point(0, 0);
            pnlMarca.Name = "pnlMarca";
            pnlMarca.Size = new Size(260, 140);
            pnlMarca.TabIndex = 0;
            // 
            // lblMarca
            // 
            lblMarca.Font = new Font("Segoe UI Semibold", 11F);
            lblMarca.ForeColor = Color.FromArgb(244, 242, 237);
            lblMarca.Location = new Point(132, 34);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(125, 64);
            lblMarca.TabIndex = 1;
            lblMarca.Text = "Cafetería\r\nUniversitaria";
            lblMarca.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(12, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(109, 122);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // btnCerrarTurno
            // 
            btnCerrarTurno.BackColor = Color.Gray;
            btnCerrarTurno.Cursor = Cursors.Hand;
            btnCerrarTurno.Dock = DockStyle.Bottom;
            btnCerrarTurno.FlatAppearance.BorderSize = 0;
            btnCerrarTurno.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnCerrarTurno.FlatStyle = FlatStyle.Flat;
            btnCerrarTurno.Font = new Font("Segoe UI", 10F);
            btnCerrarTurno.ForeColor = Color.White;
            btnCerrarTurno.Location = new Point(0, 680);
            btnCerrarTurno.Name = "btnCerrarTurno";
            btnCerrarTurno.Padding = new Padding(20, 0, 0, 0);
            btnCerrarTurno.Size = new Size(260, 50);
            btnCerrarTurno.TabIndex = 8;
            btnCerrarTurno.Text = "Cerrar mi turno";
            btnCerrarTurno.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrarTurno.UseVisualStyleBackColor = false;
            btnCerrarTurno.Click += btnCerrarTurno_Click;
            // 
            // btnCambiarCajero
            // 
            btnCambiarCajero.BackColor = Color.Gray;
            btnCambiarCajero.Cursor = Cursors.Hand;
            btnCambiarCajero.Dock = DockStyle.Bottom;
            btnCambiarCajero.FlatAppearance.BorderSize = 0;
            btnCambiarCajero.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnCambiarCajero.FlatStyle = FlatStyle.Flat;
            btnCambiarCajero.Font = new Font("Segoe UI", 10F);
            btnCambiarCajero.ForeColor = Color.White;
            btnCambiarCajero.Location = new Point(0, 730);
            btnCambiarCajero.Name = "btnCambiarCajero";
            btnCambiarCajero.Padding = new Padding(20, 0, 0, 0);
            btnCambiarCajero.Size = new Size(260, 50);
            btnCambiarCajero.TabIndex = 6;
            btnCambiarCajero.Text = "Cambiar cajero";
            btnCambiarCajero.TextAlign = ContentAlignment.MiddleLeft;
            btnCambiarCajero.UseVisualStyleBackColor = false;
            btnCambiarCajero.Click += btnCambiarCajero_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Gray;
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.Dock = DockStyle.Bottom;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 10F);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(0, 780);
            btnSalir.Name = "btnSalir";
            btnSalir.Padding = new Padding(20, 0, 0, 0);
            btnSalir.Size = new Size(260, 50);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Salir";
            btnSalir.TextAlign = ContentAlignment.MiddleLeft;
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.White;
            pnlContenido.Controls.Add(pnlArea);
            pnlContenido.Controls.Add(pnlTitulo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(260, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1140, 830);
            pnlContenido.TabIndex = 0;
            // 
            // pnlArea
            // 
            pnlArea.BackColor = Color.White;
            pnlArea.Controls.Add(lblPendiente);
            pnlArea.Dock = DockStyle.Fill;
            pnlArea.Location = new Point(0, 70);
            pnlArea.Name = "pnlArea";
            pnlArea.Size = new Size(1140, 760);
            pnlArea.TabIndex = 1;
            // 
            // lblPendiente
            // 
            lblPendiente.Dock = DockStyle.Fill;
            lblPendiente.Font = new Font("Segoe UI", 11F);
            lblPendiente.ForeColor = Color.FromArgb(94, 90, 84);
            lblPendiente.Location = new Point(0, 0);
            lblPendiente.Name = "lblPendiente";
            lblPendiente.Size = new Size(1140, 760);
            lblPendiente.TabIndex = 0;
            lblPendiente.Text = "Pantalla en construcción.";
            lblPendiente.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTitulo
            // 
            pnlTitulo.BackColor = Color.White;
            pnlTitulo.Controls.Add(lblFecha);
            pnlTitulo.Controls.Add(lblSeccion);
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Location = new Point(0, 0);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(1140, 70);
            pnlTitulo.TabIndex = 0;
            pnlTitulo.Paint += pnlTitulo_Paint;
            // 
            // lblFecha
            // 
            lblFecha.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFecha.Font = new Font("Segoe UI", 10F);
            lblFecha.ForeColor = Color.FromArgb(94, 90, 84);
            lblFecha.Location = new Point(696, 20);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(420, 30);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "fecha";
            lblFecha.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSeccion
            // 
            lblSeccion.AutoSize = true;
            lblSeccion.Font = new Font("Segoe UI Semibold", 15F);
            lblSeccion.ForeColor = Color.FromArgb(30, 28, 26);
            lblSeccion.Location = new Point(24, 16);
            lblSeccion.Name = "lblSeccion";
            lblSeccion.Size = new Size(64, 35);
            lblSeccion.TabIndex = 0;
            lblSeccion.Text = "Caja";
            // 
            // ssEstado
            // 
            ssEstado.BackColor = Color.FromArgb(226, 221, 213);
            ssEstado.Font = new Font("Segoe UI", 9F);
            ssEstado.ImageScalingSize = new Size(20, 20);
            ssEstado.Items.AddRange(new ToolStripItem[] { tslTerminal, tslUsuario, tslConexion, tslReloj });
            ssEstado.Location = new Point(0, 830);
            ssEstado.Name = "ssEstado";
            ssEstado.Padding = new Padding(1, 0, 16, 0);
            ssEstado.Size = new Size(1400, 30);
            ssEstado.SizingGrip = false;
            ssEstado.TabIndex = 2;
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
            tslConexion.Size = new Size(1006, 24);
            tslConexion.Spring = true;
            tslConexion.Text = "SQL Server: Conectado";
            tslConexion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tslReloj
            // 
            tslReloj.Font = new Font("Consolas", 9.75F);
            tslReloj.ForeColor = Color.FromArgb(30, 28, 26);
            tslReloj.Name = "tslReloj";
            tslReloj.Size = new Size(162, 24);
            tslReloj.Text = "00/00/0000  00:00";
            // 
            // tmrReloj
            // 
            tmrReloj.Interval = 1000;
            tmrReloj.Tick += tmrReloj_Tick;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1400, 860);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Controls.Add(ssEstado);
            Font = new Font("Segoe UI", 9F);
            KeyPreview = true;
            MinimumSize = new Size(1100, 700);
            Name = "FrmPrincipal";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cafetería Universitaria";
            WindowState = FormWindowState.Maximized;
            KeyDown += FrmPrincipal_KeyDown;
            pnlMenu.ResumeLayout(false);
            pnlMarca.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlContenido.ResumeLayout(false);
            pnlArea.ResumeLayout(false);
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            ssEstado.ResumeLayout(false);
            ssEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlMenu;
        private Button btnCierre;
        private Button btnUsuarios;
        private Button btnProductos;
        private Button btnPedidos;
        private Button btnCaja;
        private Panel pnlMarca;
        private Label lblMarca;
        private PictureBox picLogo;
        private Button btnCerrarTurno;
        private Button btnCambiarCajero;
        private Button btnSalir;
        private Panel pnlContenido;
        private Panel pnlArea;
        private Label lblPendiente;
        private Panel pnlTitulo;
        private Label lblFecha;
        private Label lblSeccion;
        private StatusStrip ssEstado;
        private ToolStripStatusLabel tslTerminal;
        private ToolStripStatusLabel tslUsuario;
        private ToolStripStatusLabel tslConexion;
        private ToolStripStatusLabel tslReloj;
        private System.Windows.Forms.Timer tmrReloj;
        
    }
}