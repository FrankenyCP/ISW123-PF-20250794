using System.Globalization;
using CapaNegocios;

namespace CapaPresentacion;

// TODO: Arquitectura en capas - Ventana de CapaPresentacion para armar o editar un combo; las reglas están en GestorProductos
// TODO: Menú - El administrador escoge qué productos lleva el combo y le pone un precio especial
public partial class FrmCombo : Form
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly GestorProductos gestor = new GestorProductos();
    private readonly Combo combo = new Combo();   // copia de trabajo: si se cancela, el original no cambia
    private bool nombreConError = false;

    // Lo que FrmProductos necesita saber después de guardar
    public string NombreGuardado { get; private set; } = string.Empty;
    public string MensajeResultado { get; private set; } = string.Empty;

    // menu: todos los productos; existente: el combo a editar (null = combo nuevo)
    public FrmCombo(List<Producto> menu, Combo? existente)
    {
        InitializeComponent();
        ConfigurarTabla();

        // Solo se pueden meter productos del menú que no sean combos
        foreach (Producto p in menu)
        {
            bool esCombo = p is Combo;
            if (!esCombo && p.Activo)
                cboProducto.Items.Add(p);
        }
        if (cboProducto.Items.Count > 0)
            cboProducto.SelectedIndex = 0;

        if (existente != null)
        {
            lblTitulo.Text = "Editar combo";
            combo.IdProducto = existente.IdProducto;
            combo.Nombre = existente.Nombre;
            combo.Precio = existente.Precio;
            combo.Activo = existente.Activo;
            foreach (ComponenteCombo c in existente.Componentes)
                combo.Componentes.Add(new ComponenteCombo(c.Producto, c.Cantidad));

            txtNombre.Text = combo.Nombre;
            nudPrecio.Value = Math.Min(combo.Precio, nudPrecio.Maximum);
            chkActivo.Checked = combo.Activo;
        }

        MostrarComponentes();
    }

    private void ConfigurarTabla()
    {
        dgvComponentes.EnableHeadersVisualStyles = false;
        dgvComponentes.ColumnHeadersDefaultCellStyle.BackColor = Tema.Secundario;
        dgvComponentes.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.Secundario;
        dgvComponentes.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Texto;
        dgvComponentes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
        dgvComponentes.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvComponentes.ColumnHeadersHeight = Tema.E(28);
        dgvComponentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgvComponentes.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvComponentes.DefaultCellStyle.ForeColor = Tema.Texto;
        dgvComponentes.DefaultCellStyle.BackColor = Color.White;
        dgvComponentes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 224);   // verde muy suave
        dgvComponentes.DefaultCellStyle.SelectionForeColor = Tema.Texto;
        dgvComponentes.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvComponentes.RowTemplate.Height = Tema.E(28);
        dgvComponentes.GridColor = Tema.BordePanel;

        // Filas alternas: una blanca y una crema claro
        dgvComponentes.AlternatingRowsDefaultCellStyle.BackColor = Tema.FilaAlterna;
        dgvComponentes.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 224);

        foreach (DataGridViewColumn columna in new DataGridViewColumn[] { colCantidad, colPrecio, colSubtotal })
        {
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            columna.DefaultCellStyle.Font = new Font("Consolas", 9.5F);
            columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    // El ComboBox muestra "Nombre — RD$ 225.00" en vez del texto largo de ToString()
    private void cboProducto_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Producto p)
            e.Value = $"{p.Nombre} — RD$ {p.Precio.ToString("N2", culturaRD)}";
    }

    // Agrega el producto elegido; si ya estaba en el combo, solo le suma la cantidad
    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        if (cboProducto.SelectedItem == null) return;
        Producto elegido = (Producto)cboProducto.SelectedItem;
        int cantidad = (int)nudCantidad.Value;

        // Si ese producto ya estaba en el combo, solo se le suma la cantidad
        ComponenteCombo? yaEsta = null;
        foreach (ComponenteCombo c in combo.Componentes)
        {
            if (c.Producto.IdProducto == elegido.IdProducto)
                yaEsta = c;
        }

        if (yaEsta != null)
            yaEsta.Cantidad += cantidad;
        else
            combo.Componentes.Add(new ComponenteCombo(elegido, cantidad));

        nudCantidad.Value = 1;
        LimpiarMensaje();
        MostrarComponentes();
    }

    // Clic en la columna "Quitar" de una fila
    private void dgvComponentes_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colQuitar.Index) return;

        combo.Componentes.RemoveAt(e.RowIndex);
        MostrarComponentes();
    }

    // Pinta la tabla con lo que lleva el combo y recalcula el ahorro
    private void MostrarComponentes()
    {
        dgvComponentes.Rows.Clear();
        foreach (ComponenteCombo c in combo.Componentes)
        {
            dgvComponentes.Rows.Add(
                c.Producto.Nombre,
                c.Cantidad.ToString(),
                c.Producto.Precio.ToString("N2", culturaRD),
                (c.Producto.Precio * c.Cantidad).ToString("N2", culturaRD),
                "Quitar");
        }
        dgvComponentes.ClearSelection();
        ActualizarCalculo();
    }

    // "Por separado RD$ 300.00 · Combo RD$ 270.00 · Ahorro RD$ 30.00"
    private void ActualizarCalculo()
    {
        decimal separado = combo.PrecioPorSeparado;
        decimal precio = nudPrecio.Value;
        decimal ahorro = separado - precio;

        lblCalculo.Text = $"Por separado RD$ {separado.ToString("N2", culturaRD)}   ·   " +
                          $"Combo RD$ {precio.ToString("N2", culturaRD)}   ·   " +
                          $"Ahorro RD$ {ahorro.ToString("N2", culturaRD)}";

        // Verde si el cliente ahorra; rojo si el combo sale igual o más caro
        if (ahorro > 0)
            lblCalculo.ForeColor = Tema.Oliva;
        else
            lblCalculo.ForeColor = Tema.Error;
    }

    private void nudPrecio_ValueChanged(object? sender, EventArgs e)
    {
        ActualizarCalculo();
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        combo.Nombre = txtNombre.Text;
        combo.Precio = nudPrecio.Value;
        combo.Activo = chkActivo.Checked;

        btnGuardar.Enabled = false;
        try
        {
            // Las reglas (2 productos, sin combos dentro, más barato) las revisa GestorProductos
            ResultadoOperacion resultado = await gestor.GuardarAsync(combo);
            if (!resultado.Exito)
            {
                MostrarMensaje(resultado.Mensaje);
                return;
            }

            NombreGuardado = combo.Nombre.Trim();
            MensajeResultado = resultado.Mensaje;
            DialogResult = DialogResult.OK;   // cierra la ventana y avisa que se guardó
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Armar combo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGuardar.Enabled = true;
        }
    }

    private void MostrarMensaje(string mensaje)
    {
        lblMensaje.Text = mensaje;
        nombreConError = mensaje.Contains("nombre", StringComparison.OrdinalIgnoreCase) || mensaje.StartsWith("Ya existe");
        pnlNombre.Invalidate();
    }

    private void LimpiarMensaje()
    {
        lblMensaje.Text = string.Empty;
        nombreConError = false;
        pnlNombre.Invalidate();
    }

    private void txtNombre_TextChanged(object? sender, EventArgs e)
    {
        if (nombreConError) LimpiarMensaje();
    }

    // Borde de 1 px de la caja del nombre (igual que en el login)
    private void pnlNombre_Paint(object? sender, PaintEventArgs e)
    {
        Tema.DibujarBordeCampo(pnlNombre, e.Graphics, nombreConError);
    }

    private void pnlNombre_Click(object? sender, EventArgs e)
    {
        txtNombre.Focus();
    }

    private void txtNombre_FocoCambio(object? sender, EventArgs e)
    {
        pnlNombre.Invalidate();
    }
}
