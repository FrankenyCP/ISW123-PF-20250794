namespace CapaPresentacion
{
    partial class FrmMotivo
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
            lblRapidos = new Label();
            btnMotivo1 = new Button();
            btnMotivo2 = new Button();
            btnMotivo3 = new Button();
            lblMotivo = new Label();
            pnlMotivo = new Panel();
            txtMotivo = new TextBox();
            lblError = new Label();
            btnVolver = new Button();
            btnConfirmar = new Button();
            pnlEncabezado.SuspendLayout();
            pnlMotivo.SuspendLayout();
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
            pnlEncabezado.Size = new Size(500, 68);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 14F);
            lblTitulo.ForeColor = Color.FromArgb(244, 242, 237);
            lblTitulo.Location = new Point(22, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(170, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cancelar pedido";
            // 
            // lblInstruccion
            // 
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 9F);
            lblInstruccion.ForeColor = Color.FromArgb(201, 191, 178);
            lblInstruccion.Location = new Point(24, 40);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(380, 20);
            lblInstruccion.TabIndex = 1;
            lblInstruccion.Text = "El pedido se guardará como cancelado con este motivo.";
            // 
            // lblRapidos
            // 
            lblRapidos.Font = new Font("Segoe UI Semibold", 9F);
            lblRapidos.ForeColor = Color.FromArgb(30, 28, 26);
            lblRapidos.Location = new Point(24, 82);
            lblRapidos.Name = "lblRapidos";
            lblRapidos.Size = new Size(452, 22);
            lblRapidos.TabIndex = 1;
            lblRapidos.Text = "Motivos rápidos";
            // 
            // btnMotivo1
            // 
            btnMotivo1.BackColor = Color.FromArgb(230, 226, 218);
            btnMotivo1.Cursor = Cursors.Hand;
            btnMotivo1.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnMotivo1.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnMotivo1.FlatStyle = FlatStyle.Flat;
            btnMotivo1.Font = new Font("Segoe UI", 9F);
            btnMotivo1.ForeColor = Color.FromArgb(30, 28, 26);
            btnMotivo1.Location = new Point(24, 108);
            btnMotivo1.Name = "btnMotivo1";
            btnMotivo1.Size = new Size(220, 34);
            btnMotivo1.TabIndex = 1;
            btnMotivo1.Text = "El cliente se arrepintió";
            btnMotivo1.UseVisualStyleBackColor = false;
            btnMotivo1.Click += btnMotivoRapido_Click;
            // 
            // btnMotivo2
            // 
            btnMotivo2.BackColor = Color.FromArgb(230, 226, 218);
            btnMotivo2.Cursor = Cursors.Hand;
            btnMotivo2.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnMotivo2.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnMotivo2.FlatStyle = FlatStyle.Flat;
            btnMotivo2.Font = new Font("Segoe UI", 9F);
            btnMotivo2.ForeColor = Color.FromArgb(30, 28, 26);
            btnMotivo2.Location = new Point(256, 108);
            btnMotivo2.Name = "btnMotivo2";
            btnMotivo2.Size = new Size(220, 34);
            btnMotivo2.TabIndex = 2;
            btnMotivo2.Text = "Error al marcar el pedido";
            btnMotivo2.UseVisualStyleBackColor = false;
            btnMotivo2.Click += btnMotivoRapido_Click;
            // 
            // btnMotivo3
            // 
            btnMotivo3.BackColor = Color.FromArgb(230, 226, 218);
            btnMotivo3.Cursor = Cursors.Hand;
            btnMotivo3.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnMotivo3.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnMotivo3.FlatStyle = FlatStyle.Flat;
            btnMotivo3.Font = new Font("Segoe UI", 9F);
            btnMotivo3.ForeColor = Color.FromArgb(30, 28, 26);
            btnMotivo3.Location = new Point(24, 148);
            btnMotivo3.Name = "btnMotivo3";
            btnMotivo3.Size = new Size(220, 34);
            btnMotivo3.TabIndex = 3;
            btnMotivo3.Text = "No completó el pago";
            btnMotivo3.UseVisualStyleBackColor = false;
            btnMotivo3.Click += btnMotivoRapido_Click;
            // 
            // lblMotivo
            // 
            lblMotivo.Font = new Font("Segoe UI Semibold", 9F);
            lblMotivo.ForeColor = Color.FromArgb(30, 28, 26);
            lblMotivo.Location = new Point(24, 194);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(452, 22);
            lblMotivo.TabIndex = 4;
            lblMotivo.Text = "Motivo (máximo 150 caracteres)";
            // 
            // pnlMotivo
            // 
            pnlMotivo.BackColor = Color.White;
            pnlMotivo.Controls.Add(txtMotivo);
            pnlMotivo.Location = new Point(24, 218);
            pnlMotivo.Name = "pnlMotivo";
            pnlMotivo.Padding = new Padding(9, 8, 9, 8);
            pnlMotivo.Size = new Size(452, 66);
            pnlMotivo.TabIndex = 5;
            pnlMotivo.Paint += pnlMotivo_Paint;
            // 
            // txtMotivo
            // 
            txtMotivo.BackColor = Color.White;
            txtMotivo.BorderStyle = BorderStyle.None;
            txtMotivo.Dock = DockStyle.Fill;
            txtMotivo.Font = new Font("Segoe UI", 9.5F);
            txtMotivo.ForeColor = Color.FromArgb(30, 28, 26);
            txtMotivo.Location = new Point(9, 8);
            txtMotivo.MaxLength = 150;
            txtMotivo.Multiline = true;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(434, 50);
            txtMotivo.TabIndex = 0;
            txtMotivo.TextChanged += txtMotivo_TextChanged;
            txtMotivo.Enter += txtMotivo_FocoCambio;
            txtMotivo.Leave += txtMotivo_FocoCambio;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.ForeColor = Color.FromArgb(184, 58, 58);
            lblError.Location = new Point(24, 288);
            lblError.Name = "lblError";
            lblError.Size = new Size(452, 22);
            lblError.TabIndex = 6;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.FromArgb(230, 226, 218);
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.DialogResult = DialogResult.Cancel;
            btnVolver.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Segoe UI", 9.5F);
            btnVolver.ForeColor = Color.FromArgb(30, 28, 26);
            btnVolver.Location = new Point(24, 318);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(214, 46);
            btnVolver.TabIndex = 8;
            btnVolver.Text = "Volver al pedido";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.FromArgb(184, 58, 58);
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 45, 45);
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI Semibold", 9.5F);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(262, 318);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(214, 46);
            btnConfirmar.TabIndex = 7;
            btnConfirmar.Text = "Cancelar pedido";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // FrmMotivo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnVolver;
            ClientSize = new Size(500, 386);
            Controls.Add(btnConfirmar);
            Controls.Add(btnVolver);
            Controls.Add(lblError);
            Controls.Add(pnlMotivo);
            Controls.Add(lblMotivo);
            Controls.Add(btnMotivo3);
            Controls.Add(btnMotivo2);
            Controls.Add(btnMotivo1);
            Controls.Add(lblRapidos);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMotivo";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cancelar pedido";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlMotivo.ResumeLayout(false);
            pnlMotivo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblInstruccion;
        private Label lblTitulo;
        private Label lblRapidos;
        private Button btnMotivo1;
        private Button btnMotivo2;
        private Button btnMotivo3;
        private Label lblMotivo;
        private Panel pnlMotivo;
        private TextBox txtMotivo;
        private Label lblError;
        private Button btnVolver;
        private Button btnConfirmar;
    }
}
