namespace CapaPresentacion;

// TODO: Arquitectura en capas - Clase de CapaPresentacion con los colores del sistema; así todas las pantallas se ven iguales
internal static class Tema
{
    public static readonly Color Fondo = Color.FromArgb(244, 242, 237);        // crema cálido
    public static readonly Color Superficie = Color.White;                      // paneles y tarjetas
    public static readonly Color BordePanel = Color.FromArgb(214, 209, 199);   // gris piedra
    public static readonly Color BordeCampo = Color.FromArgb(189, 184, 174);   // borde de las cajas de texto
    public static readonly Color Espresso = Color.FromArgb(35, 25, 22);        // cabecera
    public static readonly Color Crema = Color.FromArgb(244, 242, 237);        // texto sobre espresso
    public static readonly Color Acento = Color.DarkGreen;                      // botón principal y foco
    public static readonly Color Encabezado = Color.Gray;                       // franja de arriba
    public static readonly Color Secundario = Color.FromArgb(230, 226, 218);   // botones secundarios
    public static readonly Color Texto = Color.FromArgb(30, 28, 26);           // carbón, nunca negro puro
    public static readonly Color Error = Color.FromArgb(184, 58, 58);          // rojo ladrillo
    public static readonly Color Oliva = Color.FromArgb(61, 122, 82);          // disponible / conectado
    public static readonly Color Ambar = Color.FromArgb(176, 112, 24);         // por agotarse
    public static readonly Color BarraEstado = Color.FromArgb(226, 221, 213);  // StatusStrip

    // Escala de la pantalla: 1.0 al 100 %, 1.25 al 125 %, 1.5 al 150 %...
    // Sirve para los controles que se crean por código, que Windows no agranda solo
    public static readonly float Escala = CalcularEscala();

    private static float CalcularEscala()
    {
        using Graphics g = Graphics.FromHwnd(IntPtr.Zero);
        return g.DpiX / 96f;
    }

    // Convierte una medida pensada al 100 % a la escala de esta pantalla. Ej.: E(100) = 125 al 125 %
    public static int E(int valor) => (int)Math.Round(valor * Escala);

    // Dibuja el borde de 1px de una caja de texto: verde si tiene el foco, rojo si tiene error
    public static void DibujarBordeCampo(Control campo, Graphics g, bool conError)
    {
        Color color = conError ? Error : (campo.ContainsFocus ? Acento : BordeCampo);
        using Pen lapiz = new Pen(color, 1);
        g.DrawRectangle(lapiz, 0, 0, campo.Width - 1, campo.Height - 1);
    }
}

// Pinta la barra de estado con un color plano (sin el degradado de Windows)
internal sealed class RenderizadorPlano : ToolStripProfessionalRenderer
{
    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        using SolidBrush brocha = new SolidBrush(e.BackColor);
        e.Graphics.FillRectangle(brocha, e.AffectedBounds);
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        // sin borde: la línea de arriba la dibuja el formulario
    }
}
