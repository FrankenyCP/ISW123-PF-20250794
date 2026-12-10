namespace CapaPresentacion
{
    partial class frmCarga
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCarga));
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            picLogo = new PictureBox();
            lblEstado = new Label();
            lblPorcentaje = new Label();
            pnlBarraFondo = new Panel();
            pnlProgreso = new Panel();
            lblVersion = new Label();
            pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlBarraFondo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Gray;
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(640, 72);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI Semibold", 14F);
            lblTitulo.ForeColor = Color.FromArgb(244, 242, 237);
            lblTitulo.Location = new Point(22, 8);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(500, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cafetería Universitaria";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(232, 228, 220);
            lblSubtitulo.Location = new Point(24, 40);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(500, 22);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Sistema de caja · Universidad Central del Este";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(260, 88);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(120, 120);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            // 
            // lblEstado
            // 
            lblEstado.Font = new Font("Segoe UI", 9F);
            lblEstado.ForeColor = Color.FromArgb(30, 28, 26);
            lblEstado.Location = new Point(100, 224);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(360, 22);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "Iniciando sistema...";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.Font = new Font("Consolas", 10F, FontStyle.Bold);
            lblPorcentaje.ForeColor = Color.DarkGreen;
            lblPorcentaje.Location = new Point(460, 224);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(80, 22);
            lblPorcentaje.TabIndex = 3;
            lblPorcentaje.Text = "0 %";
            lblPorcentaje.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlBarraFondo
            // 
            pnlBarraFondo.BackColor = Color.White;
            pnlBarraFondo.BorderStyle = BorderStyle.Fixed3D;
            pnlBarraFondo.Controls.Add(pnlProgreso);
            pnlBarraFondo.Location = new Point(100, 250);
            pnlBarraFondo.Name = "pnlBarraFondo";
            pnlBarraFondo.Size = new Size(440, 20);
            pnlBarraFondo.TabIndex = 4;
            // 
            // pnlProgreso
            // 
            pnlProgreso.BackColor = Color.DarkGreen;
            pnlProgreso.Dock = DockStyle.Left;
            pnlProgreso.Location = new Point(0, 0);
            pnlProgreso.Name = "pnlProgreso";
            pnlProgreso.Size = new Size(0, 16);
            pnlProgreso.TabIndex = 0;
            // 
            // lblVersion
            // 
            lblVersion.BackColor = Color.FromArgb(226, 221, 213);
            lblVersion.Font = new Font("Segoe UI", 9F);
            lblVersion.ForeColor = Color.FromArgb(30, 28, 26);
            lblVersion.Location = new Point(0, 352);
            lblVersion.Name = "lblVersion";
            lblVersion.Padding = new Padding(12, 0, 0, 0);
            lblVersion.Size = new Size(640, 28);
            lblVersion.TabIndex = 5;
            lblVersion.Text = "Terminal: CAJA-01    │    Versión 1.0    │    Frankeny Castillo ";
            lblVersion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmCarga
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(640, 380);
            Controls.Add(pnlEncabezado);
            Controls.Add(picLogo);
            Controls.Add(lblEstado);
            Controls.Add(lblPorcentaje);
            Controls.Add(pnlBarraFondo);
            Controls.Add(lblVersion);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmCarga";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cafetería Universitaria";
            pnlEncabezado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlBarraFondo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private PictureBox picLogo;
        private Label lblEstado;
        private Label lblPorcentaje;
        private Panel pnlBarraFondo;
        private Panel pnlProgreso;
        private Label lblVersion;
    }
}
