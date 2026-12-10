using System.Globalization;
using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// Un pedido que ya está guardado en la base (Pagado, Entregado o Cancelado), tal como se ve en Pedidos del día
public class PedidoRegistrado
{
    public int IdPedido { get; set; }
    public DateTime FechaHora { get; set; }
    public string Cajero { get; set; } = string.Empty;
    public TipoCliente Cliente { get; set; }
    public EstadoPedido Estado { get; internal set; }   // solo CapaNegocios lo cambia (al entregar)
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public decimal? MontoRecibido { get; set; }
    public string? MotivoCancelacion { get; set; }

    // RN4: solo un pedido Pagado se puede entregar
    public bool SePuedeEntregar
    {
        get { return Estado == EstadoPedido.Pagado; }
    }
}

// TODO: Tipos (record) - Los números de arriba de la pantalla Pedidos del día
public record ResumenDia(int Pedidos, decimal Vendido, int PorEntregar, int Cancelados);

// TODO: Arquitectura en capas - Clase de CapaNegocios; está entre FrmPedidos (Presentación) y PedidoCD (Datos)
public class GestorPedidos
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly PedidoCD pedidoCD = new PedidoCD();

    // TODO: Llamadas asíncronas - Trae los pedidos de un día sin congelar la pantalla
    // TODO: Captura de error (try-catch) - Si la base falla, lanza ErrorConexionException
    public async Task<List<PedidoRegistrado>> ObtenerDelDiaAsync(DateTime dia)
    {
        List<_Pedido> filas;
        try
        {
            filas = await pedidoCD.ObtenerPorFechaAsync(dia);
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudieron cargar los pedidos.", ex);
        }

        var lista = new List<PedidoRegistrado>();
        foreach (_Pedido f in filas)
        {
            lista.Add(new PedidoRegistrado
            {
                IdPedido = f.IdPedido,
                FechaHora = f.FechaHora,
                Cajero = f.NombreCajero,
                Cliente = (TipoCliente)f.TipoCliente,
                Estado = (EstadoPedido)f.Estado,
                Subtotal = f.Subtotal,
                Descuento = f.Descuento,
                Total = f.Total,
                MontoRecibido = f.MontoRecibido,
                MotivoCancelacion = f.MotivoCancelacion
            });
        }
        return lista;
    }

    // TODO: Búsqueda - Por estado y por texto (número de pedido o cajero), sin importar mayúsculas ni tildes
    public List<PedidoRegistrado> Filtrar(List<PedidoRegistrado> pedidos, EstadoPedido? estado, string texto)
    {
        string buscado = texto.Trim().TrimStart('#');   // "#000012" → "000012"
        var resultado = new List<PedidoRegistrado>();

        foreach (PedidoRegistrado p in pedidos)
        {
            if (CoincideEstado(p, estado) && CoincideTexto(p, buscado))
                resultado.Add(p);
        }
        return resultado;
    }

    // Si no se eligió estado (null = "Todos"), sirve cualquiera
    private static bool CoincideEstado(PedidoRegistrado p, EstadoPedido? estado)
    {
        if (estado == null)
            return true;
        return p.Estado == estado;
    }

    // Coincide si no se escribió nada, si es el número del pedido o si el nombre del cajero lo contiene
    private static bool CoincideTexto(PedidoRegistrado p, string buscado)
    {
        if (buscado.Length == 0)
            return true;
        if (p.IdPedido.ToString() == buscado.TrimStart('0'))   // "000012" → "12"
            return true;
        return Contiene(p.Cajero, buscado);
    }

    // TODO: Búsqueda sin importar mayúsculas - "maria" encuentra "María Pérez"
    // IgnoreCase = no importa mayúscula o minúscula; IgnoreNonSpace = no importan las tildes
    private static bool Contiene(string texto, string buscado)
    {
        int posicion = culturaRD.CompareInfo.IndexOf(texto, buscado,
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
        return posicion >= 0;   // -1 quiere decir que no lo encontró
    }

    // Números del día: cuántos pedidos, cuánto se vendió (pagados + entregados), cuántos faltan por entregar
    public ResumenDia Resumir(List<PedidoRegistrado> pedidos)
    {
        int porEntregar = 0, cancelados = 0;
        decimal vendido = 0;

        foreach (PedidoRegistrado p in pedidos)
        {
            switch (p.Estado)
            {
                case EstadoPedido.Pagado:
                    porEntregar++;
                    vendido += p.Total;
                    break;
                case EstadoPedido.Entregado:
                    vendido += p.Total;
                    break;
                case EstadoPedido.Cancelado:
                    cancelados++;
                    break;
            }
        }
        return new ResumenDia(pedidos.Count, vendido, porEntregar, cancelados);
    }

    // RN4: Pagado → Entregado. Si ya no está Pagado, no se toca
    public async Task<ResultadoOperacion> MarcarEntregadoAsync(PedidoRegistrado pedido)
    {
        if (!pedido.SePuedeEntregar)
            return new ResultadoOperacion(false,
                $"Solo se entrega un pedido Pagado. Este está {pedido.Estado.ToString().ToLower()}.");

        try
        {
            bool cambiado = await pedidoCD.CambiarEstadoAsync(pedido.IdPedido,
                (int)EstadoPedido.Pagado, (int)EstadoPedido.Entregado);

            if (!cambiado)
                return new ResultadoOperacion(false, "Otro usuario ya cambió este pedido. Actualice la lista.");

            pedido.Estado = EstadoPedido.Entregado;
            return new ResultadoOperacion(true, $"Pedido N.º {pedido.IdPedido} entregado.");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo marcar el pedido como entregado.", ex);
        }
    }

    // El ticket del pedido: el .txt que se guardó al cobrar; si no está (o es un cancelado), se arma de nuevo
    public async Task<string> ObtenerTicketAsync(PedidoRegistrado pedido)
    {
        string archivo = Ticket.RutaDe(pedido.IdPedido);
        if (pedido.Estado != EstadoPedido.Cancelado && File.Exists(archivo))
            return await File.ReadAllTextAsync(archivo);

        try
        {
            List<_DetallePedido> detalles = await pedidoCD.ObtenerDetallesAsync(pedido.IdPedido);
            return Ticket.GenerarCopia(pedido, detalles);
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo cargar el ticket.", ex);
        }
    }
}
