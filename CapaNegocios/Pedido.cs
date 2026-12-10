using System.Collections;

namespace CapaNegocios;

// Una línea del pedido: qué producto y cuántos
public class LineaPedido
{
    public Producto Producto { get; }
    public int Cantidad { get; internal set; }   // internal: solo el Pedido cambia la cantidad

    // Lo que cuesta esta línea: precio del producto por la cantidad
    public decimal Subtotal
    {
        get { return Producto.Precio * Cantidad; }
    }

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

    // Todo pedido nuevo empieza como Visitante hasta que la cajera elija otro tipo de cliente
    public TipoCliente Cliente { get; set; } = TipoCliente.Visitante;

    public decimal? MontoRecibido { get; private set; }       // el ? quiere decir que puede estar vacío (null)
    public string? MotivoCancelacion { get; private set; }

    // El pedido no tiene productos
    public bool EstaVacio
    {
        get { return lineas.Count == 0; }
    }

    // Cuántos artículos lleva en total (2 mangú + 1 jugo = 3)
    public int CantidadArticulos
    {
        get
        {
            int total = 0;
            foreach (LineaPedido linea in lineas)
                total += linea.Cantidad;
            return total;
        }
    }

    // Suma de todas las líneas, antes del descuento
    public decimal Subtotal
    {
        get
        {
            decimal suma = 0;
            foreach (LineaPedido linea in lineas)
                suma += linea.Subtotal;
            return suma;
        }
    }

    // TODO: Switch con patrones - Requisito del enunciado ("expresión switch con patrones").
    // RN1: el porcentaje de descuento de este pedido. Se lee así:
    //   - si el pedido está vacío            → entonces 0 (no hay nada que descontar)
    //   - si no, según su tipo de cliente    → entonces lo que diga DescuentoPara
    // { EstaVacio: true } es un "patrón de propiedades": pregunta por una propiedad del mismo pedido.
    // El "=>" dentro del switch se lee "entonces da"; no es una lambda.
    public decimal PorcentajeDescuento
    {
        get
        {
            return this switch
            {
                { EstaVacio: true } => 0m,
                { Cliente: var tipoCliente } => DescuentoPara(tipoCliente)
            };
        }
    }

    // RN1 en un solo lugar: cuánto descuento le toca a cada tipo de cliente.
    // La Caja también lo usa para escribirlo en la lista de clientes.
    // (la "m" de 0.10m dice que el número es decimal, el tipo que se usa para dinero)
    public static decimal DescuentoPara(TipoCliente tipo)
    {
        switch (tipo)
        {
            case TipoCliente.Estudiante:
                return 0.10m;   // 10 %
            case TipoCliente.DocenteEmpleado:
                return 0.05m;   // 5 %
            default:
                return 0m;      // visitante: sin descuento
        }
    }

    // El descuento en pesos, redondeado a 2 decimales
    public decimal Descuento
    {
        get { return Math.Round(Subtotal * PorcentajeDescuento, 2); }
    }

    // Lo que paga el cliente
    public decimal Total
    {
        get { return Subtotal - Descuento; }
    }

    // Agrega un producto; si ya estaba en el pedido, le suma la cantidad
    public void Agregar(Producto producto, int cantidad = 1)
    {
        ValidarAbierto();

        LineaPedido? linea = BuscarLinea(producto);
        if (linea == null)
        {
            linea = new LineaPedido(producto, 0);
            lineas.Add(linea);
        }

        CambiarCantidad(linea, linea.Cantidad + cantidad);
    }

    // Busca la línea de un producto; si el producto no está en el pedido devuelve null
    private LineaPedido? BuscarLinea(Producto producto)
    {
        foreach (LineaPedido linea in lineas)
        {
            if (linea.Producto.IdProducto == producto.IdProducto)
                return linea;
        }
        return null;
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

        int cantidadAnterior = linea.Cantidad;
        linea.Cantidad = nuevaCantidad;
        try
        {
            ValidarPorciones();
        }
        catch (PorcionesInsuficientesException)
        {
            // se deshace el cambio para que el pedido quede como estaba
            if (cantidadAnterior == 0)
                lineas.Remove(linea);
            else
                linea.Cantidad = cantidadAnterior;

            throw;   // se vuelve a lanzar para que la Caja muestre el aviso
        }
    }

    public void Quitar(LineaPedido linea)
    {
        ValidarAbierto();
        lineas.Remove(linea);
    }

    // TODO: Colecciones (Dictionary) - Cuántas porciones necesita el pedido de cada producto
    // La clave es el Id del producto y el valor, cuántas porciones.
    // Los combos se abren: 2 "Combo desayuno" = 2 mangú + 2 jugos
    public Dictionary<int, int> PorcionesNecesarias()
    {
        var porciones = new Dictionary<int, int>();

        foreach (LineaPedido linea in lineas)
        {
            if (linea.Producto is Combo combo)
            {
                // un combo no tiene porciones propias: se cuentan las de cada producto que lleva
                foreach (ComponenteCombo componente in combo.Componentes)
                    SumarPorciones(porciones, componente.Producto.IdProducto, componente.Cantidad * linea.Cantidad);
            }
            else
            {
                SumarPorciones(porciones, linea.Producto.IdProducto, linea.Cantidad);
            }
        }

        return porciones;
    }

    // Suma porciones a un producto del diccionario (si todavía no estaba, lo agrega)
    private static void SumarPorciones(Dictionary<int, int> porciones, int idProducto, int cantidad)
    {
        if (porciones.ContainsKey(idProducto))
            porciones[idProducto] = porciones[idProducto] + cantidad;
        else
            porciones[idProducto] = cantidad;
    }

    // RN2: revisa que ningún producto pida más porciones de las que quedan
    private void ValidarPorciones()
    {
        Dictionary<int, int> porciones = PorcionesNecesarias();

        foreach (Producto producto in ProductosDelPedido())
        {
            int necesarias = porciones[producto.IdProducto];
            if (necesarias > producto.Disponible)
                throw new PorcionesInsuficientesException(producto);
        }
    }

    // Todos los productos que usa el pedido, sin repetir (abriendo los combos)
    private List<Producto> ProductosDelPedido()
    {
        var productos = new List<Producto>();

        foreach (LineaPedido linea in lineas)
        {
            if (linea.Producto is Combo combo)
            {
                foreach (ComponenteCombo componente in combo.Componentes)
                    AgregarSinRepetir(productos, componente.Producto);
            }
            else
            {
                AgregarSinRepetir(productos, linea.Producto);
            }
        }

        return productos;
    }

    private static void AgregarSinRepetir(List<Producto> productos, Producto producto)
    {
        foreach (Producto yaEsta in productos)
        {
            if (yaEsta.IdProducto == producto.IdProducto)
                return;
        }
        productos.Add(producto);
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

    // TODO: Interfaces (IEnumerable) - Lo que pide IEnumerable<LineaPedido>: entregar las líneas una por una.
    // Gracias a esto se puede escribir "foreach (LineaPedido linea in pedido)" en la Caja y en el ticket.
    public IEnumerator<LineaPedido> GetEnumerator()
    {
        return lineas.GetEnumerator();
    }

    // La misma cosa, en la versión vieja (sin tipo) que también exige la interfaz
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
