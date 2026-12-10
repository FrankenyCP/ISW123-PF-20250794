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
    public static readonly Color FilaAlterna = Color.FromArgb(249, 247, 242);  // crema claro para las filas alternas de las tablas

    // Colores del relieve hundido de los campos (como los controles clásicos de Windows, pero en tonos cálidos)
    private static readonly Color SombraFuera = Color.FromArgb(160, 154, 144);   // línea de arriba/izquierda, por fuera
    private static readonly Color SombraDentro = Color.FromArgb(112, 106, 98);   // línea de arriba/izquierda, por dentro
    private static readonly Color LuzFuera = Color.White;                         // línea de abajo/derecha, por fuera
    private static readonly Color LuzDentro = Color.FromArgb(232, 228, 220);     // línea de abajo/derecha, por dentro

    // Escala de la pantalla: 1.0 al 100 %, 1.25 al 125 %, 1.5 al 150 %...
    // Sirve para los controles que se crean por código, que Windows no agranda solo
    public static readonly float Escala = CalcularEscala();

    private static float CalcularEscala()
    {
        using Graphics g = Graphics.FromHwnd(IntPtr.Zero);
        return g.DpiX / 96f;
    }

    // Convierte una medida pensada al 100 % a la escala de esta pantalla. Ej.: E(100) = 125 al 125 %
    public static int E(int valor)
    {
        return (int)Math.Round(valor * Escala);
    }

    // Dibuja el borde de una caja de texto con relieve hundido (2px con bisel), como el software clásico:
    // sombra arriba/izquierda y luz abajo/derecha, para que el campo se vea "metido" en la pantalla.
    // Si tiene el foco, la línea de afuera se pone verde; si tiene error, roja.
    public static void DibujarBordeCampo(Control campo, Graphics g, bool conError)
    {
        int der = campo.Width - 1;
        int abajo = campo.Height - 1;

        // Línea de afuera
        if (conError || campo.ContainsFocus)
        {
            Color color = Acento;      // con el foco: verde
            if (conError)
                color = Error;         // con error: rojo
            using Pen marco = new Pen(color, 1);
            g.DrawRectangle(marco, 0, 0, der, abajo);
        }
        else
        {
            Biselar(g, 0, 0, der, abajo, SombraFuera, LuzFuera);
        }

        // Línea de adentro (siempre hundida)
        Biselar(g, 1, 1, der - 1, abajo - 1, SombraDentro, LuzDentro);
    }

    // Una vuelta del bisel: arriba e izquierda con un color, abajo y derecha con el otro
    private static void Biselar(Graphics g, int izq, int arriba, int der, int abajo, Color sombra, Color luz)
    {
        using Pen lapizSombra = new Pen(sombra, 1);
        using Pen lapizLuz = new Pen(luz, 1);
        g.DrawLine(lapizSombra, izq, arriba, der - 1, arriba);     // arriba
        g.DrawLine(lapizSombra, izq, arriba, izq, abajo - 1);      // izquierda
        g.DrawLine(lapizLuz, izq, abajo, der, abajo);              // abajo
        g.DrawLine(lapizLuz, der, arriba, der, abajo);             // derecha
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
