namespace CapaPresentacion
{
    partial class FrmCuadre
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
            grpNota = new GroupBox();
            grpCuadre = new GroupBox();
            pnlEncabezado = new Panel();
            lblInstruccion = new Label();
            lblTitulo = new Label();
            lblTurno = new Label();
            lblSistemaT = new Label();
            lblSistema = new Label();
            lblContadoT = new Label();
            pnlContado = new Panel();
            txtContado = new TextBox();
            lblDiferencia = new Label();
            lblNotaT = new Label();
            pnlNota = new Panel();
            txtNota = new TextBox();
            lblError = new Label();
            btnVolver = new Button();
            btnCerrarTurno = new Button();
            pnlEncabezado.SuspendLayout();
            pnlContado.SuspendLayout();
            pnlNota.SuspendLayout();
            grpCuadre.SuspendLayout();
            grpNota.SuspendLayout();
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
            lblTitulo.Size = new Size(160, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cerrar mi turno";
            // 
            // lblInstruccion
            // 
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 9F);
            lblInstruccion.ForeColor = Color.FromArgb(201, 191, 178);
            lblInstruccion.Location = new Point(24, 40);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(300, 20);
            lblInstruccion.TabIndex = 1;
            lblInstruccion.Text = "Cuente el efectivo de sus ventas";
            // 
            // grpCuadre
            // 
            grpCuadre.Controls.Add(lblTurno);
            grpCuadre.Controls.Add(lblSistemaT);
            grpCuadre.Controls.Add(lblSistema);
            grpCuadre.Controls.Add(lblContadoT);
            grpCuadre.Controls.Add(pnlContado);
            grpCuadre.Controls.Add(lblDiferencia);
            grpCuadre.Location = new Point(16, 80);
            grpCuadre.Size = new Size(468, 198);
            grpCuadre.TabIndex = 1;
            grpCuadre.Font = new Font("Segoe UI Semibold", 9.75F);
            grpCuadre.ForeColor = Color.FromArgb(30, 28, 26);
            grpCuadre.Name = "grpCuadre";
            grpCuadre.TabStop = false;
            grpCuadre.Text = "Cuadre del turno";
            // 
            // lblTurno
            // 
            lblTurno.Font = new Font("Segoe UI", 9F);
            lblTurno.ForeColor = Color.FromArgb(30, 28, 26);
            lblTurno.Location = new Point(12, 24);
            lblTurno.Name = "lblTurno";
            lblTurno.Size = new Size(444, 22);
            lblTurno.TabIndex = 1;
            lblTurno.Text = "Cargando…";
            // 
            // lblSistemaT
            // 
            lblSistemaT.Font = new Font("Segoe UI Semibold", 9.5F);
            lblSistemaT.ForeColor = Color.FromArgb(30, 28, 26);
            lblSistemaT.Location = new Point(12, 54);
            lblSistemaT.Name = "lblSistemaT";
            lblSistemaT.Size = new Size(210, 32);
            lblSistemaT.TabIndex = 2;
            lblSistemaT.Text = "Según el sistema (RD$):";
            lblSistemaT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSistema
            // 
            lblSistema.Font = new Font("Consolas", 14F, FontStyle.Bold);
            lblSistema.ForeColor = Color.DarkGreen;
            lblSistema.Location = new Point(236, 52);
            lblSistema.BackColor = Color.White;
            lblSistema.Padding = new Padding(0, 0, 8, 0);
            lblSistema.Name = "lblSistema";
            lblSistema.Size = new Size(220, 36);
            lblSistema.TabIndex = 3;
            lblSistema.Text = "0.00";
            lblSistema.TextAlign = ContentAlignment.MiddleRight;
            lblSistema.Paint += lblValor_Paint;
            // 
            // lblContadoT
            // 
            lblContadoT.Font = new Font("Segoe UI", 9F);
            lblContadoT.ForeColor = Color.FromArgb(30, 28, 26);
            lblContadoT.Location = new Point(12, 96);
            lblContadoT.Name = "lblContadoT";
            lblContadoT.Size = new Size(444, 22);
            lblContadoT.TabIndex = 4;
            lblContadoT.Text = "Efectivo que contó en la gaveta, sin el fondo de caja (RD$):";
            // 
            // pnlContado
            // 
            pnlContado.BackColor = Color.White;
            pnlContado.Controls.Add(txtContado);
            pnlContado.Location = new Point(12, 120);
            pnlContado.Name = "pnlContado";
            pnlContado.Padding = new Padding(8, 6, 8, 4);
            pnlContado.Size = new Size(444, 34);
            pnlContado.TabIndex = 5;
            pnlContado.Click += pnlCampo_Click;
            pnlContado.Paint += pnlCampo_Paint;
            // 
            // txtContado
            // 
            txtContado.BackColor = Color.White;
            txtContado.BorderStyle = BorderStyle.None;
            txtContado.Dock = DockStyle.Fill;
            txtContado.Font = new Font("Consolas", 11F, FontStyle.Bold);
            txtContado.ForeColor = Color.FromArgb(30, 28, 26);
            txtContado.Location = new Point(8, 6);
            txtContado.MaxLength = 12;
            txtContado.Name = "txtContado";
            txtContado.Size = new Size(428, 22);
            txtContado.TabIndex = 0;
            txtContado.TextAlign = HorizontalAlignment.Right;
            txtContado.TextChanged += txtContado_TextChanged;
            txtContado.KeyPress += txtContado_KeyPress;
            txtContado.Enter += txtCampo_FocoCambio;
            txtContado.Leave += txtCampo_FocoCambio;
            // 
            // lblDiferencia
            // 
            lblDiferencia.Font = new Font("Segoe UI Semibold", 10.5F);
            lblDiferencia.ForeColor = Color.FromArgb(30, 28, 26);
            lblDiferencia.Location = new Point(12, 162);
            lblDiferencia.Name = "lblDiferencia";
            lblDiferencia.Size = new Size(444, 28);
            lblDiferencia.TabIndex = 6;
            lblDiferencia.Text = "Escriba cuánto contó.";
            // 
            // grpNota
            // 
            grpNota.Controls.Add(lblNotaT);
            grpNota.Controls.Add(pnlNota);
            grpNota.Location = new Point(16, 286);
            grpNota.Size = new Size(468, 108);
            grpNota.TabIndex = 2;
            grpNota.Font = new Font("Segoe UI Semibold", 9.75F);
            grpNota.ForeColor = Color.FromArgb(30, 28, 26);
            grpNota.Name = "grpNota";
            grpNota.TabStop = false;
            grpNota.Text = "Explicación";
            // 
            // lblNotaT
            // 
            lblNotaT.Font = new Font("Segoe UI", 9F);
            lblNotaT.ForeColor = Color.FromArgb(30, 28, 26);
            lblNotaT.Location = new Point(12, 24);
            lblNotaT.Name = "lblNotaT";
            lblNotaT.Size = new Size(444, 22);
            lblNotaT.TabIndex = 7;
            lblNotaT.Text = "Nota (obligatoria si sobra o falta dinero):";
            // 
            // pnlNota
            // 
            pnlNota.BackColor = Color.White;
            pnlNota.Controls.Add(txtNota);
            pnlNota.Location = new Point(12, 48);
            pnlNota.Name = "pnlNota";
            pnlNota.Padding = new Padding(8, 6, 8, 4);
            pnlNota.Size = new Size(444, 52);
            pnlNota.TabIndex = 8;
            pnlNota.Click += pnlCampo_Click;
            pnlNota.Paint += pnlCampo_Paint;
            // 
            // txtNota
            // 
            txtNota.BackColor = Color.White;
            txtNota.BorderStyle = BorderStyle.None;
            txtNota.Dock = DockStyle.Fill;
            txtNota.Font = new Font("Segoe UI", 9F);
            txtNota.ForeColor = Color.FromArgb(30, 28, 26);
            txtNota.Location = new Point(8, 6);
            txtNota.MaxLength = 150;
            txtNota.Multiline = true;
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(428, 42);
            txtNota.TabIndex = 0;
            txtNota.TextChanged += txtNota_TextChanged;
            txtNota.Enter += txtCampo_FocoCambio;
            txtNota.Leave += txtCampo_FocoCambio;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(184, 58, 58);
            lblError.Location = new Point(24, 398);
            lblError.Name = "lblError";
            lblError.Size = new Size(452, 36);
            lblError.TabIndex = 9;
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
            btnVolver.Location = new Point(24, 440);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(214, 40);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnCerrarTurno
            // 
            btnCerrarTurno.BackColor = Color.DarkGreen;
            btnCerrarTurno.Cursor = Cursors.Hand;
            btnCerrarTurno.FlatAppearance.BorderSize = 0;
            btnCerrarTurno.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnCerrarTurno.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnCerrarTurno.FlatStyle = FlatStyle.Flat;
            btnCerrarTurno.Font = new Font("Segoe UI Semibold", 9.5F);
            btnCerrarTurno.ForeColor = Color.White;
            btnCerrarTurno.Location = new Point(262, 440);
            btnCerrarTurno.Name = "btnCerrarTurno";
            btnCerrarTurno.Size = new Size(214, 40);
            btnCerrarTurno.TabIndex = 10;
            btnCerrarTurno.Text = "Cerrar turno";
            btnCerrarTurno.UseVisualStyleBackColor = false;
            btnCerrarTurno.Click += btnCerrarTurno_Click;
            // 
            // FrmCuadre
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            CancelButton = btnVolver;
            ClientSize = new Size(500, 496);
            Controls.Add(btnCerrarTurno);
            Controls.Add(btnVolver);
            Controls.Add(lblError);
            Controls.Add(grpCuadre);
            Controls.Add(grpNota);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCuadre";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cerrar turno";
            Load += FrmCuadre_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlContado.ResumeLayout(false);
            pnlContado.PerformLayout();
            pnlNota.ResumeLayout(false);
            pnlNota.PerformLayout();
            grpCuadre.ResumeLayout(false);
            grpNota.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpNota;
        private GroupBox grpCuadre;
        private Panel pnlEncabezado;
        private Label lblInstruccion;
        private Label lblTitulo;
        private Label lblTurno;
        private Label lblSistemaT;
        private Label lblSistema;
        private Label lblContadoT;
        private Panel pnlContado;
        private TextBox txtContado;
        private Label lblDiferencia;
        private Label lblNotaT;
        private Panel pnlNota;
        private TextBox txtNota;
        private Label lblError;
        private Button btnVolver;
        private Button btnCerrarTurno;
    }
}
