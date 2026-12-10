using System.Globalization;
using System.Text;
using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// TODO: Tipos (record) - Cómo va el reporte: el porcentaje y el paso que se está haciendo.
// Un record es una clase pequeña que solo sirve para llevar datos juntos; se crea en una sola línea.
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
    public DateTime Fecha { get; set; }
    public int PedidosCobrados { get; set; }
    public int Cancelados { get; set; }
    public int PorEntregar { get; set; }
    public decimal Descuentos { get; set; }
    public decimal TotalVendido { get; set; }
    public Dictionary<CategoriaProducto, decimal> PorCategoria { get; set; } = new Dictionary<CategoriaProducto, decimal>();
    public Dictionary<string, VentasCajero> PorCajero { get; set; } = new Dictionary<string, VentasCajero>();
    public List<CuadreRegistrado> Cuadres { get; set; } = new List<CuadreRegistrado>();        // los cierres de turno del día
    public decimal DiferenciaCajas { get; set; }                         // suma de sobrantes y faltantes
    public List<string> CajerosSinCuadre { get; set; } = new List<string>();          // vendieron después de su último cierre de turno
    public string Texto { get; set; } = string.Empty;   // se llena al final, cuando ya están todos los números

    // Si el día ya se cerró: quién lo cerró (null = todavía no se ha cerrado)
    public string? CerradoPor { get; set; }
    public bool YaCerrado
    {
        get { return CerradoPor != null; }
    }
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

    // TODO: Llamadas asíncronas con progreso y cancelación - Requisito del enunciado. Arma el reporte paso a paso:
    // IProgress avisa a la pantalla cómo va (el texto al lado del botón) y
    // CancellationToken permite detenerlo cuando se pulsa Detener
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
    // Si ya pulsaron Detener, Task.Delay lanza OperationCanceledException y el reporte se detiene
    private static Task Pausa(CancellationToken token)
    {
        return Task.Delay(150, token);
    }

    // TODO: Colecciones (Dictionary) - Agrupa lo vendido por categoría y por cajero
    private static ReporteCierre Calcular(DateTime dia, List<_Pedido> pedidos, List<_VentaProducto> productos,
                                          List<CuadreRegistrado> cuadres, _Cierre? cierre)
    {
        int cobrados = 0;
        int cancelados = 0;
        int porEntregar = 0;
        decimal total = 0;
        decimal descuentos = 0;
        var porCajero = new Dictionary<string, VentasCajero>();          // nombre del cajero → sus ventas
        var porCategoria = new Dictionary<CategoriaProducto, decimal>();  // categoría → cuánto se vendió

        // 1. Recorre los pedidos: cuenta, suma y agrupa por cajero
        foreach (_Pedido p in pedidos)
        {
            EstadoPedido estado = (EstadoPedido)p.Estado;
            if (estado == EstadoPedido.Cancelado)
            {
                cancelados++;
                continue;   // un cancelado no suma dinero
            }

            cobrados++;
            total += p.Total;
            descuentos += p.Descuento;
            if (estado == EstadoPedido.Pagado)
                porEntregar++;

            if (!porCajero.ContainsKey(p.NombreCajero))
                porCajero[p.NombreCajero] = new VentasCajero();   // primera venta de este cajero

            porCajero[p.NombreCajero].Pedidos++;
            porCajero[p.NombreCajero].Total += p.Total;
        }

        // 2. Suma lo vendido de cada categoría
        foreach (_VentaProducto v in productos)
        {
            CategoriaProducto categoria = (CategoriaProducto)v.Categoria;
            if (porCategoria.ContainsKey(categoria))
                porCategoria[categoria] += v.Importe;
            else
                porCategoria[categoria] = v.Importe;
        }

        // 3. Suma las diferencias de los cierres de turno
        decimal diferenciaCajas = 0;
        foreach (CuadreRegistrado c in cuadres)
            diferenciaCajas += c.Diferencia;

        // 4. Quién cerró el día (si ya se cerró)
        string? cerradoPor = null;
        if (cierre != null)
            cerradoPor = cierre.NombreUsuario;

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
            CajerosSinCuadre = CajerosSinCerrarTurno(pedidos, cuadres),
            CerradoPor = cerradoPor
        };
        reporte.Texto = ArmarTexto(reporte, pedidos, productos);
        return reporte;
    }

    // Cajeros que cobraron algo después de su último cierre de turno (o que nunca cerraron turno)
    private static List<string> CajerosSinCerrarTurno(List<_Pedido> pedidos, List<CuadreRegistrado> cuadres)
    {
        // La hora de la última venta de cada cajero (Id del cajero → hora) y su nombre
        var ultimaVenta = new Dictionary<int, DateTime>();
        var nombres = new Dictionary<int, string>();
        foreach (_Pedido p in pedidos)
        {
            if (p.Estado == (int)EstadoPedido.Cancelado)
                continue;

            if (!ultimaVenta.ContainsKey(p.IdUsuario) || p.FechaHora > ultimaVenta[p.IdUsuario])
            {
                ultimaVenta[p.IdUsuario] = p.FechaHora;
                nombres[p.IdUsuario] = p.NombreCajero;
            }
        }

        // La hora del último cierre de turno de cada cajero (Id del cajero → hora)
        var ultimoCuadre = new Dictionary<int, DateTime>();
        foreach (CuadreRegistrado c in cuadres)
        {
            if (!ultimoCuadre.ContainsKey(c.IdUsuario) || c.FechaHora > ultimoCuadre[c.IdUsuario])
                ultimoCuadre[c.IdUsuario] = c.FechaHora;
        }

        // Si nunca cerró turno, o vendió después de cerrarlo, le falta cerrar
        var sinCuadre = new List<string>();
        foreach (int idCajero in ultimaVenta.Keys)
        {
            bool nuncaCerro = !ultimoCuadre.ContainsKey(idCajero);
            if (nuncaCerro || ultimaVenta[idCajero] > ultimoCuadre[idCajero])
                sinCuadre.Add(nombres[idCajero]);
        }
        return sinCuadre;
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
        foreach (decimal v in r.PorCategoria.Values)
            sumaCategorias += v;

        // Se recorren las categorías en orden (Desayuno, Almuerzo...) y se escriben solo las que vendieron algo
        foreach (CategoriaProducto categoria in Enum.GetValues<CategoriaProducto>())
        {
            if (!r.PorCategoria.ContainsKey(categoria))
                continue;

            decimal importe = r.PorCategoria[categoria];
            decimal porciento = importe / sumaCategorias;   // aquí sumaCategorias nunca es 0: esta categoría vendió algo
            sb.AppendLine(Fila($"  {categoria.ObtenerEtiqueta()}", $"{Dinero(importe)}  {porciento.ToString("P0", culturaRD),5}"));
        }
        if (r.PorCategoria.Count == 0) sb.AppendLine("  (sin ventas)");
        sb.AppendLine(linea);

        sb.AppendLine("POR CAJERO");
        foreach (KeyValuePair<string, VentasCajero> par in r.PorCajero)   // par.Key = nombre, par.Value = sus ventas
            sb.AppendLine(Fila($"  {par.Key} ({Pedidos(par.Value.Pedidos)})", Dinero(par.Value.Total)));
        if (r.PorCajero.Count == 0) sb.AppendLine("  (sin ventas)");
        sb.AppendLine(linea);

        sb.AppendLine("CIERRES DE TURNO (cuadre de caja)");
        foreach (CuadreRegistrado c in r.Cuadres)
        {
            sb.AppendLine($"  {c.FechaHora.ToString("hh:mm tt", culturaRD)} · {c.Cajero} · {Pedidos(c.Pedidos)}");
            sb.AppendLine(Fila("    Según el sistema", Dinero(c.TotalSistema)));
            sb.AppendLine(Fila("    Contó", Dinero(c.EfectivoContado)));

            string diferencia = "    " + GestorCuadre.DescribirDiferencia(c.Diferencia);
            if (c.Nota != null)
                diferencia += " · " + c.Nota;   // la explicación del cajero
            sb.AppendLine(diferencia);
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

        var cancelados = new List<_Pedido>();
        foreach (_Pedido p in pedidos)
        {
            if (p.Estado == (int)EstadoPedido.Cancelado)
                cancelados.Add(p);
        }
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
        catch (SqlException ex)
        {
            // 2627 y 2601 son los errores de SQL Server cuando se repite un valor UNIQUE:
            // la tabla CIERRE no deja dos cierres con la misma fecha
            if (ex.Number == 2627 || ex.Number == 2601)
                return new ResultadoOperacion(false, "Otro usuario ya cerró este día.");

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
            _Cierre? cierreDeHoy = await cierreCD.ObtenerPorFechaAsync(DateTime.Today);
            return cierreDeHoy != null;   // si hay un cierre guardado con la fecha de hoy, ya se cerró
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo revisar el cierre del día.", ex);
        }
    }

    // "RD$ 1,234.50" (formato dominicano)
    private static string Dinero(decimal valor)
    {
        return "RD$ " + valor.ToString("N2", culturaRD);
    }

    // "1 pedido" o "3 pedidos"
    private static string Pedidos(int cantidad)
    {
        if (cantidad == 1)
            return "1 pedido";
        return $"{cantidad} pedidos";
    }

    // Texto a la izquierda y valor a la derecha, con puntos en medio: "  Pedidos cobrados ........ 12"
    private static string Fila(string izquierda, string derecha)
    {
        int espacio = Ancho - derecha.Length - 1;
        if (izquierda.Length > espacio - 2)
            izquierda = izquierda.Substring(0, espacio - 3) + "…";
        return (izquierda + " ").PadRight(espacio, '.') + " " + derecha;
    }
}
