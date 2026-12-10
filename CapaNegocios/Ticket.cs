using System.Globalization;
using System.Text;
using CapaDatos;

namespace CapaNegocios;

// TODO: StringBuilder - Arma el texto del ticket línea por línea, con el formato de dinero dominicano (es-DO)
public static class Ticket
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private const int Ancho = 42;   // caracteres por línea (como una impresora de tickets)
    private static readonly string carpeta = Path.Combine(AppContext.BaseDirectory, "Tickets");

    public static string Generar(Pedido pedido, string cajero)
    {
        var sb = new StringBuilder();
        string linea = new string('-', Ancho);

        sb.AppendLine(Centrar("CAFETERÍA UNIVERSITARIA"));
        sb.AppendLine(Centrar("Universidad Central del Este"));
        sb.AppendLine(linea);
        sb.AppendLine($"Ticket N.º {pedido.IdPedido:D6}");
        sb.AppendLine($"Fecha:   {pedido.FechaHora.ToString("dd/MM/yyyy hh:mm tt", culturaRD)}");
        sb.AppendLine($"Cajero:  {cajero}");

        sb.AppendLine($"Cliente: {pedido.Cliente.ObtenerEtiqueta()}");
        sb.AppendLine(linea);

        foreach (LineaPedido l in pedido)
        {
            sb.AppendLine(Columnas($"{l.Cantidad} x {l.Producto.Nombre}", Dinero(l.Subtotal)));

            if (l.Cantidad > 1)
                sb.AppendLine($"      RD$ {Dinero(l.Producto.Precio)} c/u");

            // Los combos muestran lo que llevan
            if (l.Producto is Combo combo)
            {
                foreach (ComponenteCombo c in combo.Componentes)
                {
                    if (c.Cantidad > 1)
                        sb.AppendLine($"    · {c.Cantidad} × {c.Producto.Nombre}");   // "· 2 × Mangú"
                    else
                        sb.AppendLine($"    · {c.Producto.Nombre}");                  // "· Mangú"
                }
            }
        }

        sb.AppendLine(linea);
        sb.AppendLine(Columnas("Subtotal", "RD$ " + Dinero(pedido.Subtotal)));

        if (pedido.Descuento > 0)
        {
            string etiqueta = $"Desc. {pedido.Cliente.ObtenerEtiqueta().ToLower()} ({pedido.PorcentajeDescuento.ToString("P0", culturaRD)})";
            sb.AppendLine(Columnas(etiqueta, "- RD$ " + Dinero(pedido.Descuento)));
        }

        sb.AppendLine(Columnas("TOTAL", "RD$ " + Dinero(pedido.Total)));

        if (pedido.MontoRecibido.HasValue)
        {
            sb.AppendLine(Columnas("Efectivo", "RD$ " + Dinero(pedido.MontoRecibido.Value)));
            sb.AppendLine(Columnas("Devuelta", "RD$ " + Dinero(pedido.MontoRecibido.Value - pedido.Total)));
        }

        sb.AppendLine(linea);
        sb.AppendLine(Centrar("¡Gracias por su compra!"));
        return sb.ToString();
    }

    // Copia de un ticket ya guardado en la base (para Pedidos del día); si fue cancelado lo dice con su motivo
    public static string GenerarCopia(PedidoRegistrado pedido, List<_DetallePedido> detalles)
    {
        var sb = new StringBuilder();
        string linea = new string('-', Ancho);

        sb.AppendLine(Centrar("CAFETERÍA UNIVERSITARIA"));
        sb.AppendLine(Centrar("Universidad Central del Este"));
        if (pedido.Estado == EstadoPedido.Cancelado)
            sb.AppendLine(Centrar("*** PEDIDO CANCELADO ***"));
        else
            sb.AppendLine(Centrar("COPIA"));
        sb.AppendLine(linea);
        sb.AppendLine($"Ticket N.º {pedido.IdPedido:D6}");
        sb.AppendLine($"Fecha:   {pedido.FechaHora.ToString("dd/MM/yyyy hh:mm tt", culturaRD)}");
        sb.AppendLine($"Cajero:  {pedido.Cajero}");
        sb.AppendLine($"Cliente: {pedido.Cliente.ObtenerEtiqueta()}");
        sb.AppendLine(linea);

        foreach (_DetallePedido d in detalles)
            sb.AppendLine(Columnas($"{d.Cantidad} x {d.NombreProducto}", Dinero(d.PrecioUnitario * d.Cantidad)));

        sb.AppendLine(linea);
        sb.AppendLine(Columnas("Subtotal", "RD$ " + Dinero(pedido.Subtotal)));
        if (pedido.Descuento > 0)
            sb.AppendLine(Columnas("Descuento", "- RD$ " + Dinero(pedido.Descuento)));
        sb.AppendLine(Columnas("TOTAL", "RD$ " + Dinero(pedido.Total)));

        if (pedido.MontoRecibido.HasValue)
        {
            sb.AppendLine(Columnas("Efectivo", "RD$ " + Dinero(pedido.MontoRecibido.Value)));
            sb.AppendLine(Columnas("Devuelta", "RD$ " + Dinero(pedido.MontoRecibido.Value - pedido.Total)));
        }

        if (pedido.Estado == EstadoPedido.Cancelado)
        {
            sb.AppendLine(linea);
            sb.AppendLine($"Motivo: {pedido.MotivoCancelacion}");
        }

        sb.AppendLine(linea);
        sb.AppendLine(Centrar($"Estado: {pedido.Estado}"));
        return sb.ToString();
    }

    // Dónde queda guardado el .txt de un ticket
    // Ej.: el pedido 12 queda en Tickets\ticket_000012.txt (D6 = rellena con ceros hasta 6 dígitos)
    public static string RutaDe(int idPedido)
    {
        return Path.Combine(carpeta, $"ticket_{idPedido:D6}.txt");
    }

    // TODO: Llamadas asíncronas - Guarda el ticket en Tickets\ticket_000012.txt sin congelar la Caja
    public static async Task<string> GuardarAsync(Pedido pedido, string texto)
    {
        Directory.CreateDirectory(carpeta);
        string archivo = RutaDe(pedido.IdPedido);
        await File.WriteAllTextAsync(archivo, texto, Encoding.UTF8);
        return archivo;
    }

    // 1,234.50 (formato dominicano)
    private static string Dinero(decimal valor)
    {
        return valor.ToString("N2", culturaRD);
    }

    // Texto a la izquierda y monto a la derecha, recortando el texto si no cabe
    private static string Columnas(string izquierda, string derecha)
    {
        int espacio = Ancho - derecha.Length - 1;
        if (izquierda.Length > espacio)
            izquierda = izquierda.Substring(0, espacio - 1) + "…";
        return izquierda.PadRight(espacio) + " " + derecha;
    }

    private static string Centrar(string texto)
    {
        int izquierda = Math.Max(0, (Ancho - texto.Length) / 2);
        return new string(' ', izquierda) + texto;
    }
}
