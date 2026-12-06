namespace CapaPresentacion
{
    partial class FrmCierre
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
            pnlCuerpo = new Panel();
            pnlReporte = new Panel();
            txtReporte = new TextBox();
            pnlNumeros = new Panel();
            lblEstadoCierre = new Label();
            lblDescuentos = new Label();
            lblCajas = new Label();
            lblPorEntregar = new Label();
            lblCancelados = new Label();
            lblPedidos = new Label();
            lblTotal = new Label();
            lblTotalT = new Label();
            pnlAcciones = new Panel();
            lblMensaje = new Label();
            btnImprimir = new Button();
            btnCerrarDia = new Button();
            pnlProgreso = new Panel();
            lblProgreso = new Label();
            pnlBarraFondo = new Panel();
            pnlBarra = new Panel();
            pnlFiltros = new Panel();
            dtpFecha = new DateTimePicker();
            btnGenerar = new Button();
            btnCancelar = new Button();
            pnlCuerpo.SuspendLayout();
            pnlReporte.SuspendLayout();
            pnlNumeros.SuspendLayout();
            pnlAcciones.SuspendLayout();
            pnlProgreso.SuspendLayout();
            pnlBarraFondo.SuspendLayout();
            pnlFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(btnCancelar);
            pnlFiltros.Controls.Add(btnGenerar);
            pnlFiltros.Controls.Add(dtpFecha);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(1140, 76);
            pnlFiltros.TabIndex = 0;
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "dddd d 'de' MMMM yyyy";
            dtpFecha.Font = new Font("Segoe UI", 9.5F);
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(24, 24);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(280, 29);
            dtpFecha.TabIndex = 0;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.DarkGreen;
            btnGenerar.Cursor = Cursors.Hand;
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnGenerar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.Font = new Font("Segoe UI Semibold", 10F);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(320, 16);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(190, 44);
            btnGenerar.TabIndex = 1;
            btnGenerar.Text = "Generar reporte";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(230, 226, 218);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F);
            btnCancelar.ForeColor = Color.FromArgb(30, 28, 26);
            btnCancelar.Location = new Point(520, 16);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(130, 44);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            btnCancelar.Enabled = false;
            // 
            // pnlProgreso
            // 
            pnlProgreso.Controls.Add(lblProgreso);
            pnlProgreso.Controls.Add(pnlBarraFondo);
            pnlProgreso.Dock = DockStyle.Top;
            pnlProgreso.Location = new Point(0, 76);
            pnlProgreso.Name = "pnlProgreso";
            pnlProgreso.Size = new Size(1140, 52);
            pnlProgreso.TabIndex = 1;
            // 
            // pnlBarraFondo
            // 
            pnlBarraFondo.BackColor = Color.FromArgb(226, 221, 213);
            pnlBarraFondo.Controls.Add(pnlBarra);
            pnlBarraFondo.Location = new Point(24, 4);
            pnlBarraFondo.Name = "pnlBarraFondo";
            pnlBarraFondo.Size = new Size(626, 8);
            pnlBarraFondo.TabIndex = 0;
            // 
            // pnlBarra
            // 
            pnlBarra.BackColor = Color.DarkGreen;
            pnlBarra.Location = new Point(0, 0);
            pnlBarra.Name = "pnlBarra";
            pnlBarra.Size = new Size(0, 8);
            pnlBarra.TabIndex = 0;
            // 
            // lblProgreso
            // 
            lblProgreso.AutoSize = true;
            lblProgreso.Font = new Font("Segoe UI", 9F);
            lblProgreso.ForeColor = Color.FromArgb(120, 114, 106);
            lblProgreso.Location = new Point(24, 18);
            lblProgreso.Name = "lblProgreso";
            lblProgreso.Size = new Size(300, 20);
            lblProgreso.TabIndex = 1;
            lblProgreso.Text = "Elija el día y pulse Generar reporte.";
            // 
            // pnlCuerpo
            // 
            pnlCuerpo.Controls.Add(pnlReporte);
            pnlCuerpo.Controls.Add(pnlNumeros);
            pnlCuerpo.Dock = DockStyle.Fill;
            pnlCuerpo.Location = new Point(0, 128);
            pnlCuerpo.Name = "pnlCuerpo";
            pnlCuerpo.Size = new Size(1140, 550);
            pnlCuerpo.TabIndex = 2;
            // 
            // pnlNumeros
            // 
            pnlNumeros.Controls.Add(lblEstadoCierre);
            pnlNumeros.Controls.Add(lblDescuentos);
            pnlNumeros.Controls.Add(lblCajas);
            pnlNumeros.Controls.Add(lblPorEntregar);
            pnlNumeros.Controls.Add(lblCancelados);
            pnlNumeros.Controls.Add(lblPedidos);
            pnlNumeros.Controls.Add(lblTotal);
            pnlNumeros.Controls.Add(lblTotalT);
            pnlNumeros.Dock = DockStyle.Left;
            pnlNumeros.Location = new Point(0, 0);
            pnlNumeros.Name = "pnlNumeros";
            pnlNumeros.Size = new Size(340, 550);
            pnlNumeros.TabIndex = 0;
            // 
            // lblTotalT
            // 
            lblTotalT.Font = new Font("Segoe UI Semibold", 10F);
            lblTotalT.ForeColor = Color.FromArgb(120, 114, 106);
            lblTotalT.Location = new Point(24, 4);
            lblTotalT.Name = "lblTotalT";
            lblTotalT.Size = new Size(300, 24);
            lblTotalT.TabIndex = 0;
            lblTotalT.Text = "Total vendido";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Consolas", 20F, FontStyle.Bold);
            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.Location = new Point(24, 30);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(300, 48);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "RD$ 0.00";
            // 
            // lblPedidos
            // 
            lblPedidos.Font = new Font("Segoe UI", 10F);
            lblPedidos.ForeColor = Color.FromArgb(30, 28, 26);
            lblPedidos.Location = new Point(24, 92);
            lblPedidos.Name = "lblPedidos";
            lblPedidos.Size = new Size(300, 26);
            lblPedidos.TabIndex = 0;
            lblPedidos.Text = "Pedidos cobrados: 0";
            // 
            // lblCancelados
            // 
            lblCancelados.Font = new Font("Segoe UI", 10F);
            lblCancelados.ForeColor = Color.FromArgb(30, 28, 26);
            lblCancelados.Location = new Point(24, 122);
            lblCancelados.Name = "lblCancelados";
            lblCancelados.Size = new Size(300, 26);
            lblCancelados.TabIndex = 0;
            lblCancelados.Text = "Cancelados: 0";
            // 
            // lblPorEntregar
            // 
            lblPorEntregar.Font = new Font("Segoe UI", 10F);
            lblPorEntregar.ForeColor = Color.FromArgb(30, 28, 26);
            lblPorEntregar.Location = new Point(24, 152);
            lblPorEntregar.Name = "lblPorEntregar";
            lblPorEntregar.Size = new Size(300, 26);
            lblPorEntregar.TabIndex = 0;
            lblPorEntregar.Text = "Cobrados sin entregar: 0";
            // 
            // lblDescuentos
            // 
            lblDescuentos.Font = new Font("Segoe UI", 10F);
            lblDescuentos.ForeColor = Color.FromArgb(30, 28, 26);
            lblDescuentos.Location = new Point(24, 182);
            lblDescuentos.Name = "lblDescuentos";
            lblDescuentos.Size = new Size(300, 26);
            lblDescuentos.TabIndex = 0;
            lblDescuentos.Text = "Descuentos dados: RD$ 0.00";
            // 
            // lblCajas
            // 
            lblCajas.Font = new Font("Segoe UI", 10F);
            lblCajas.ForeColor = Color.FromArgb(30, 28, 26);
            lblCajas.Location = new Point(24, 212);
            lblCajas.Name = "lblCajas";
            lblCajas.Size = new Size(300, 48);
            lblCajas.TabIndex = 0;
            lblCajas.Text = "Cuadre de cajas: —";
            // 
            // lblEstadoCierre
            // 
            lblEstadoCierre.Font = new Font("Segoe UI Semibold", 10F);
            lblEstadoCierre.ForeColor = Color.FromArgb(30, 28, 26);
            lblEstadoCierre.Location = new Point(24, 266);
            lblEstadoCierre.Name = "lblEstadoCierre";
            lblEstadoCierre.Size = new Size(300, 96);
            lblEstadoCierre.TabIndex = 0;
            lblEstadoCierre.Text = "";
            // 
            // pnlReporte
            // 
            pnlReporte.Controls.Add(txtReporte);
            pnlReporte.Dock = DockStyle.Fill;
            pnlReporte.Location = new Point(340, 0);
            pnlReporte.Name = "pnlReporte";
            pnlReporte.Padding = new Padding(0, 0, 24, 8);
            pnlReporte.Size = new Size(800, 550);
            pnlReporte.TabIndex = 1;
            // 
            // txtReporte
            // 
            txtReporte.BackColor = Color.White;
            txtReporte.BorderStyle = BorderStyle.FixedSingle;
            txtReporte.Dock = DockStyle.Fill;
            txtReporte.Font = new Font("Consolas", 10F);
            txtReporte.ForeColor = Color.FromArgb(30, 28, 26);
            txtReporte.Location = new Point(0, 0);
            txtReporte.Multiline = true;
            txtReporte.Name = "txtReporte";
            txtReporte.ReadOnly = true;
            txtReporte.ScrollBars = ScrollBars.Vertical;
            txtReporte.Size = new Size(776, 542);
            txtReporte.TabIndex = 0;
            txtReporte.TabStop = false;
            txtReporte.WordWrap = false;
            // 
            // pnlAcciones
            // 
            pnlAcciones.Controls.Add(btnCerrarDia);
            pnlAcciones.Controls.Add(btnImprimir);
            pnlAcciones.Controls.Add(lblMensaje);
            pnlAcciones.Dock = DockStyle.Bottom;
            pnlAcciones.Location = new Point(0, 678);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Size = new Size(1140, 82);
            pnlAcciones.TabIndex = 3;
            pnlAcciones.Paint += pnlAcciones_Paint;
            // 
            // lblMensaje
            // 
            lblMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMensaje.Font = new Font("Segoe UI", 9F);
            lblMensaje.ForeColor = Color.FromArgb(120, 114, 106);
            lblMensaje.Location = new Point(24, 14);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(690, 54);
            lblMensaje.TabIndex = 0;
            // 
            // btnImprimir
            // 
            btnImprimir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnImprimir.BackColor = Color.FromArgb(230, 226, 218);
            btnImprimir.Cursor = Cursors.Hand;
            btnImprimir.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnImprimir.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnImprimir.FlatStyle = FlatStyle.Flat;
            btnImprimir.Font = new Font("Segoe UI", 9.5F);
            btnImprimir.ForeColor = Color.FromArgb(30, 28, 26);
            btnImprimir.Location = new Point(730, 18);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(170, 44);
            btnImprimir.TabIndex = 1;
            btnImprimir.Text = "Imprimir / PDF";
            btnImprimir.UseVisualStyleBackColor = false;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // btnCerrarDia
            // 
            btnCerrarDia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarDia.BackColor = Color.DarkGreen;
            btnCerrarDia.Cursor = Cursors.Hand;
            btnCerrarDia.FlatAppearance.BorderSize = 0;
            btnCerrarDia.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnCerrarDia.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnCerrarDia.FlatStyle = FlatStyle.Flat;
            btnCerrarDia.Font = new Font("Segoe UI Semibold", 10F);
            btnCerrarDia.ForeColor = Color.White;
            btnCerrarDia.Location = new Point(912, 18);
            btnCerrarDia.Name = "btnCerrarDia";
            btnCerrarDia.Size = new Size(204, 44);
            btnCerrarDia.TabIndex = 2;
            btnCerrarDia.Text = "Cerrar el día";
            btnCerrarDia.UseVisualStyleBackColor = false;
            btnCerrarDia.Click += btnCerrarDia_Click;
            // 
            // FrmCierre
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1140, 760);
            Controls.Add(pnlCuerpo);
            Controls.Add(pnlAcciones);
            Controls.Add(pnlProgreso);
            Controls.Add(pnlFiltros);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmCierre";
            Text = "Cierre del día";
            Load += FrmCierre_Load;
            pnlCuerpo.ResumeLayout(false);
            pnlReporte.ResumeLayout(false);
            pnlReporte.PerformLayout();
            pnlNumeros.ResumeLayout(false);
            pnlAcciones.ResumeLayout(false);
            pnlProgreso.ResumeLayout(false);
            pnlProgreso.PerformLayout();
            pnlBarraFondo.ResumeLayout(false);
            pnlFiltros.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCuerpo;
        private Panel pnlReporte;
        private TextBox txtReporte;
        private Panel pnlNumeros;
        private Label lblEstadoCierre;
        private Label lblDescuentos;
        private Label lblCajas;
        private Label lblPorEntregar;
        private Label lblCancelados;
        private Label lblPedidos;
        private Label lblTotal;
        private Label lblTotalT;
        private Panel pnlAcciones;
        private Label lblMensaje;
        private Button btnImprimir;
        private Button btnCerrarDia;
        private Panel pnlProgreso;
        private Label lblProgreso;
        private Panel pnlBarraFondo;
        private Panel pnlBarra;
        private Panel pnlFiltros;
        private DateTimePicker dtpFecha;
        private Button btnGenerar;
        private Button btnCancelar;
    }
}
