using System.Globalization;
using CapaNegocios;

namespace CapaPresentacion;

// TODO: Herencia - Botón propio para la Caja: hereda de Button y cambia cómo se dibuja (OnPaint)
// Muestra nombre, contenido del combo, precio y cuántas quedan; ámbar si quedan pocas, gris si está agotado
internal class BotonProducto : Button
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private bool mouseEncima = false;

    public Producto Producto { get; }

    public BotonProducto(Producto producto)
    {
        Producto = producto;
        Size = new Size(Tema.E(196), Tema.E(128));          // tamaño al 100 %, ajustado a la pantalla
        Margin = new Padding(0, 0, Tema.E(10), Tema.E(10));
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.White;
        Cursor = Cursors.Hand;
        Text = producto.Nombre;   // no se ve (se dibuja aparte), pero sirve para lectores de pantalla
        Actualizar();
    }

    // Se llama después de cada venta: si se agotó, el botón se desactiva
    public void Actualizar()
    {
        Enabled = !Producto.Agotado;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        mouseEncima = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        mouseEncima = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    // TODO: Polimorfismo - Se reemplaza el dibujo normal del botón por uno propio
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        Rectangle area = ClientRectangle;

        // Fondo
        Color fondo;
        if (!Enabled)
            fondo = Color.FromArgb(240, 238, 233);   // gris: no se puede tocar
        else if (mouseEncima)
            fondo = Color.FromArgb(240, 247, 241);   // verde muy suave con el mouse encima
        else
            fondo = Color.White;
        using (SolidBrush brocha = new SolidBrush(fondo))
            g.FillRectangle(brocha, area);

        // Borde: verde con el mouse encima, ámbar si quedan pocas, gris normal
        Color borde = Tema.BordePanel;
        int grosor = 1;
        if (Enabled && mouseEncima)
            borde = Tema.Acento;
        else if (Enabled && Producto.QuedanPocas)
        {
            borde = Tema.Ambar;
            grosor = 2;   // más grueso para que se note el aviso
        }
        using (Pen lapiz = new Pen(borde, grosor))
            g.DrawRectangle(lapiz, 0, 0, area.Width - 1, area.Height - 1);

        // Si el producto está agotado (botón desactivado), el texto se ve gris
        Color texto = Tema.Texto;
        Color colorPrecio = Tema.Acento;   // el dinero va en verde
        if (!Enabled)
        {
            texto = Color.FromArgb(150, 145, 138);
            colorPrecio = texto;
        }
        Color suave = Color.FromArgb(120, 114, 106);
        TextFormatFlags varias = TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;

        int margen = Tema.E(10);
        int x = margen, ancho = area.Width - margen * 2, y = margen;

        using Font letraNombre = new Font("Segoe UI Semibold", 10F);
        using Font letraChica = new Font("Segoe UI", 8F);
        using Font letraPrecio = new Font("Consolas", 11F, FontStyle.Bold);
        using Font letraQuedan = new Font("Segoe UI", 8.5F);

        // Nombre: hasta 2 renglones (el alto se calcula con el tamaño real de la letra)
        int altoNombre = letraNombre.Height * 2;
        TextRenderer.DrawText(g, Producto.Nombre, letraNombre, new Rectangle(x, y, ancho, altoNombre), texto, varias);
        y += altoNombre;

        // Lo que lleva el combo: hasta 2 renglones
        if (Producto is Combo combo)
        {
            TextRenderer.DrawText(g, combo.Contenido, letraChica,
                new Rectangle(x, y, ancho, letraChica.Height * 2), suave, varias);
        }

        // Abajo: cuántas quedan; encima: el precio
        int yQuedan = area.Height - margen - letraQuedan.Height;
        int yPrecio = yQuedan - letraPrecio.Height;

        TextRenderer.DrawText(g, "RD$ " + Producto.Precio.ToString("N2", culturaRD), letraPrecio,
            new Point(x, yPrecio), colorPrecio, TextFormatFlags.NoPadding);

        string quedan = $"quedan {Producto.Disponible}";
        if (Producto.Agotado)
            quedan = "Agotado";
        if (Producto is Combo c && c.Ahorro > 0 && Enabled)
            quedan += $"  ·  ahorra RD$ {c.Ahorro.ToString("N0", culturaRD)}";

        Color colorQuedan;
        if (Producto.Agotado)
            colorQuedan = Tema.Error;
        else if (Producto.QuedanPocas)
            colorQuedan = Tema.Ambar;
        else
            colorQuedan = suave;
        TextRenderer.DrawText(g, quedan, letraQuedan, new Point(x, yQuedan), colorQuedan, TextFormatFlags.NoPadding);
    }
}
