using System.Globalization;
using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// TODO: Tipos (record) - Resultado de cobrar o cancelar: si salió bien, el mensaje, el ticket y la devuelta.
// Un record es una clase pequeña que solo sirve para devolver datos juntos; se crea en una sola línea.
public record ResultadoCobro(bool Exito, string Mensaje, string Ticket = "", decimal Devuelta = 0);

// TODO: Arquitectura en capas - Clase de CapaNegocios; está entre FrmCaja (Presentación) y PedidoCD (Datos)
// TODO: Reglas de negocio - RN2 porciones, RN3 cobro y RN4 estados
public class GestorCaja
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly PedidoCD pedidoCD = new PedidoCD();
    private readonly GestorProductos gestorProductos = new GestorProductos();
    private readonly GestorCierre gestorCierre = new GestorCierre();
    private List<Producto> menu = new List<Producto>();

    // TODO: Eventos - Aviso propio: se dispara cuando un producto queda con pocas porciones o se agota
    public event EventHandler<PorcionesBajasEventArgs>? PorcionesBajas;

    // El menú cargado (todos los productos; la Caja muestra solo los activos)
    public IReadOnlyList<Producto> Menu
    {
        get { return menu; }
    }

    // TODO: Llamadas asíncronas - Trae el menú de la base sin congelar la Caja
    public async Task CargarMenuAsync()
    {
        menu = await gestorProductos.ObtenerTodosAsync();
    }

    // Los productos que se venden en una categoría (solo los que están en el menú)
    // TODO: Lambdas - Requisito del enunciado ("delegados o lambdas para filtrar").
    // FindAll recorre el menú y se queda con los productos que cumplen la condición.
    // "p => p.Activo && p.Categoria == categoria" se lee: "cada producto p tal que esté activo y sea de esa categoría".
    public List<Producto> ProductosDe(CategoriaProducto categoria)
    {
        return menu.FindAll(p => p.Activo && p.Categoria == categoria);
    }

    // Busca un producto del menú por su Id; si no está, devuelve null
    private Producto? BuscarProducto(int idProducto)
    {
        foreach (Producto producto in menu)
        {
            if (producto.IdProducto == idProducto)
                return producto;
        }
        return null;
    }

    // RN3: revisa el pedido antes de cobrar; devuelve el error o null si está bien
    public string? ValidarCobro(Pedido pedido, decimal montoRecibido)
    {
        if (pedido.EstaVacio)
            return "El pedido está vacío: agregue por lo menos un producto.";

        if (montoRecibido < pedido.Total)
            return $"El monto recibido no alcanza. Faltan RD$ {(pedido.Total - montoRecibido).ToString("N2", culturaRD)}.";

        return null;
    }

    // Cobra el pedido: lo guarda en la base, descuenta porciones, avisa las que quedan pocas y arma el ticket
    // TODO: Captura de error (try-catch) - Si la base falla, lanza ErrorConexionException
    public async Task<ResultadoCobro> CobrarAsync(Pedido pedido, decimal montoRecibido)
    {
        string? error = ValidarCobro(pedido, montoRecibido);
        if (error != null)
            return new ResultadoCobro(false, error);

        // Si el administrador ya hizo el cierre de hoy, no se puede seguir vendiendo
        if (await gestorCierre.HoyEstaCerradoAsync())
            return new ResultadoCobro(false, "El día ya se cerró: no se pueden cobrar más pedidos hoy.");

        // Lo que SQL Server necesita: el pedido, sus líneas y cuántas porciones quitar de cada producto
        _Pedido fila = CrearFila(pedido, EstadoPedido.Pagado, montoRecibido, null);
        List<_DetallePedido> detalles = CrearDetalles(pedido);
        Dictionary<int, int> porciones = pedido.PorcionesNecesarias();

        ResultadoGuardarPedido guardado;
        try
        {
            guardado = await pedidoCD.GuardarPagadoAsync(fila, detalles, porciones);
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo guardar el cobro.", ex);
        }

        // RN2: otra caja vendió las últimas porciones mientras se armaba este pedido
        if (guardado.IdProductoSinPorciones != 0)
        {
            Producto? faltante = BuscarProducto(guardado.IdProductoSinPorciones);
            string nombre = "un producto";
            if (faltante != null)
                nombre = faltante.Nombre;

            await CargarMenuAsync();   // se trae lo que de verdad queda
            return new ResultadoCobro(false, $"Ya no alcanza \"{nombre}\": se vendió en otra caja. Revise el pedido.");
        }

        pedido.MarcarPagado(guardado.IdPedido, guardado.FechaHora, montoRecibido);

        // Se descuentan las porciones también en memoria y se avisa si alguna quedó baja
        DescontarYAvisar(porciones);

        string ticket = Ticket.Generar(pedido, Sesion.NombreCompleto);
        try
        {
            await Ticket.GuardarAsync(pedido, ticket);
        }
        catch (IOException)
        {
            // si no se pudo guardar el .txt, la venta ya está hecha: el ticket igual se muestra en pantalla
        }

        return new ResultadoCobro(true, $"Pedido N.º {pedido.IdPedido} cobrado.", ticket,
                                  montoRecibido - pedido.Total);
    }

    // Cancela el pedido abierto: se guarda como Cancelado con su motivo (RN4)
    public async Task<ResultadoCobro> CancelarAsync(Pedido pedido, string motivo)
    {
        if (pedido.EstaVacio)
            return new ResultadoCobro(false, "El pedido está vacío: no hay nada que cancelar.");

        motivo = motivo.Trim();
        if (motivo.Length < 5)
            return new ResultadoCobro(false, "Escriba el motivo de la cancelación (mínimo 5 letras).");
        if (motivo.Length > 150)
            return new ResultadoCobro(false, "El motivo no puede pasar de 150 caracteres.");

        try
        {
            ResultadoGuardarPedido guardado = await pedidoCD.GuardarCanceladoAsync(
                CrearFila(pedido, EstadoPedido.Cancelado, null, motivo), CrearDetalles(pedido));

            pedido.MarcarCancelado(guardado.IdPedido, guardado.FechaHora, motivo);
            return new ResultadoCobro(true, $"Pedido N.º {pedido.IdPedido} cancelado.");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo guardar la cancelación.", ex);
        }
    }

    // Resta en memoria lo vendido y dispara el evento por cada producto que quedó con pocas o agotado
    private void DescontarYAvisar(Dictionary<int, int> porciones)
    {
        foreach (KeyValuePair<int, int> par in porciones)
        {
            Producto? producto = BuscarProducto(par.Key);   // par.Key = Id del producto, par.Value = porciones vendidas
            if (producto == null) continue;

            producto.Disponible -= par.Value;

            if (producto.QuedanPocas || producto.Agotado)
                OnPorcionesBajas(new PorcionesBajasEventArgs(producto));
        }
    }

    // Dispara el evento: avisa a todos los que se suscribieron (la Caja y el registro de avisos)
    protected virtual void OnPorcionesBajas(PorcionesBajasEventArgs e)
    {
        if (PorcionesBajas != null)          // si nadie está suscrito, no se hace nada
            PorcionesBajas(this, e);
    }

    // Objeto de negocio → fila para PEDIDO
    private static _Pedido CrearFila(Pedido pedido, EstadoPedido estado, decimal? montoRecibido, string? motivo)
    {
        return new _Pedido
        {
            IdUsuario = Sesion.IdUsuario,
            TipoCliente = (int)pedido.Cliente,
            Estado = (int)estado,
            Subtotal = pedido.Subtotal,
            Descuento = pedido.Descuento,
            MontoRecibido = montoRecibido,
            MotivoCancelacion = motivo
        };
    }

    // Cada línea del pedido → fila para DETALLE_PEDIDO (con el precio de hoy)
    private static List<_DetallePedido> CrearDetalles(Pedido pedido)
    {
        var detalles = new List<_DetallePedido>();
        foreach (LineaPedido l in pedido)
            detalles.Add(new _DetallePedido(l.Producto.IdProducto, l.Cantidad, l.Producto.Precio));
        return detalles;
    }
}
