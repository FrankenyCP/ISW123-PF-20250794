using CapaNegocios;

namespace CapaPresentacion;

// TODO: Arquitectura en capas - Pantalla de CapaPresentacion; las reglas están en GestorUsuarios
// TODO: Usuarios - El administrador crea cajeros, cambia contraseñas y desactiva a quien ya no trabaja
public partial class FrmUsuarios : Form
{
    private readonly GestorUsuarios gestor = new GestorUsuarios();
    private List<Usuario> todos = new List<Usuario>();
    private Usuario? seleccionado = null;      // null = se está creando uno nuevo
    private bool llenandoTabla = false;
    private Panel? campoConError = null;       // la caja que se pinta de rojo

    public FrmUsuarios()
    {
        InitializeComponent();
        ConfigurarTabla();

        foreach (RolUsuario rol in Enum.GetValues<RolUsuario>())
            cboRol.Items.Add(rol);

        LimpiarFicha();
    }

    private async void FrmUsuarios_Load(object? sender, EventArgs e)
    {
        await CargarAsync();
    }

    // TODO: Llamadas asíncronas - Trae los usuarios sin congelar la pantalla
    private async Task CargarAsync(string? usuarioSeleccionar = null)
    {
        try
        {
            UseWaitCursor = true;
            todos = await gestor.ObtenerTodosAsync();
            MostrarLista(usuarioSeleccionar);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, $"{ex.Message}\n\nRevise que SQL Server esté encendido.",
                "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void ConfigurarTabla()
    {
        dgvUsuarios.EnableHeadersVisualStyles = false;
        dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Tema.Secundario;
        dgvUsuarios.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.Secundario;
        dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Texto;
        dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
        dgvUsuarios.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvUsuarios.ColumnHeadersHeight = Tema.E(28);
        dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgvUsuarios.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvUsuarios.DefaultCellStyle.ForeColor = Tema.Texto;
        dgvUsuarios.DefaultCellStyle.BackColor = Color.White;
        dgvUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 224);   // verde muy suave
        dgvUsuarios.DefaultCellStyle.SelectionForeColor = Tema.Texto;
        dgvUsuarios.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgvUsuarios.RowTemplate.Height = Tema.E(28);
        dgvUsuarios.GridColor = Tema.BordePanel;

        // Filas alternas: una blanca y una crema claro
        dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Tema.FilaAlterna;
        dgvUsuarios.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 224);

        colUsuario.DefaultCellStyle.Font = new Font("Consolas", 9.5F);
        colEstado.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
    }

    // Llena la tabla con lo que coincide con la búsqueda (sin importar mayúsculas)
    private void MostrarLista(string? usuarioSeleccionar = null)
    {
        string buscado = txtBuscar.Text.Trim();

        llenandoTabla = true;
        dgvUsuarios.Rows.Clear();
        foreach (Usuario u in todos)
        {
            if (!chkInactivos.Checked && !u.Activo) continue;
            if (buscado.Length > 0
                && !u.NombreCompleto.Contains(buscado, StringComparison.CurrentCultureIgnoreCase)
                && !u.NombreUsuario.Contains(buscado, StringComparison.CurrentCultureIgnoreCase))
                continue;

            string nombre = u.NombreCompleto;
            if (u.IdUsuario == Sesion.IdUsuario)
                nombre += " (usted)";   // el que está usando el sistema

            string estado;
            Color colorEstado;
            if (!u.Activo)
            {
                estado = "Desactivado";
                colorEstado = Tema.Error;
            }
            else if (u.DebeCambiarClave)
            {
                estado = "Clave temporal";
                colorEstado = Tema.Ambar;
            }
            else
            {
                estado = "Activo";
                colorEstado = Tema.Oliva;
            }

            int indice = dgvUsuarios.Rows.Add(nombre, u.NombreUsuario, u.Rol.ToString(), estado);

            DataGridViewRow fila = dgvUsuarios.Rows[indice];
            fila.Tag = u;
            fila.Cells[colEstado.Index].Style.ForeColor = colorEstado;
            if (!u.Activo)
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(150, 145, 138);
        }
        dgvUsuarios.ClearSelection();
        dgvUsuarios.CurrentCell = null;
        llenandoTabla = false;

        int activos = 0;
        int administradores = 0;
        foreach (Usuario u in todos)
        {
            if (u.Activo)
                activos++;
            if (u.Activo && u.Rol == RolUsuario.Administrador)
                administradores++;
        }
        lblActivos.Text = activos.ToString();
        lblAdmins.Text = administradores.ToString();
        lblDesactivados.Text = (todos.Count - activos).ToString();

        // Vuelve a marcar el que se estaba editando o el que se acaba de guardar
        string? buscadoUsuario = usuarioSeleccionar;
        if (buscadoUsuario == null && seleccionado != null)
            buscadoUsuario = seleccionado.NombreUsuario;
        if (buscadoUsuario == null) return;

        foreach (DataGridViewRow fila in dgvUsuarios.Rows)
        {
            if (fila.Tag is Usuario u && string.Equals(u.NombreUsuario, buscadoUsuario, StringComparison.OrdinalIgnoreCase))
            {
                dgvUsuarios.CurrentCell = fila.Cells[0];
                return;
            }
        }
        LimpiarFicha();
    }

    private void Filtros_Cambiaron(object? sender, EventArgs e)
    {
        MostrarLista();
    }

    private void dgvUsuarios_SelectionChanged(object? sender, EventArgs e)
    {
        if (llenandoTabla || dgvUsuarios.SelectedRows.Count == 0) return;
        if (dgvUsuarios.SelectedRows[0].Tag is Usuario u)
            CargarFicha(u);
    }

