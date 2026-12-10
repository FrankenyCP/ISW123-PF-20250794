using System.Globalization;
using System.Text;
using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// TODO: Tipos (record) - Cómo va el reporte: el porcentaje y el paso que se está haciendo
public record AvanceCierre(int Porcentaje, string Paso);

// Lo que vendió un cajero en el día
public class VentasCajero
{
    public int Pedidos { get; set; }
    public decimal Total { get; set; }
}

// El reporte del cierre: números del día, totales por categoría y por cajero, y el texto para imprimir
public class ReporteCierre
{
    public DateTime Fecha { get; init; }
    public int PedidosCobrados { get; init; }
    public int Cancelados { get; init; }
    public int PorEntregar { get; init; }
    public decimal Descuentos { get; init; }
    public decimal TotalVendido { get; init; }
    public Dictionary<CategoriaProducto, decimal> PorCategoria { get; init; } = new();
    public Dictionary<string, VentasCajero> PorCajero { get; init; } = new();
    public List<CuadreRegistrado> Cuadres { get; init; } = new();        // los cierres de turno del día
    public decimal DiferenciaCajas { get; init; }                         // suma de sobrantes y faltantes
    public List<string> CajerosSinCuadre { get; init; } = new();          // vendieron después de su último cierre de turno
    public string Texto { get; set; } = string.Empty;   // se llena al final, cuando ya están todos los números

    // Si el día ya se cerró: quién lo cerró (null = todavía no se ha cerrado)
    public string? CerradoPor { get; init; }
    public bool YaCerrado => CerradoPor != null;
}

