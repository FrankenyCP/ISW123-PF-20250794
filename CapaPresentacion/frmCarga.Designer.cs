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
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblEstado = new Label();
            lblPorcentaje = new Label();
            lblVersion = new Label();
            pnlProgreso = new Panel();
            pnlBarraFondo = new Panel();
            pnlEncabezado = new Panel();
            picLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(55, 63);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(50, 20);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "label1";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(55, 128);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(50, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "label2";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(55, 190);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(50, 20);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "label3";
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.AutoSize = true;
            lblPorcentaje.Location = new Point(55, 247);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(50, 20);
            lblPorcentaje.TabIndex = 3;
            lblPorcentaje.Text = "label4";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(55, 298);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(50, 20);
            lblVersion.TabIndex = 4;
            lblVersion.Text = "label5";
            // 
            // pnlProgreso
            // 
            pnlProgreso.Location = new Point(447, 62);
            pnlProgreso.Name = "pnlProgreso";
            pnlProgreso.Size = new Size(200, 100);
            pnlProgreso.TabIndex = 6;
            // 
            // pnlBarraFondo
            // 
            pnlBarraFondo.Location = new Point(248, 45);
            pnlBarraFondo.Name = "pnlBarraFondo";
            pnlBarraFondo.Size = new Size(86, 57);
            pnlBarraFondo.TabIndex = 0;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Gray;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(640, 64);
            pnlEncabezado.TabIndex = 7;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(255, 82);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(130, 130);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 8;
            picLogo.TabStop = false;
            // 
            // frmCarga
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(picLogo);
            Controls.Add(pnlEncabezado);
            Controls.Add(pnlBarraFondo);
            Controls.Add(pnlProgreso);
            Controls.Add(lblVersion);
            Controls.Add(lblPorcentaje);
            Controls.Add(lblEstado);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Name = "frmCarga";
            Text = "frmCarga";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblEstado;
        private Label lblPorcentaje;
        private Label lblVersion;
        private Panel pnlProgreso;
        private Panel pnlBarraFondo;
        private Panel pnlEncabezado;
        private PictureBox picLogo;
    }
}