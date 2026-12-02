namespace CapaNegocios;

// TODO: Excepción propia - Se lanza cuando se quiere vender más porciones de las que quedan (RN2)
public class PorcionesInsuficientesException : Exception
{
    public string NombreProducto { get; }
    public int Disponibles { get; }

    public PorcionesInsuficientesException(Producto producto)
        : base($"No alcanza \"{producto.Nombre}\": quedan {producto.Disponible} {producto.Medida}.")
    {
        NombreProducto = producto.Nombre;
        Disponibles = producto.Disponible;
    }
}