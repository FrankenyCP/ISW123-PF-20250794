using System.Collections;

namespace CapaNegocios;

// Una línea del pedido: qué producto y cuántos
public class LineaPedido
{
    public Producto Producto { get; }
    public int Cantidad { get; internal set; }   // internal: solo el Pedido cambia la cantidad

    public decimal Subtotal => Producto.Precio * Cantidad;

    public LineaPedido(Producto producto, int cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
    }
}

// TODO: Interfaces (IEnumerable) - El pedido se puede recorrer con foreach como si fuera una lista de líneas
// TODO: Encapsulación - Las líneas son privadas: solo se cambian con Agregar, CambiarCantidad y Quitar, que validan las reglas
public class Pedido : IEnumerable<LineaPedido>
{
    private readonly List<LineaPedido> lineas = new List<LineaPedido>();

    public int IdPedido { get; private set; }
    public DateTime FechaHora { get; private set; } = DateTime.Now;
    public EstadoPedido Estado { get; private set; } = EstadoPedido.Abierto;
    public TipoCliente Cliente { get; set; } = TipoCliente.Visitante;
    public decimal? MontoRecibido { get; private set; }
    public string? MotivoCancelacion { get; private set; }

    public bool EstaVacio => lineas.Count == 0;

    public int CantidadArticulos
    {
        get
        {
            int total = 0;
            foreach (LineaPedido l in lineas)
                total += l.Cantidad;
            return total;
        }
    }

    public decimal Subtotal
    {
        get
        {
            decimal suma = 0;
            foreach (LineaPedido l in lineas)
                suma += l.Subtotal;
            return suma;
        }
    }

    // TODO: Switch con patrones - RN1: el descuento del pedido
    // (patrón de propiedades: mira las propiedades del mismo pedido). El carnet lo revisa la cajera a la vista.
    public decimal PorcentajeDescuento => this switch
    {
        { EstaVacio: true } => 0m,                       // sin productos no hay nada que descontar
        { Cliente: var tipo } => DescuentoPara(tipo)     // si hay productos, depende del tipo de cliente
    };

    // RN1 en un solo lugar: cuánto descuento lleva cada tipo de cliente.
    // La Caja también lo usa para mostrarlo en la lista de clientes.
    public static decimal DescuentoPara(TipoCliente tipo) => tipo switch
    {
        TipoCliente.Estudiante => 0.10m,
        TipoCliente.DocenteEmpleado => 0.05m,
        _ => 0m
    };

    public decimal Descuento => Math.Round(Subtotal * PorcentajeDescuento, 2);
    public decimal Total => Subtotal - Descuento;

    // Agrega un producto; si ya estaba en el pedido, le suma la cantidad
    public void Agregar(Producto producto, int cantidad = 1)
    {
        ValidarAbierto();

        LineaPedido? linea = lineas.Find(l => l.Producto.IdProducto == producto.IdProducto);
        if (linea == null)
        {
            linea = new LineaPedido(producto, 0);
            lineas.Add(linea);
        }

        CambiarCantidad(linea, linea.Cantidad + cantidad);
    }

    // Pone una cantidad nueva a una línea; si llega a 0 se quita
    // TODO: Captura de error - Si no alcanzan las porciones, se deja como estaba y se lanza la excepción propia
    public void CambiarCantidad(LineaPedido linea, int nuevaCantidad)
    {
        ValidarAbierto();

        if (nuevaCantidad <= 0)
        {
            lineas.Remove(linea);
            return;
        }

        int anterior = linea.Cantidad;
        linea.Cantidad = nuevaCantidad;
        try
        {
            ValidarPorciones();
        }
        catch (PorcionesInsuficientesException)
        {
            // se deshace el cambio para que el pedido quede como estaba
            if (anterior == 0) lineas.Remove(linea);
            else linea.Cantidad = anterior;
            throw;
        }
    }

    public void Quitar(LineaPedido linea)
    {
        ValidarAbierto();
        lineas.Remove(linea);
    }

    // TODO: Colecciones (Dictionary) - Cuántas porciones necesita el pedido de cada producto
    // Los combos se abren: 2 "Combo desayuno" = 2 mangú + 2 jugos
    public Dictionary<int, int> PorcionesNecesarias()
    {
        var porciones = new Dictionary<int, int>();
        foreach ((Producto producto, int cantidad) in PorcionesPorProducto())
            porciones[producto.IdProducto] = cantidad;
        return porciones;
    }

    // RN2: revisa que ningún producto pida más porciones de las que quedan
    private void ValidarPorciones()
    {
        foreach ((Producto producto, int cantidad) in PorcionesPorProducto())
        {
            if (cantidad > producto.Disponible)
                throw new PorcionesInsuficientesException(producto);
        }
    }

    // Suma las porciones de cada producto (abriendo los combos)
    private List<(Producto, int)> PorcionesPorProducto()
    {
        var porId = new Dictionary<int, (Producto Producto, int Cantidad)>();

        foreach (LineaPedido l in lineas)
        {
            if (l.Producto is Combo combo)
            {
                foreach (ComponenteCombo c in combo.Componentes)
                    Sumar(porId, c.Producto, c.Cantidad * l.Cantidad);
            }
            else
            {
                Sumar(porId, l.Producto, l.Cantidad);
            }
        }

        var resultado = new List<(Producto, int)>();
        foreach ((Producto producto, int cantidad) in porId.Values)
            resultado.Add((producto, cantidad));
        return resultado;
    }

    private static void Sumar(Dictionary<int, (Producto Producto, int Cantidad)> porId, Producto producto, int cantidad)
    {
        if (porId.TryGetValue(producto.IdProducto, out var actual))
            porId[producto.IdProducto] = (producto, actual.Cantidad + cantidad);
        else
            porId[producto.IdProducto] = (producto, cantidad);
    }

    // RN4: solo un pedido Abierto se puede cambiar, cobrar o cancelar
    private void ValidarAbierto()
    {
        if (Estado != EstadoPedido.Abierto)
            throw new InvalidOperationException($"El pedido ya está {Estado.ToString().ToLower()} y no se puede cambiar.");
    }

    // internal: solo GestorCaja (CapaNegocios) marca un pedido como pagado o cancelado, nunca el formulario
    internal void MarcarPagado(int idPedido, DateTime fechaHora, decimal montoRecibido)
    {
        ValidarAbierto();
        IdPedido = idPedido;
        FechaHora = fechaHora;
        MontoRecibido = montoRecibido;
        Estado = EstadoPedido.Pagado;
    }

    internal void MarcarCancelado(int idPedido, DateTime fechaHora, string motivo)
    {
        ValidarAbierto();
        IdPedido = idPedido;
        FechaHora = fechaHora;
        MotivoCancelacion = motivo;
        Estado = EstadoPedido.Cancelado;
    }

    // Lo que pide IEnumerable<LineaPedido>: entregar las líneas una por una
    public IEnumerator<LineaPedido> GetEnumerator() => lineas.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