    // Pasa los datos del usuario elegido a la ficha
    private void CargarFicha(Usuario u)
    {
        seleccionado = u;
        grpFicha.Text = "Editar usuario";
        if (u.IdUsuario == Sesion.IdUsuario)
            lblFichaAyuda.Text = "Deje la contraseña vacía para no cambiarla.";
        else
            lblFichaAyuda.Text = "Una contraseña nueva será temporal.";
        txtNombre.Text = u.NombreCompleto;
        txtUsuario.Text = u.NombreUsuario;
        cboRol.SelectedItem = u.Rol;
        txtContrasena.Clear();
        txtConfirmar.Clear();
        chkActivo.Checked = u.Activo;
        lblContrasena.Text = "Contraseña nueva (opcional)";
        btnDesactivar.Enabled = u.Activo && u.IdUsuario != Sesion.IdUsuario;
        LimpiarMensaje();
    }

    // Ficha vacía para un usuario nuevo
    private void LimpiarFicha()
    {
        seleccionado = null;
        grpFicha.Text = "Nuevo usuario";
        lblFichaAyuda.Text = "Contraseña temporal: la cambiará al entrar.";
        txtNombre.Clear();
        txtUsuario.Clear();
        cboRol.SelectedItem = RolUsuario.Cajero;
        txtContrasena.Clear();
        txtConfirmar.Clear();
        chkActivo.Checked = true;
        lblContrasena.Text = "Contraseña (mínimo 6 caracteres)";
        btnDesactivar.Enabled = false;
        LimpiarMensaje();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        dgvUsuarios.ClearSelection();
        LimpiarFicha();
        txtNombre.Focus();
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (cboRol.SelectedItem == null) return;
        RolUsuario rol = (RolUsuario)cboRol.SelectedItem;

        int idUsuario = 0;                        // 0 = nuevo
        if (seleccionado != null)
            idUsuario = seleccionado.IdUsuario;   // se está editando uno que ya existe

        Usuario u = new Usuario
        {
            IdUsuario = idUsuario,
            NombreCompleto = txtNombre.Text,
            NombreUsuario = txtUsuario.Text,
            Rol = rol,
            Activo = chkActivo.Checked
        };

        btnGuardar.Enabled = false;
        try
        {
            // Las reglas (usuario válido, contraseña segura, un administrador activo) las revisa GestorUsuarios
            ResultadoOperacion resultado = await gestor.GuardarAsync(u, txtContrasena.Text, txtConfirmar.Text, todos);
            if (!resultado.Exito)
            {
                MostrarMensaje(resultado.Mensaje, true);
                return;
            }

            await CargarAsync(u.NombreUsuario.Trim().ToLower());
            MostrarMensaje(resultado.Mensaje, false);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGuardar.Enabled = true;
        }
    }

    private async void btnDesactivar_Click(object? sender, EventArgs e)
    {
        if (seleccionado == null) return;

        DialogResult respuesta = MessageBox.Show(this,
            $"¿Desactivar a {seleccionado.NombreCompleto}?\n\nYa no podrá entrar al sistema, pero sus ventas se conservan. " +
            "Para volver a activarlo, marque \"Puede entrar al sistema\" y guarde.",
            "Desactivar usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        try
        {
            ResultadoOperacion resultado = await gestor.DesactivarAsync(seleccionado, todos);
            if (resultado.Exito)
                await CargarAsync();
            MostrarMensaje(resultado.Mensaje, !resultado.Exito);
        }
        catch (ErrorConexionException ex)
        {
            MessageBox.Show(this, ex.Message, "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Mensaje debajo de la ficha; si es error, se pinta de rojo la caja que tiene el problema
    private void MostrarMensaje(string mensaje, bool esError)
    {
        lblMensaje.Text = mensaje;
        if (esError)
            lblMensaje.ForeColor = Tema.Error;
        else
            lblMensaje.ForeColor = Tema.Oliva;

        // Se marca en rojo el campo del que habla el mensaje de error
        campoConError = null;
        if (esError)
        {
            if (mensaje.Contains("nombre completo", StringComparison.OrdinalIgnoreCase))
                campoConError = pnlNombre;
            else if (mensaje.Contains("confirmación", StringComparison.OrdinalIgnoreCase))
                campoConError = pnlConfirmar;
            else if (mensaje.Contains("contraseña", StringComparison.OrdinalIgnoreCase))
                campoConError = pnlContrasena;
            else if (mensaje.Contains("usuario", StringComparison.OrdinalIgnoreCase))
                campoConError = pnlUsuario;
        }
        RepintarCampos();
    }

    private void LimpiarMensaje()
    {
        lblMensaje.Text = string.Empty;
        campoConError = null;
        RepintarCampos();
    }

    private void txtCampo_TextChanged(object? sender, EventArgs e)
    {
        if (campoConError != null) LimpiarMensaje();
    }

    private void RepintarCampos()
    {
        pnlNombre.Invalidate();
        pnlUsuario.Invalidate();
        pnlContrasena.Invalidate();
        pnlConfirmar.Invalidate();
        pnlBuscar.Invalidate();
    }

    // ---------- Dibujo ----------

    private void pnlCampo_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Panel panel)
            Tema.DibujarBordeCampo(panel, e.Graphics, panel == campoConError);
    }

    private void pnlCampo_Click(object? sender, EventArgs e)
    {
        if (sender is Panel panel && panel.Controls.Count > 0)
            panel.Controls[0].Focus();
    }

    private void txtCampo_FocoCambio(object? sender, EventArgs e)
    {
        RepintarCampos();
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
