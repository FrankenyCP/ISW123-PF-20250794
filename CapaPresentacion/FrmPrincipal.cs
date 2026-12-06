using System.Globalization;
using CapaNegocios;

namespace CapaPresentacion;

// TODO: Formulario principal - Ventana que queda abierta mientras se usa el sistema; las demás pantallas se abren dentro de ella
// TODO: Arquitectura en capas - Formulario de CapaPresentacion; consulta la Sesion (CapaNegocios) para saber quién entró
public partial class FrmPrincipal : Form
{
    // Formato dominicano para la fecha y la hora
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");

    // Botón del menú que está seleccionado (se pinta verde)
    private Button? botonActivo = null;

    // La Caja se crea una sola vez y se guarda: si se va a otra pantalla, el pedido a medias no se pierde
    private FrmCaja? caja = null;

    // La Caja está a la vista ahora mismo
    private bool CajaVisible => caja != null && pnlArea.Controls.Contains(caja);

    public FrmPrincipal()
    {
        InitializeComponent();
        ssEstado.Renderer = new RenderizadorPlano();
        AplicarSesion();
        ActualizarReloj();
        tmrReloj.Start();
    }

    // TODO: Login - Muestra quién entró y esconde las opciones que un cajero no puede usar
    private void AplicarSesion()
    {
        Text = $"Cafetería Universitaria — {Sesion.NombreCompleto}";
        tslUsuario.Text = $"Usuario: {Sesion.NombreCompleto} ({Sesion.Rol})";

        bool esAdministrador = Sesion.EsAdministrador;
        btnProductos.Visible = esAdministrador;
        btnUsuarios.Visible = esAdministrador;
        btnCierre.Visible = esAdministrador;

        // Cada cajero empieza con su propia Caja (pedido vacío)
        if (caja != null)
        {
            pnlArea.Controls.Remove(caja);
            caja.Dispose();
            caja = null;
        }

        btnCaja_Click(btnCaja, EventArgs.Empty);   // siempre empieza en la Caja
    }

    // Pinta de verde la opción elegida y cambia el título de arriba
    private void SeleccionarOpcion(Button boton, string titulo)
    {
        if (botonActivo != null)
            botonActivo.BackColor = Tema.Encabezado;

        boton.BackColor = Tema.Acento;
        botonActivo = boton;
        lblSeccion.Text = titulo;
    }

    // TODO: Formulario principal - Abre otra pantalla DENTRO del área de trabajo, sin abrir ventanas aparte
    private void AbrirEnArea(Form formulario)
    {
        foreach (Control anterior in pnlArea.Controls.Cast<Control>().ToList())
        {
            pnlArea.Controls.Remove(anterior);
            if (anterior != lblPendiente && anterior != caja) anterior.Dispose();   // la Caja no se destruye
        }

        formulario.TopLevel = false;
        formulario.FormBorderStyle = FormBorderStyle.None;
        formulario.Dock = DockStyle.Fill;
        pnlArea.Controls.Add(formulario);
        formulario.Show();
    }

    // Mientras no exista la pantalla, se muestra un aviso
    private void MostrarPendiente(string nombre)
    {
        foreach (Control anterior in pnlArea.Controls.Cast<Control>().ToList())
        {
            pnlArea.Controls.Remove(anterior);
            if (anterior != lblPendiente && anterior != caja) anterior.Dispose();   // la Caja no se destruye
        }

        lblPendiente.Text = $"{nombre}: pantalla en construcción.";
        pnlArea.Controls.Add(lblPendiente);
    }

    private async void btnCaja_Click(object? sender, EventArgs e)
    {
        SeleccionarOpcion(btnCaja, "Caja");

        if (caja == null)
        {
            caja = new FrmCaja();
            AbrirEnArea(caja);
        }
        else if (!CajaVisible)
        {
            AbrirEnArea(caja);              // vuelve con el mismo pedido que tenía
            await caja.AlVolverAsync();     // y trae las porciones al día si no hay pedido a medias
        }
    }

    private void btnPedidos_Click(object? sender, EventArgs e)
    {
        SeleccionarOpcion(btnPedidos, "Pedidos del día");
        AbrirEnArea(new FrmPedidos());
    }

