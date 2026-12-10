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
            pnlArriba = new Panel();
            grpFiltros = new GroupBox();
            lblFechaT = new Label();
            dtpFecha = new DateTimePicker();
            btnActualizar = new Button();
            lblProgreso = new Label();
            pnlNumeros = new Panel();
            grpTotales = new GroupBox();
            lblTotalT = new Label();
            lblTotal = new Label();
            lblPedidosT = new Label();
            lblPedidos = new Label();
            lblCanceladosT = new Label();
            lblCancelados = new Label();
            lblPorEntregarT = new Label();
            lblPorEntregar = new Label();
            lblDescuentosT = new Label();
            lblDescuentos = new Label();
            grpCajas = new GroupBox();
            lblCajas = new Label();
            grpEstado = new GroupBox();
            lblEstadoCierre = new Label();
            grpReporte = new GroupBox();
            txtReporte = new TextBox();
            pnlAcciones = new Panel();
            lblMensaje = new Label();
            btnImprimir = new Button();
            btnCerrarDia = new Button();
            pnlArriba.SuspendLayout();
            grpFiltros.SuspendLayout();
            pnlNumeros.SuspendLayout();
            grpTotales.SuspendLayout();
            grpCajas.SuspendLayout();
            grpEstado.SuspendLayout();
            grpReporte.SuspendLayout();
            pnlAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlArriba
            // 
            pnlArriba.Controls.Add(grpFiltros);
            pnlArriba.Dock = DockStyle.Top;
            pnlArriba.Location = new Point(12, 10);
            pnlArriba.Name = "pnlArriba";
            pnlArriba.Size = new Size(1116, 70);
            pnlArriba.TabIndex = 0;
            // 
            // grpFiltros
            // 
            grpFiltros.Controls.Add(lblFechaT);
            grpFiltros.Controls.Add(dtpFecha);
            grpFiltros.Controls.Add(btnActualizar);
            grpFiltros.Controls.Add(lblProgreso);
            grpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpFiltros.Location = new Point(0, 0);
            grpFiltros.Size = new Size(1116, 64);
            grpFiltros.TabIndex = 0;
            grpFiltros.Font = new Font("Segoe UI Semibold", 9.75F);
            grpFiltros.ForeColor = Color.FromArgb(30, 28, 26);
            grpFiltros.Name = "grpFiltros";
            grpFiltros.TabStop = false;
            grpFiltros.Text = "Día a cerrar";
            // 
            // lblFechaT
            // 
            lblFechaT.Font = new Font("Segoe UI", 9F);
            lblFechaT.ForeColor = Color.FromArgb(30, 28, 26);
            lblFechaT.Location = new Point(12, 26);
            lblFechaT.Name = "lblFechaT";
            lblFechaT.Size = new Size(52, 26);
            lblFechaT.TabIndex = 0;
            lblFechaT.Text = "Fecha:";
            lblFechaT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "dddd d 'de' MMMM yyyy";
            dtpFecha.Font = new Font("Segoe UI", 9F);
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(66, 25);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(250, 27);
            dtpFecha.TabIndex = 0;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.DarkGreen;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);
            btnActualizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 120, 0);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI Semibold", 9.5F);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(330, 22);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 34);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // lblProgreso
            // 
            lblProgreso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProgreso.Font = new Font("Segoe UI", 8.5F);
            lblProgreso.ForeColor = Color.FromArgb(120, 114, 106);
            lblProgreso.Location = new Point(496, 26);
            lblProgreso.Name = "lblProgreso";
            lblProgreso.Size = new Size(608, 26);
            lblProgreso.TabIndex = 0;
            lblProgreso.Text = "Elija el día y pulse Actualizar.";
            lblProgreso.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlNumeros
            // 
            pnlNumeros.Controls.Add(grpTotales);
            pnlNumeros.Controls.Add(grpCajas);
            pnlNumeros.Controls.Add(grpEstado);
            pnlNumeros.Dock = DockStyle.Left;
            pnlNumeros.Location = new Point(12, 80);
            pnlNumeros.Name = "pnlNumeros";
            pnlNumeros.Padding = new Padding(0, 0, 8, 0);
            pnlNumeros.Size = new Size(360, 614);
            pnlNumeros.TabIndex = 1;
            // 
            // grpTotales
            // 
            grpTotales.Controls.Add(lblTotalT);
            grpTotales.Controls.Add(lblTotal);
            grpTotales.Controls.Add(lblPedidosT);
            grpTotales.Controls.Add(lblPedidos);
            grpTotales.Controls.Add(lblCanceladosT);
            grpTotales.Controls.Add(lblCancelados);
            grpTotales.Controls.Add(lblPorEntregarT);
            grpTotales.Controls.Add(lblPorEntregar);
            grpTotales.Controls.Add(lblDescuentosT);
            grpTotales.Controls.Add(lblDescuentos);
            grpTotales.Location = new Point(0, 0);
            grpTotales.Size = new Size(352, 240);
            grpTotales.TabIndex = 0;
            grpTotales.Font = new Font("Segoe UI Semibold", 9.75F);
            grpTotales.ForeColor = Color.FromArgb(30, 28, 26);
            grpTotales.Name = "grpTotales";
            grpTotales.TabStop = false;
            grpTotales.Text = "Totales del día";
            // 
            // lblTotalT
            // 
            lblTotalT.Font = new Font("Segoe UI", 9F);
            lblTotalT.ForeColor = Color.FromArgb(30, 28, 26);
            lblTotalT.Location = new Point(12, 26);
            lblTotalT.Name = "lblTotalT";
            lblTotalT.Size = new Size(328, 22);
            lblTotalT.TabIndex = 0;
            lblTotalT.Text = "Total vendido (RD$):";
            lblTotalT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.White;
            lblTotal.Padding = new Padding(0, 0, 6, 0);
            lblTotal.Paint += lblValor_Paint;
            lblTotal.Font = new Font("Consolas", 17F, FontStyle.Bold);
            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.Location = new Point(12, 50);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(328, 42);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPedidosT
            // 
            lblPedidosT.Font = new Font("Segoe UI", 9F);
            lblPedidosT.ForeColor = Color.FromArgb(30, 28, 26);
            lblPedidosT.Location = new Point(12, 104);
            lblPedidosT.Name = "lblPedidosT";
            lblPedidosT.Size = new Size(220, 26);
            lblPedidosT.TabIndex = 0;
            lblPedidosT.Text = "Pedidos cobrados:";
            lblPedidosT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPedidos
            // 
            lblPedidos.BackColor = Color.White;
            lblPedidos.Padding = new Padding(0, 0, 6, 0);
            lblPedidos.Paint += lblValor_Paint;
            lblPedidos.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblPedidos.ForeColor = Color.FromArgb(30, 28, 26);
            lblPedidos.Location = new Point(240, 102);
            lblPedidos.Name = "lblPedidos";
            lblPedidos.Size = new Size(100, 28);
            lblPedidos.TabIndex = 0;
            lblPedidos.Text = "—";
            lblPedidos.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCanceladosT
            // 
            lblCanceladosT.Font = new Font("Segoe UI", 9F);
            lblCanceladosT.ForeColor = Color.FromArgb(30, 28, 26);
            lblCanceladosT.Location = new Point(12, 136);
            lblCanceladosT.Name = "lblCanceladosT";
            lblCanceladosT.Size = new Size(220, 26);
            lblCanceladosT.TabIndex = 0;
            lblCanceladosT.Text = "Cancelados:";
            lblCanceladosT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCancelados
            // 
            lblCancelados.BackColor = Color.White;
            lblCancelados.Padding = new Padding(0, 0, 6, 0);
            lblCancelados.Paint += lblValor_Paint;
            lblCancelados.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblCancelados.ForeColor = Color.FromArgb(30, 28, 26);
            lblCancelados.Location = new Point(240, 134);
            lblCancelados.Name = "lblCancelados";
            lblCancelados.Size = new Size(100, 28);
            lblCancelados.TabIndex = 0;
            lblCancelados.Text = "—";
            lblCancelados.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPorEntregarT
            // 
            lblPorEntregarT.Font = new Font("Segoe UI", 9F);
            lblPorEntregarT.ForeColor = Color.FromArgb(30, 28, 26);
            lblPorEntregarT.Location = new Point(12, 168);
            lblPorEntregarT.Name = "lblPorEntregarT";
            lblPorEntregarT.Size = new Size(220, 26);
            lblPorEntregarT.TabIndex = 0;
            lblPorEntregarT.Text = "Cobrados sin entregar:";
            lblPorEntregarT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPorEntregar
            // 
            lblPorEntregar.BackColor = Color.White;
            lblPorEntregar.Padding = new Padding(0, 0, 6, 0);
            lblPorEntregar.Paint += lblValor_Paint;
            lblPorEntregar.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblPorEntregar.ForeColor = Color.FromArgb(30, 28, 26);
            lblPorEntregar.Location = new Point(240, 166);
            lblPorEntregar.Name = "lblPorEntregar";
            lblPorEntregar.Size = new Size(100, 28);
            lblPorEntregar.TabIndex = 0;
            lblPorEntregar.Text = "—";
            lblPorEntregar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDescuentosT
            // 
            lblDescuentosT.Font = new Font("Segoe UI", 9F);
            lblDescuentosT.ForeColor = Color.FromArgb(30, 28, 26);
            lblDescuentosT.Location = new Point(12, 200);
            lblDescuentosT.Name = "lblDescuentosT";
            lblDescuentosT.Size = new Size(180, 26);
            lblDescuentosT.TabIndex = 0;
            lblDescuentosT.Text = "Descuentos dados (RD$):";
            lblDescuentosT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescuentos
            // 
            lblDescuentos.BackColor = Color.White;
            lblDescuentos.Padding = new Padding(0, 0, 6, 0);
            lblDescuentos.Paint += lblValor_Paint;
            lblDescuentos.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            lblDescuentos.ForeColor = Color.FromArgb(184, 58, 58);
            lblDescuentos.Location = new Point(200, 198);
            lblDescuentos.Name = "lblDescuentos";
            lblDescuentos.Size = new Size(140, 28);
            lblDescuentos.TabIndex = 0;
            lblDescuentos.Text = "—";
            lblDescuentos.TextAlign = ContentAlignment.MiddleRight;
            // 
            // grpCajas
            // 
            grpCajas.Controls.Add(lblCajas);
            grpCajas.Location = new Point(0, 248);
            grpCajas.Size = new Size(352, 110);
            grpCajas.TabIndex = 1;
            grpCajas.Font = new Font("Segoe UI Semibold", 9.75F);
            grpCajas.ForeColor = Color.FromArgb(30, 28, 26);
            grpCajas.Name = "grpCajas";
            grpCajas.TabStop = false;
            grpCajas.Text = "Cuadre de cajas";
            // 
            // lblCajas
            // 
            lblCajas.Font = new Font("Segoe UI", 9F);
            lblCajas.ForeColor = Color.FromArgb(30, 28, 26);
            lblCajas.Location = new Point(12, 26);
            lblCajas.Name = "lblCajas";
            lblCajas.Size = new Size(328, 76);
            lblCajas.TabIndex = 0;
            lblCajas.Text = "—";
            lblCajas.TextAlign = ContentAlignment.TopLeft;
            // 
            // grpEstado
            // 
            grpEstado.Controls.Add(lblEstadoCierre);
            grpEstado.Location = new Point(0, 366);
            grpEstado.Size = new Size(352, 84);
            grpEstado.TabIndex = 2;
            grpEstado.Font = new Font("Segoe UI Semibold", 9.75F);
            grpEstado.ForeColor = Color.FromArgb(30, 28, 26);
            grpEstado.Name = "grpEstado";
            grpEstado.TabStop = false;
            grpEstado.Text = "Estado del cierre";
            // 
            // lblEstadoCierre
            // 
            lblEstadoCierre.Font = new Font("Segoe UI Semibold", 9.5F);
            lblEstadoCierre.ForeColor = Color.FromArgb(30, 28, 26);
            lblEstadoCierre.Location = new Point(12, 26);
            lblEstadoCierre.Name = "lblEstadoCierre";
            lblEstadoCierre.Size = new Size(328, 50);
            lblEstadoCierre.TabIndex = 0;
            lblEstadoCierre.Text = "";
            lblEstadoCierre.TextAlign = ContentAlignment.TopLeft;
            // 
            // grpReporte
            // 
            grpReporte.Controls.Add(txtReporte);
            grpReporte.Dock = DockStyle.Fill;
            grpReporte.Location = new Point(372, 80);
            grpReporte.Padding = new Padding(8, 6, 8, 8);
            grpReporte.Size = new Size(756, 614);
            grpReporte.TabIndex = 2;
            grpReporte.Font = new Font("Segoe UI Semibold", 9.75F);
            grpReporte.ForeColor = Color.FromArgb(30, 28, 26);
            grpReporte.Name = "grpReporte";
            grpReporte.TabStop = false;
            grpReporte.Text = "Reporte";
            // 
            // txtReporte
            // 
            txtReporte.BackColor = Color.White;
            txtReporte.BorderStyle = BorderStyle.Fixed3D;
            txtReporte.Dock = DockStyle.Fill;
            txtReporte.Font = new Font("Consolas", 9.5F);
            txtReporte.ForeColor = Color.FromArgb(30, 28, 26);
            txtReporte.Location = new Point(8, 28);
            txtReporte.Multiline = true;
            txtReporte.Name = "txtReporte";
            txtReporte.ReadOnly = true;
            txtReporte.ScrollBars = ScrollBars.Vertical;
            txtReporte.Size = new Size(740, 578);
            txtReporte.TabIndex = 0;
            // 
            // pnlAcciones
            // 
            pnlAcciones.Controls.Add(lblMensaje);
            pnlAcciones.Controls.Add(btnImprimir);
            pnlAcciones.Controls.Add(btnCerrarDia);
            pnlAcciones.Dock = DockStyle.Bottom;
            pnlAcciones.Location = new Point(12, 694);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Size = new Size(1116, 56);
            pnlAcciones.TabIndex = 3;
            // 
            // lblMensaje
            // 
            lblMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMensaje.Font = new Font("Segoe UI", 9F);
            lblMensaje.ForeColor = Color.FromArgb(120, 114, 106);
            lblMensaje.Location = new Point(0, 10);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(730, 40);
            lblMensaje.TabIndex = 0;
            lblMensaje.Text = "";
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnImprimir
            // 
            btnImprimir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnImprimir.BackColor = Color.FromArgb(230, 226, 218);
            btnImprimir.Cursor = Cursors.Hand;
            btnImprimir.FlatAppearance.BorderColor = Color.FromArgb(189, 184, 174);
            btnImprimir.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 205, 196);
            btnImprimir.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 216, 207);
            btnImprimir.FlatStyle = FlatStyle.Flat;
            btnImprimir.Font = new Font("Segoe UI", 9F);
            btnImprimir.ForeColor = Color.FromArgb(30, 28, 26);
            btnImprimir.Location = new Point(746, 10);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(160, 40);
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
            btnCerrarDia.Font = new Font("Segoe UI Semibold", 9.5F);
            btnCerrarDia.ForeColor = Color.White;
            btnCerrarDia.Location = new Point(916, 10);
            btnCerrarDia.Name = "btnCerrarDia";
            btnCerrarDia.Size = new Size(200, 40);
            btnCerrarDia.TabIndex = 2;
            btnCerrarDia.Text = "Cerrar el día";
            btnCerrarDia.UseVisualStyleBackColor = false;
            btnCerrarDia.Click += btnCerrarDia_Click;
            // 
            // FrmCierre
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1140, 760);
            Controls.Add(grpReporte);
            Controls.Add(pnlNumeros);
            Controls.Add(pnlAcciones);
            Controls.Add(pnlArriba);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmCierre";
            Padding = new Padding(12, 10, 12, 10);
            Text = "Cierre del día";
            Load += FrmCierre_Load;
            pnlArriba.ResumeLayout(false);
            grpFiltros.ResumeLayout(false);
            pnlNumeros.ResumeLayout(false);
            grpTotales.ResumeLayout(false);
            grpCajas.ResumeLayout(false);
            grpEstado.ResumeLayout(false);
            grpReporte.ResumeLayout(false);
            pnlAcciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlArriba;
        private GroupBox grpFiltros;
        private Label lblFechaT;
        private DateTimePicker dtpFecha;
        private Button btnActualizar;
        private Label lblProgreso;
        private Panel pnlNumeros;
        private GroupBox grpTotales;
        private Label lblTotalT;
        private Label lblTotal;
        private Label lblPedidosT;
        private Label lblPedidos;
        private Label lblCanceladosT;
        private Label lblCancelados;
        private Label lblPorEntregarT;
        private Label lblPorEntregar;
        private Label lblDescuentosT;
        private Label lblDescuentos;
        private GroupBox grpCajas;
        private Label lblCajas;
        private GroupBox grpEstado;
        private Label lblEstadoCierre;
        private GroupBox grpReporte;
        private TextBox txtReporte;
        private Panel pnlAcciones;
        private Label lblMensaje;
        private Button btnImprimir;
        private Button btnCerrarDia;
    }
}
