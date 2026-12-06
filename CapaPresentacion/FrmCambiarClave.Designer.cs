namespace CapaPresentacion
{
    partial class FrmCambiarClave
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
            lblExplicacion = new Label();
            lblNueva = new Label();
            pnlNueva = new Panel();
            txtNueva = new TextBox();
            lblConfirmar = new Label();
            pnlConfirmar = new Panel();
            txtConfirmar = new TextBox();
            lblError = new Label();
            btnSalir = new Button();
            btnGuardar = new Button();
            pnlEncabezado.SuspendLayout();
            pnlNueva.SuspendLayout();
            pnlConfirmar.SuspendLayout();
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
            lblTitulo.Size = new Size(230, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cambie su contraseña";
            // 
            // lblInstruccion
            // 
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 9F);
            lblInstruccion.ForeColor = Color.FromArgb(201, 191, 178);
            lblInstruccion.Location = new Point(24, 40);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(260, 20);
            lblInstruccion.TabIndex = 1;
            lblInstruccion.Text = "Su clave actual es temporal.";
            // 
            // lblExplicacion
            // 
            lblExplicacion.Font = new Font("Segoe UI", 9.5F);
            lblExplicacion.ForeColor = Color.FromArgb(30, 28, 26);
            lblExplicacion.Location = new Point(24, 82);
            lblExplicacion.Name = "lblExplicacion";
            lblExplicacion.Size = new Size(452, 46);
            lblExplicacion.TabIndex = 1;
            lblExplicacion.Text = "El administrador le puso esta clave. Escriba una nueva que solo usted conozca; desde ahora entrará con ella.";
            // 
            // lblNueva
            // 
            lblNueva.Font = new Font("Segoe UI Semibold", 9F);
            lblNueva.ForeColor = Color.FromArgb(30, 28, 26);
            lblNueva.Location = new Point(24, 136);
            lblNueva.Name = "lblNueva";
            lblNueva.Size = new Size(452, 22);
            lblNueva.TabIndex = 2;
            lblNueva.Text = "Contraseña nueva (mínimo 6 caracteres)";
            // 
            // pnlNueva
            // 
            pnlNueva.BackColor = Color.White;
            pnlNueva.Controls.Add(txtNueva);
            pnlNueva.Location = new Point(24, 160);
            pnlNueva.Name = "pnlNueva";
            pnlNueva.Padding = new Padding(9, 8, 9, 8);
            pnlNueva.Size = new Size(452, 43);
            pnlNueva.TabIndex = 3;
            pnlNueva.Click += pnlCampo_Click;
            pnlNueva.Paint += pnlCampo_Paint;
            // 
            // txtNueva
            // 
            txtNueva.BackColor = Color.White;
            txtNueva.BorderStyle = BorderStyle.None;
            txtNueva.Dock = DockStyle.Fill;
            txtNueva.Font = new Font("Segoe UI", 9.5F);
            txtNueva.ForeColor = Color.FromArgb(30, 28, 26);
            txtNueva.Location = new Point(9, 8);
            txtNueva.MaxLength = 50;
            txtNueva.Name = "txtNueva";
            txtNueva.Size = new Size(434, 22);
            txtNueva.TabIndex = 0;
            txtNueva.UseSystemPasswordChar = true;
            txtNueva.TextChanged += txtCampo_TextChanged;
            txtNueva.Enter += txtCampo_FocoCambio;
            txtNueva.Leave += txtCampo_FocoCambio;
            // 
            // lblConfirmar
            // 
            lblConfirmar.Font = new Font("Segoe UI Semibold", 9F);
            lblConfirmar.ForeColor = Color.FromArgb(30, 28, 26);
            lblConfirmar.Location = new Point(24, 216);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(452, 22);
            lblConfirmar.TabIndex = 4;
            lblConfirmar.Text = "Confirmar contraseña nueva";
            // 
            // pnlConfirmar
            // 
            pnlConfirmar.BackColor = Color.White;
            pnlConfirmar.Controls.Add(txtConfirmar);
            pnlConfirmar.Location = new Point(24, 240);
            pnlConfirmar.Name = "pnlConfirmar";
            pnlConfirmar.Padding = new Padding(9, 8, 9, 8);
            pnlConfirmar.Size = new Size(452, 43);
            pnlConfirmar.TabIndex = 5;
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
            txtConfirmar.MaxLength = 50;
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(434, 22);
            txtConfirmar.TabIndex = 0;
            txtConfirmar.UseSystemPasswordChar = true;
            txtConfirmar.TextChanged += txtCampo_TextChanged;
            txtConfirmar.Enter += txtCampo_FocoCambio;
            txtConfirmar.Leave += txtCampo_FocoCambio;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(184, 58, 58);
            lblError.Location = new Point(24, 290);
            lblError.Name = "lblError";
            lblError.Size = new Size(452, 40);
            lblError.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(230, 226, 218);
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.DialogResult = DialogResult.Cancel;
            btnSalir.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 9.5F);
            btnSalir.ForeColor = Color.FromArgb(30, 28, 26);
            btnSalir.Location = new Point(24, 338);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(214, 46);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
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
            btnGuardar.Location = new Point(262, 338);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(214, 46);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar y entrar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmCambiarClave
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnSalir;
            ClientSize = new Size(500, 404);
            Controls.Add(btnGuardar);
            Controls.Add(btnSalir);
            Controls.Add(lblError);
            Controls.Add(pnlConfirmar);
            Controls.Add(lblConfirmar);
            Controls.Add(pnlNueva);
            Controls.Add(lblNueva);
            Controls.Add(lblExplicacion);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCambiarClave";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cambiar contraseña";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlNueva.ResumeLayout(false);
            pnlNueva.PerformLayout();
            pnlConfirmar.ResumeLayout(false);
            pnlConfirmar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblInstruccion;
        private Label lblTitulo;
        private Label lblExplicacion;
        private Label lblNueva;
        private Panel pnlNueva;
        private TextBox txtNueva;
        private Label lblConfirmar;
        private Panel pnlConfirmar;
        private TextBox txtConfirmar;
        private Label lblError;
        private Button btnSalir;
        private Button btnGuardar;
    }
}
