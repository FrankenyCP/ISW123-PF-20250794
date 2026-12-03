namespace CapaPresentacion
{
    partial class FrmTicket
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
            pnlEncabezado = new Panel();
            lblInstruccion = new Label();
            lblTitulo = new Label();
            lblDevuelta = new Label();
            txtTicket = new TextBox();
            btnNuevo = new Button();
            btnImprimir = new Button();
            pnlEncabezado.SuspendLayout();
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
            pnlEncabezado.Size = new Size(480, 68);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 14F);
            lblTitulo.ForeColor = Color.FromArgb(244, 242, 237);
            lblTitulo.Location = new Point(22, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(180, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cobro realizado";
            // 
            // lblInstruccion
            // 
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 9F);
            lblInstruccion.ForeColor = Color.FromArgb(201, 191, 178);
            lblInstruccion.Location = new Point(24, 40);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(330, 20);
            lblInstruccion.TabIndex = 1;
            lblInstruccion.Text = "El ticket también se guardó en la carpeta Tickets.";
            // 
            // lblDevuelta
            // 
            lblDevuelta.Font = new Font("Consolas", 16F, FontStyle.Bold);
            lblDevuelta.ForeColor = Color.DarkGreen;
            lblDevuelta.Location = new Point(24, 82);
            lblDevuelta.Name = "lblDevuelta";
            lblDevuelta.Size = new Size(432, 40);
            lblDevuelta.TabIndex = 1;
            lblDevuelta.Text = "Devuelta: RD$ 0.00";
            lblDevuelta.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTicket
            // 
            txtTicket.BackColor = Color.White;
            txtTicket.BorderStyle = BorderStyle.FixedSingle;
            txtTicket.Font = new Font("Consolas", 10F);
            txtTicket.ForeColor = Color.FromArgb(30, 28, 26);
            txtTicket.Location = new Point(24, 130);
            txtTicket.Multiline = true;
            txtTicket.Name = "txtTicket";
            txtTicket.ReadOnly = true;
            txtTicket.ScrollBars = ScrollBars.Vertical;
            txtTicket.Size = new Size(432, 470);
            txtTicket.TabIndex = 3;
            txtTicket.TabStop = false;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.DarkGreen;
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.DialogResult = DialogResult.OK;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnNuevo.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI Semibold", 10.5F);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(244, 614);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(212, 48);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo pedido (Enter)";
            btnNuevo.UseVisualStyleBackColor = false;
            // 
            // btnImprimir
            // 
            btnImprimir.BackColor = Color.FromArgb(230, 226, 218);
            btnImprimir.Cursor = Cursors.Hand;
            btnImprimir.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnImprimir.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnImprimir.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnImprimir.FlatStyle = FlatStyle.Flat;
            btnImprimir.Font = new Font("Segoe UI Semibold", 10F);
            btnImprimir.ForeColor = Color.FromArgb(30, 28, 26);
            btnImprimir.Location = new Point(24, 614);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(212, 48);
            btnImprimir.TabIndex = 1;
            btnImprimir.Text = "Imprimir / PDF";
            btnImprimir.UseVisualStyleBackColor = false;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // FrmTicket
            // 
            AcceptButton = btnNuevo;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnNuevo;
            ClientSize = new Size(480, 680);
            Controls.Add(btnImprimir);
            Controls.Add(btnNuevo);
            Controls.Add(txtTicket);
            Controls.Add(lblDevuelta);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTicket";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ticket";
            Shown += FrmTicket_Shown;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblInstruccion;
        private Label lblTitulo;
        private Label lblDevuelta;
        private TextBox txtTicket;
        private Button btnNuevo;
        private Button btnImprimir;
    }
}