// TODO: Arquitectura en capas - Clase de CapaNegocios; está entre FrmCierre (Presentación) y CierreCD/PedidoCD (Datos)
// TODO: Reglas de negocio - Solo el administrador cierra; un solo cierre por día; no se cierra un día que no ha llegado
public class GestorCierre
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private const int Ancho = 56;
    private static readonly string carpeta = Path.Combine(AppContext.BaseDirectory, "Cierres");

    private readonly CierreCD cierreCD = new CierreCD();
    private readonly PedidoCD pedidoCD = new PedidoCD();
    private readonly GestorCuadre gestorCuadre = new GestorCuadre();

    // TODO: Llamadas asíncronas con progreso y cancelación - Arma el reporte paso a paso:
    // IProgress avisa a la pantalla cómo va (barra) y CancellationToken permite detenerlo con el botón Cancelar
    public async Task<ReporteCierre> GenerarAsync(DateTime dia, IProgress<AvanceCierre> progreso, CancellationToken token)
    {
        try
        {
            progreso.Report(new AvanceCierre(10, "Leyendo los pedidos del día…"));
            List<_Pedido> pedidos = await pedidoCD.ObtenerPorFechaAsync(dia);
            await Pausa(token);

            progreso.Report(new AvanceCierre(35, "Sumando lo vendido de cada producto…"));
            List<_VentaProducto> productos = await cierreCD.ObtenerVentasPorProductoAsync(dia);
            await Pausa(token);

            progreso.Report(new AvanceCierre(50, "Revisando los cierres de turno de los cajeros…"));
            List<CuadreRegistrado> cuadres = await gestorCuadre.ObtenerDelDiaAsync(dia);
            await Pausa(token);

            progreso.Report(new AvanceCierre(65, "Revisando si el día ya se cerró…"));
            _Cierre? cierre = await cierreCD.ObtenerPorFechaAsync(dia);
            await Pausa(token);

            progreso.Report(new AvanceCierre(80, "Calculando totales por categoría y por cajero…"));
            ReporteCierre reporte = Calcular(dia, pedidos, productos, cuadres, cierre);
            await Pausa(token);

            progreso.Report(new AvanceCierre(100, "Reporte listo."));
            return reporte;
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudieron leer las ventas del día.", ex);
        }
    }

    // Pausa corta entre pasos para que el avance se alcance a leer; también es donde se revisa si pulsaron Detener
    private static Task Pausa(CancellationToken token) => Task.Delay(150, token);

    // TODO: Colecciones (Dictionary) - Agrupa lo vendido por categoría y por cajero
    private static ReporteCierre Calcular(DateTime dia, List<_Pedido> pedidos, List<_VentaProducto> productos,
                                          List<CuadreRegistrado> cuadres, _Cierre? cierre)
    {
        int cobrados = 0, cancelados = 0, porEntregar = 0;
        decimal total = 0, descuentos = 0;
        var porCajero = new Dictionary<string, VentasCajero>();
        var porCategoria = new Dictionary<CategoriaProducto, decimal>();

        foreach (_Pedido p in pedidos)
        {
            var estado = (EstadoPedido)p.Estado;
            if (estado == EstadoPedido.Cancelado)
            {
                cancelados++;
                continue;
            }

            cobrados++;
            total += p.Total;
            descuentos += p.Descuento;
            if (estado == EstadoPedido.Pagado) porEntregar++;

            if (!porCajero.TryGetValue(p.NombreCajero, out VentasCajero? ventas))
            {
                ventas = new VentasCajero();
                porCajero[p.NombreCajero] = ventas;
            }
            ventas.Pedidos++;
            ventas.Total += p.Total;
        }

        foreach (_VentaProducto v in productos)
        {
            var categoria = (CategoriaProducto)v.Categoria;
            porCategoria[categoria] = porCategoria.GetValueOrDefault(categoria) + v.Importe;
        }

        // Cajeros que cobraron algo después de su último cierre de turno (o que nunca cerraron turno)
        var ultimaVenta = new Dictionary<int, (string Nombre, DateTime Hora)>();
        foreach (_Pedido p in pedidos)
        {
            if (p.Estado == (int)EstadoPedido.Cancelado) continue;
            if (!ultimaVenta.TryGetValue(p.IdUsuario, out var actual) || p.FechaHora > actual.Hora)
                ultimaVenta[p.IdUsuario] = (p.NombreCajero, p.FechaHora);
        }

        var ultimoCuadre = new Dictionary<int, DateTime>();
        decimal diferenciaCajas = 0;
        foreach (CuadreRegistrado c in cuadres)
        {
            diferenciaCajas += c.Diferencia;
            if (!ultimoCuadre.TryGetValue(c.IdUsuario, out DateTime hora) || c.FechaHora > hora)
                ultimoCuadre[c.IdUsuario] = c.FechaHora;
        }

        var sinCuadre = new List<string>();
        foreach (KeyValuePair<int, (string Nombre, DateTime Hora)> par in ultimaVenta)
        {
            if (!ultimoCuadre.TryGetValue(par.Key, out DateTime horaCuadre) || par.Value.Hora > horaCuadre)
                sinCuadre.Add(par.Value.Nombre);
        }

        var reporte = new ReporteCierre
        {
            Fecha = dia.Date,
            PedidosCobrados = cobrados,
            Cancelados = cancelados,
            PorEntregar = porEntregar,
            Descuentos = descuentos,
            TotalVendido = total,
            PorCategoria = porCategoria,
            PorCajero = porCajero,
            Cuadres = cuadres,
            DiferenciaCajas = diferenciaCajas,
            CajerosSinCuadre = sinCuadre,
            CerradoPor = cierre?.NombreUsuario
        };
        reporte.Texto = ArmarTexto(reporte, pedidos, productos);
        return reporte;
    }

    // TODO: StringBuilder - El reporte del cierre en texto, con dinero y fechas en formato dominicano (es-DO)
    private static string ArmarTexto(ReporteCierre r, List<_Pedido> pedidos, List<_VentaProducto> productos)
    {
        var sb = new StringBuilder();
        string doble = new string('=', Ancho);
        string linea = new string('-', Ancho);

        sb.AppendLine("CAFETERÍA UNIVERSITARIA · CIERRE DEL DÍA");
        sb.AppendLine(r.Fecha.ToString("dddd, d 'de' MMMM 'de' yyyy", culturaRD));
        sb.AppendLine($"Generado: {DateTime.Now.ToString("dd/MM/yyyy hh:mm tt", culturaRD)} por {Sesion.NombreCompleto}");
        if (r.YaCerrado)
            sb.AppendLine($"Día cerrado por: {r.CerradoPor}");
        sb.AppendLine(doble);

        sb.AppendLine("RESUMEN");
        sb.AppendLine(Fila("  Pedidos cobrados", r.PedidosCobrados.ToString()));
        sb.AppendLine(Fila("  Pedidos cancelados", r.Cancelados.ToString()));
        sb.AppendLine(Fila("  Cobrados sin entregar", r.PorEntregar.ToString()));
        sb.AppendLine(Fila("  Descuentos dados", Dinero(r.Descuentos)));
        sb.AppendLine(Fila("  TOTAL VENDIDO", Dinero(r.TotalVendido)));
        sb.AppendLine(linea);

        sb.AppendLine("POR CATEGORÍA (antes de descuentos)");
        decimal sumaCategorias = 0;
        foreach (decimal v in r.PorCategoria.Values) sumaCategorias += v;
        foreach (CategoriaProducto categoria in Enum.GetValues<CategoriaProducto>())
        {
            if (!r.PorCategoria.TryGetValue(categoria, out decimal importe)) continue;
            decimal porciento = sumaCategorias == 0 ? 0 : importe / sumaCategorias;
            sb.AppendLine(Fila($"  {categoria.ObtenerEtiqueta()}", $"{Dinero(importe)}  {porciento.ToString("P0", culturaRD),5}"));
        }
        if (r.PorCategoria.Count == 0) sb.AppendLine("  (sin ventas)");
        sb.AppendLine(linea);

        sb.AppendLine("POR CAJERO");
        foreach (KeyValuePair<string, VentasCajero> par in r.PorCajero)
            sb.AppendLine(Fila($"  {par.Key} ({par.Value.Pedidos} {(par.Value.Pedidos == 1 ? "pedido" : "pedidos")})",
                               Dinero(par.Value.Total)));
        if (r.PorCajero.Count == 0) sb.AppendLine("  (sin ventas)");
        sb.AppendLine(linea);

        sb.AppendLine("CIERRES DE TURNO (cuadre de caja)");
        foreach (CuadreRegistrado c in r.Cuadres)
        {
            sb.AppendLine($"  {c.FechaHora.ToString("hh:mm tt", culturaRD)} · {c.Cajero} · {c.Pedidos} {(c.Pedidos == 1 ? "pedido" : "pedidos")}");
            sb.AppendLine(Fila("    Según el sistema", Dinero(c.TotalSistema)));
            sb.AppendLine(Fila("    Contó", Dinero(c.EfectivoContado)));
            sb.AppendLine($"    {GestorCuadre.DescribirDiferencia(c.Diferencia)}{(c.Nota != null ? $" · {c.Nota}" : "")}");
        }
        if (r.Cuadres.Count == 0) sb.AppendLine("  (ningún cajero ha cerrado turno)");
        if (r.Cuadres.Count > 0)
            sb.AppendLine(Fila("  Diferencia total de cajas", Dinero(r.DiferenciaCajas)));
        foreach (string nombre in r.CajerosSinCuadre)
            sb.AppendLine($"  ⚠ {nombre} tiene ventas sin cerrar turno");
        sb.AppendLine(linea);

        sb.AppendLine("PRODUCTOS VENDIDOS");
        foreach (_VentaProducto v in productos)
            sb.AppendLine(Fila($"  {v.Cantidad,3} x {v.Nombre}", Dinero(v.Importe)));
        if (productos.Count == 0) sb.AppendLine("  (sin ventas)");

        var cancelados = pedidos.FindAll(p => p.Estado == (int)EstadoPedido.Cancelado);
        if (cancelados.Count > 0)
        {
            sb.AppendLine(linea);
            sb.AppendLine("PEDIDOS CANCELADOS");
            foreach (_Pedido p in cancelados)
                sb.AppendLine($"  N.º {p.IdPedido:D6} · {p.NombreCajero} · {p.MotivoCancelacion}");
        }

        sb.AppendLine(doble);
        return sb.ToString();
    }

    // Guarda el cierre en la base y el reporte en Cierres\cierre_2026-12-03.txt
    public async Task<ResultadoOperacion> CerrarDiaAsync(ReporteCierre reporte)
    {
        if (!Sesion.EsAdministrador)
            return new ResultadoOperacion(false, "Solo el administrador puede cerrar el día.");
        if (reporte.YaCerrado)
            return new ResultadoOperacion(false, $"Este día ya lo cerró {reporte.CerradoPor}.");
        if (reporte.Fecha > DateTime.Today)
            return new ResultadoOperacion(false, "No se puede cerrar un día que todavía no ha llegado.");

        try
        {
            await cierreCD.InsertarAsync(new _Cierre
            {
                FechaCierre = reporte.Fecha,
                IdUsuario = Sesion.IdUsuario,
                TotalVendido = reporte.TotalVendido,
                CantidadPedidos = reporte.PedidosCobrados,
                PedidosCancelados = reporte.Cancelados
            });
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            return new ResultadoOperacion(false, "Otro usuario ya cerró este día.");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo guardar el cierre.", ex);
        }

        string mensaje = "Día cerrado.";
        try
        {
            Directory.CreateDirectory(carpeta);
            string archivo = Path.Combine(carpeta, $"cierre_{reporte.Fecha:yyyy-MM-dd}.txt");
            await File.WriteAllTextAsync(archivo, reporte.Texto, Encoding.UTF8);
            mensaje += $" El reporte se guardó en Cierres\\cierre_{reporte.Fecha:yyyy-MM-dd}.txt.";
        }
        catch (IOException)
        {
            mensaje += " (No se pudo guardar el .txt, pero el cierre quedó registrado.)";
        }
        return new ResultadoOperacion(true, mensaje);
    }

    // Para la Caja: si hoy ya se cerró, no se puede seguir vendiendo
    public async Task<bool> HoyEstaCerradoAsync()
    {
        try
        {
            return await cierreCD.ObtenerPorFechaAsync(DateTime.Today) != null;
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo revisar el cierre del día.", ex);
        }
    }

    private static string Dinero(decimal valor) => "RD$ " + valor.ToString("N2", culturaRD);

    // Texto a la izquierda y valor a la derecha, con puntos en medio: "  Pedidos cobrados ........ 12"
    private static string Fila(string izquierda, string derecha)
    {
        int espacio = Ancho - derecha.Length - 1;
        if (izquierda.Length > espacio - 2)
            izquierda = izquierda.Substring(0, espacio - 3) + "…";
        return (izquierda + " ").PadRight(espacio, '.') + " " + derecha;
    }
}