    private void btnProductos_Click(object? sender, EventArgs e)
    {
        SeleccionarOpcion(btnProductos, "Menú y porciones");
        AbrirEnArea(new FrmProductos());
    }

    private void btnUsuarios_Click(object? sender, EventArgs e)
    {
        SeleccionarOpcion(btnUsuarios, "Usuarios");
        AbrirEnArea(new FrmUsuarios());
    }

    private void btnCierre_Click(object? sender, EventArgs e)
    {
        SeleccionarOpcion(btnCierre, "Cierre del día");
        AbrirEnArea(new FrmCierre());
    }

    // TODO: Login - Cambio de cajero: cierra la sesión y vuelve a pedir usuario y contraseña, sin cerrar el sistema
    private void btnCambiarCajero_Click(object? sender, EventArgs e)
    {
        if (HayPedidoSinTerminar()) return;

        DialogResult respuesta = MessageBox.Show(this,
            $"¿Cerrar la sesión de {Sesion.NombreCompleto} para que entre otro usuario?",
            "Cambiar cajero", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (respuesta != DialogResult.Yes) return;

        CerrarSesionYPedirLogin();
    }

    // Cierre de turno: el cajero cuadra el efectivo de sus ventas y después se cierra su sesión
    private void btnCerrarTurno_Click(object? sender, EventArgs e)
    {
        if (HayPedidoSinTerminar()) return;

        using (FrmCuadre cuadre = new FrmCuadre())
        {
            if (cuadre.ShowDialog(this) != DialogResult.OK) return;
        }

        CerrarSesionYPedirLogin();
    }

    // Cierra la sesión actual y vuelve a pedir usuario y contraseña
    private void CerrarSesionYPedirLogin()
    {
        Sesion.Cerrar();
        Hide();

        using (FrmLogin login = new FrmLogin())
        {
            if (login.ShowDialog() == DialogResult.OK)
            {
                AplicarSesion();
                Show();
            }
            else
            {
                Close();   // si cancelan el login, el sistema se cierra en orden
            }
        }
    }

    private void btnSalir_Click(object? sender, EventArgs e)
    {
        if (HayPedidoSinTerminar()) return;

        DialogResult respuesta = MessageBox.Show(this, "¿Desea salir del sistema?",
            "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (respuesta == DialogResult.Yes)
            Close();
    }

    // RN4: no se puede cambiar de cajero ni salir con un pedido abierto
    private bool HayPedidoSinTerminar()
    {
        if (caja == null || !caja.TienePedidoEnCurso) return false;

        MessageBox.Show(this, "Hay un pedido sin cobrar en la Caja.\n\nCóbrelo o cancélelo antes de continuar.",
            "Pedido abierto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        btnCaja_Click(btnCaja, EventArgs.Empty);
        return true;
    }

    // Atajos de teclado: F2 abre la Caja o empieza un pedido nuevo; F5 cobra
    private void FrmPrincipal_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F2)
        {
            if (CajaVisible) caja!.NuevoPedido();
            else btnCaja_Click(btnCaja, EventArgs.Empty);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.F5 && CajaVisible)
        {
            _ = caja!.CobrarAsync();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void tmrReloj_Tick(object? sender, EventArgs e)
    {
        ActualizarReloj();
    }

    // Reloj de la barra de estado y fecha larga del título, en formato dominicano
    private void ActualizarReloj()
    {
        DateTime ahora = DateTime.Now;
        tslReloj.Text = ahora.ToString("dd/MM/yyyy  hh:mm tt", culturaRD);
        lblFecha.Text = ahora.ToString("dddd, d 'de' MMMM 'de' yyyy", culturaRD);
    }

    // Línea fina debajo del título de la sección
    private void pnlTitulo_Paint(object? sender, PaintEventArgs e)
    {
        using Pen lapiz = new Pen(Tema.BordePanel, 1);
        e.Graphics.DrawLine(lapiz, 0, pnlTitulo.Height - 1, pnlTitulo.Width, pnlTitulo.Height - 1);
    }

    // Línea fina arriba de la barra de estado
    private void ssEstado_Paint(object? sender, PaintEventArgs e)
    {
        using Pen lapiz = new Pen(Tema.BordeCampo, 1);
        e.Graphics.DrawLine(lapiz, 0, 0, ssEstado.Width, 0);
    }
}