using System.Globalization;
using CapaNegocios;

namespace CapaPresentacion;

// TODO: Arquitectura en capas - Formulario de CapaPresentacion; solo muestra y pide datos, las reglas están en GestorProductos
// TODO: Menú - Pantalla del administrador: crear productos, cambiar precios y reponer las porciones del día
public partial class FrmProductos : Form
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly GestorProductos gestor = new GestorProductos();

    private List<Producto> todos = new List<Producto>();   // el menú completo, como vino de la base
    private Producto? seleccionado = null;                 // null = se está creando un producto nuevo
    private bool llenandoTabla = false;                    // evita que la tabla cambie la ficha mientras se llena
    private bool nombreConError = false;                   // pinta de rojo el borde del nombre

    public FrmProductos()
    {
        InitializeComponent();
        ConfigurarTabla();
        LlenarCombos();
        LimpiarFicha();
    }

    private async void FrmProductos_Load(object? sender, EventArgs e)
    {
        await CargarAsync();
    }

    // TODO: Llamadas asíncronas - Trae el menú de la base sin congelar la pantalla
    // TODO: Captura de error (try-catch) - Si la base falla se avisa con un mensaje, el programa no se cae
    private async Task CargarAsync(string? nombreSeleccionar = null)
    {
        try
        {
            UseWaitCursor = true;
            todos = await gestor.ObtenerTodosAsync();
            MostrarLista(nombreSeleccionar);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, $"{ex.Message}\n\nRevise que SQL Server esté encendido.",
                "Menú y porciones", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    // Llena los ComboBox con los valores de los enums
    private void LlenarCombos()
    {
        cboFiltroCategoria.Items.Add("Todas las categorías");
        foreach (CategoriaProducto categoria in Enum.GetValues<CategoriaProducto>())
        {
            cboFiltroCategoria.Items.Add(categoria);
            if (categoria != CategoriaProducto.Combo)        // los combos se arman con su propia ventana
                cboCategoria.Items.Add(categoria);
        }

        foreach (TipoProducto tipo in Enum.GetValues<TipoProducto>())
        {
            if (tipo != TipoProducto.Combo)
                cboTipo.Items.Add(tipo);
        }

        cboFiltroCategoria.SelectedIndex = 0;
    }

    // TODO: Atributo propio - El ComboBox muestra la [Etiqueta] del enum ("Comida preparada") y no el nombre pegado
    private void Combo_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Enum valor)
            e.Value = valor.ObtenerEtiqueta();
    }

    // Colores y letras de la tabla, con la misma paleta de todo el sistema
    private void ConfigurarTabla()
    {
        dgvProductos.EnableHeadersVisualStyles = false;
        dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Tema.Secundario;
        dgvProductos.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.Secundario;
        dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Texto;
        dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
        dgvProductos.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvProductos.ColumnHeadersHeight = Tema.E(28);
        dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgvProductos.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvProductos.DefaultCellStyle.ForeColor = Tema.Texto;
        dgvProductos.DefaultCellStyle.BackColor = Color.White;
        dgvProductos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 224);   // verde muy suave
        dgvProductos.DefaultCellStyle.SelectionForeColor = Tema.Texto;
        dgvProductos.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvProductos.RowTemplate.Height = Tema.E(28);
        dgvProductos.GridColor = Tema.BordePanel;

        // Filas alternas: una blanca y una crema claro
        dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = Tema.FilaAlterna;
        dgvProductos.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 224);

        // Los números van a la derecha y con letra Consolas, como en una caja registradora
        foreach (DataGridViewColumn columna in new[] { colPrecio, colDisponible })
        {
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            columna.DefaultCellStyle.Font = new Font("Consolas", 9.5F);
            columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        colPrecio.DefaultCellStyle.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
        colPrecio.DefaultCellStyle.ForeColor = Tema.Acento;              // el dinero va en verde
        colPrecio.DefaultCellStyle.SelectionForeColor = Tema.Acento;
        colEstado.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
    }

    // Llena la tabla con lo que coincide con la búsqueda, la categoría y la casilla de inactivos
    private void MostrarLista(string? nombreSeleccionar = null)
    {
        // Categoría elegida en el filtro; si eligieron "Todas", queda null
        CategoriaProducto? categoria = null;
        if (cboFiltroCategoria.SelectedItem is CategoriaProducto elegida)
            categoria = elegida;
        List<Producto> visibles = gestor.Filtrar(todos, txtBuscar.Text, categoria);

        // Lambda para filtrar: se queda con cada producto p que esté activo (en el menú)
        if (!chkInactivos.Checked)
            visibles = visibles.FindAll(p => p.Activo);

        llenandoTabla = true;
        dgvProductos.Rows.Clear();
        foreach (Producto p in visibles)
        {
            string estado = p.Estado;            // Disponible, Por agotarse o Agotado
            if (!p.Activo)
                estado = "Fuera del menú";

            int indice = dgvProductos.Rows.Add(
                p.Nombre,
                p.Categoria.ObtenerEtiqueta(),
                p.Tipo.ObtenerEtiqueta(),
                p.Precio.ToString("N2", culturaRD),
                p.Disponible.ToString(),
                estado);

            DataGridViewRow fila = dgvProductos.Rows[indice];
            fila.Tag = p;   // cada fila guarda su objeto Producto
            PintarFila(fila, p);
        }
        dgvProductos.ClearSelection();
        dgvProductos.CurrentCell = null;
        llenandoTabla = false;

        ActualizarResumen(visibles.Count);

        // Vuelve a marcar el producto que se estaba editando (o el que se acaba de guardar)
        string? buscado = nombreSeleccionar;
        if (buscado == null && seleccionado != null)
            buscado = seleccionado.Nombre;
        if (buscado == null) return;

        foreach (DataGridViewRow fila in dgvProductos.Rows)
        {
            if (fila.Tag is Producto p && string.Equals(p.Nombre, buscado, StringComparison.CurrentCultureIgnoreCase))
            {
                dgvProductos.CurrentCell = fila.Cells[0];   // esto dispara SelectionChanged y carga la ficha
                return;
            }
        }

        LimpiarFicha();   // ya no aparece en la lista (por el filtro o porque se sacó del menú)
    }

    // Color del estado: rojo agotado, ámbar por agotarse, verde disponible; gris si está fuera del menú
    private static void PintarFila(DataGridViewRow fila, Producto p)
    {
        DataGridViewCell estado = fila.Cells["colEstado"];

        if (!p.Activo)
        {
            Color apagado = Color.FromArgb(150, 145, 138);
            fila.DefaultCellStyle.ForeColor = apagado;
            estado.Style.ForeColor = apagado;
            fila.Cells["colPrecio"].Style.ForeColor = apagado;   // fuera del menú: el precio también se apaga
        }
        else if (p.Agotado)
            estado.Style.ForeColor = Tema.Error;
        else if (p.QuedanPocas)
            estado.Style.ForeColor = Tema.Ambar;
        else
            estado.Style.ForeColor = Tema.Oliva;
    }

    private void ActualizarResumen(int mostrados)
    {
        int enMenu = 0, agotados = 0, porAgotarse = 0;
        foreach (Producto p in todos)
        {
            if (!p.Activo) continue;
            enMenu++;
            if (p.Agotado) agotados++;
            else if (p.QuedanPocas) porAgotarse++;
        }

        lblMostrando.Text = mostrados.ToString();
        lblEnMenu.Text = enMenu.ToString();
        lblAgotados.Text = agotados.ToString();
        if (agotados > 0)
            lblAgotados.ForeColor = Tema.Error;
        else
            lblAgotados.ForeColor = Tema.Texto;
        lblPorAgotarse.Text = porAgotarse.ToString();
        if (porAgotarse > 0)
            lblPorAgotarse.ForeColor = Tema.Ambar;
        else
            lblPorAgotarse.ForeColor = Tema.Texto;
    }

    // Cualquier cambio en la búsqueda, la categoría o la casilla vuelve a filtrar la tabla
    private void Filtros_Cambiaron(object? sender, EventArgs e)
    {
        MostrarLista();
    }

    private void dgvProductos_SelectionChanged(object? sender, EventArgs e)
    {
        if (llenandoTabla || dgvProductos.SelectedRows.Count == 0) return;

        if (dgvProductos.SelectedRows[0].Tag is Producto p)
            CargarFicha(p);
    }

    // Pasa los datos del producto elegido a la ficha de la derecha
    private void CargarFicha(Producto p)
    {
        seleccionado = p;

        txtNombre.Text = p.Nombre;
        nudPrecio.Value = Math.Min(p.Precio, nudPrecio.Maximum);
        nudDisponible.Value = Math.Min(p.Disponible, (int)nudDisponible.Maximum);
        chkActivo.Checked = p.Activo;

        if (p is Combo combo)
        {
            // El combo se ve aquí, pero se cambia en su propia ventana (botón Editar combo)
            grpFicha.Text = "Combo";
            lblFichaAyuda.Text = $"Lleva: {combo.Contenido}";
            cboCategoria.SelectedIndex = -1;
            cboTipo.SelectedIndex = -1;
            lblMedida.Text = combo.Medida;
            btnArmarCombo.Text = "Editar combo…";
        }
        else
        {
            grpFicha.Text = "Editar producto";
            lblFichaAyuda.Text = "Cambie los datos y pulse Guardar.";
            cboCategoria.SelectedItem = p.Categoria;
            cboTipo.SelectedItem = p.Tipo;
            btnArmarCombo.Text = "Armar combo nuevo…";
        }

        bool esCombo = p is Combo;
        HabilitarFicha(!esCombo);   // los combos se editan en su propia ventana
        btnDesactivar.Enabled = p.Activo;
        LimpiarMensaje();
    }

    // Activa o bloquea los campos de la ficha (con un combo se bloquean)
    private void HabilitarFicha(bool habilitar)
    {
        txtNombre.Enabled = habilitar;
        cboCategoria.Enabled = habilitar;
        cboTipo.Enabled = habilitar;
        nudPrecio.Enabled = habilitar;
        nudDisponible.Enabled = habilitar;
        chkActivo.Enabled = habilitar;
        btnGuardar.Enabled = habilitar;
    }

    // Deja la ficha vacía para crear un producto nuevo
    private void LimpiarFicha()
    {
        seleccionado = null;
        grpFicha.Text = "Nuevo producto";
        lblFichaAyuda.Text = "Complete los datos y pulse Guardar.";

        txtNombre.Clear();
        cboCategoria.SelectedIndex = 0;
        cboTipo.SelectedIndex = 0;
        nudPrecio.Value = 0;
        nudDisponible.Value = 0;
        chkActivo.Checked = true;

        HabilitarFicha(true);
        btnArmarCombo.Text = "Armar combo nuevo…";
        btnDesactivar.Enabled = false;
        LimpiarMensaje();
    }

    // Cambia "porciones" por "unidades" según el tipo elegido (polimorfismo: lo responde la clase hija)
    private void cboTipo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboTipo.SelectedItem is TipoProducto tipo)
            lblMedida.Text = Producto.Crear(tipo).Medida;
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        dgvProductos.ClearSelection();
        LimpiarFicha();
        txtNombre.Focus();
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (seleccionado is Combo) return;   // los combos se guardan desde su ventana

        if (cboTipo.SelectedItem == null || cboCategoria.SelectedItem == null)
            return;
        TipoProducto tipo = (TipoProducto)cboTipo.SelectedItem;
        CategoriaProducto categoria = (CategoriaProducto)cboCategoria.SelectedItem;

        // TODO: Polimorfismo - Se crea la hija que corresponde al tipo elegido
        Producto p = Producto.Crear(tipo);
        if (seleccionado != null)
            p.IdProducto = seleccionado.IdProducto;   // se está editando uno que ya existe
        else
            p.IdProducto = 0;                         // 0 = nuevo
        p.Nombre = txtNombre.Text;
        p.Categoria = categoria;
        p.Precio = nudPrecio.Value;
        p.Disponible = (int)nudDisponible.Value;
        p.Activo = chkActivo.Checked;

        btnGuardar.Enabled = false;
        try
        {
            ResultadoOperacion resultado = await gestor.GuardarAsync(p);
            if (!resultado.Exito)
            {
                MostrarMensaje(resultado.Mensaje, true);
                return;
            }

            await CargarAsync(p.Nombre.Trim());
            MostrarMensaje(resultado.Mensaje, false);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Menú y porciones", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGuardar.Enabled = true;
        }
    }

    // Abre la ventana del combo: para editar el combo elegido o para armar uno nuevo
    private async void btnArmarCombo_Click(object? sender, EventArgs e)
    {
        Combo? existente = seleccionado as Combo;

        using FrmCombo ventana = new FrmCombo(todos, existente);
        if (ventana.ShowDialog(this) != DialogResult.OK) return;

        await CargarAsync(ventana.NombreGuardado);
        MostrarMensaje(ventana.MensajeResultado, false);
    }

    // Saca el producto del menú, pidiendo confirmación primero
    private async void btnDesactivar_Click(object? sender, EventArgs e)
    {
        if (seleccionado == null) return;

        DialogResult respuesta = MessageBox.Show(this,
            $"¿Sacar \"{seleccionado.Nombre}\" del menú?\n\nLa cajera ya no lo verá en la Caja. " +
            "Para volver a ponerlo, márquelo como disponible en el menú y guarde.",
            "Sacar del menú", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (respuesta != DialogResult.Yes) return;

        try
        {
            ResultadoOperacion resultado = await gestor.DesactivarAsync(seleccionado);
            await CargarAsync();
            MostrarMensaje(resultado.Mensaje, !resultado.Exito);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Menú y porciones", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Mensaje debajo de la ficha: rojo si es error, verde si salió bien
    private void MostrarMensaje(string mensaje, bool esError)
    {
        lblMensaje.Text = mensaje;
        if (esError)
            lblMensaje.ForeColor = Tema.Error;
        else
            lblMensaje.ForeColor = Tema.Oliva;

        // Si el error es del nombre (vacío, muy largo o repetido), su borde se pone rojo
        nombreConError = esError &&
            (mensaje.Contains("nombre", StringComparison.OrdinalIgnoreCase) || mensaje.StartsWith("Ya existe"));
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

    // Borde hundido de las cajas de texto (igual que en el login)
    private void pnlCampo_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Panel panel)
            Tema.DibujarBordeCampo(panel, e.Graphics, panel == pnlNombre && nombreConError);
    }

    // Al hacer clic en el borde de la caja, el cursor entra al TextBox
    private void pnlCampo_Click(object? sender, EventArgs e)
    {
        if (sender is Panel panel && panel.Controls.Count > 0)
            panel.Controls[0].Focus();
    }

    // Al entrar o salir de una caja se repinta su borde (verde con el foco)
    private void txtCampo_FocoCambio(object? sender, EventArgs e)
    {
        pnlNombre.Invalidate();
        pnlBuscar.Invalidate();
    }

    // Los números del resumen se ven como campos hundidos (de solo lectura)
    private void lblValor_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Label etiqueta)
            Tema.DibujarBordeCampo(etiqueta, e.Graphics, false);
    }

    // Solo deja escribir letras (con tildes y ñ), espacios y teclas como Borrar
    private void txtSoloLetras_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            e.Handled = true;   // la tecla no se escribe
    }
}
