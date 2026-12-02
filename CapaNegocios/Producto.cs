using System.Globalization;

namespace CapaNegocios;

// TODO: Clase abstracta - No existe un "producto" a secas: siempre es comida preparada o producto empacado
// TODO: Interfaces - IComparable<Producto> permite ordenar la lista con Sort(): por categoría y luego por nombre
public abstract class Producto : IComparable<Producto>
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");

    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public CategoriaProducto Categoria { get; set; }
    public decimal Precio { get; set; }
    public int Disponible { get; set; }
    public bool Activo { get; set; } = true;

    // TODO: Polimorfismo - Cada hija responde distinto a estas tres propiedades
    public abstract TipoProducto Tipo { get; }
    public abstract string Medida { get; }        // "porciones" o "unidades"
    public abstract int LimitePocas { get; }      // desde cuántas se avisa que quedan pocas

    public bool Agotado => Disponible == 0;
    public bool QuedanPocas => Disponible > 0 && Disponible <= LimitePocas;

    // Texto que se ve en la columna Estado
    public string Estado => Agotado ? "Agotado" : QuedanPocas ? "Por agotarse" : "Disponible";

    // Crea la hija correcta según el tipo que viene de la base de datos
    public static Producto Crear(TipoProducto tipo) => tipo switch
    {
        TipoProducto.ProductoEmpacado => new ProductoEmpacado(),
        _ => new ComidaPreparada()
    };

    // Ordena primero por categoría (Desayuno, Almuerzo...) y dentro de cada una por nombre
    public int CompareTo(Producto? otro)
    {
        if (otro == null) return 1;

        int porCategoria = Categoria.CompareTo(otro.Categoria);
        if (porCategoria != 0) return porCategoria;

        return string.Compare(Nombre, otro.Nombre, StringComparison.CurrentCultureIgnoreCase);
    }

    // Ej.: "Flan de vainilla · RD$ 90.00 · quedan 3 porciones"
    public override string ToString() =>
        $"{Nombre} · RD$ {Precio.ToString("N2", culturaRD)} · quedan {Disponible} {Medida}";
}

// TODO: Herencia - Comida que se cocina en la cafetería; se cuenta por porciones
public class ComidaPreparada : Producto
{
    public override TipoProducto Tipo => TipoProducto.ComidaPreparada;
    public override string Medida => "porciones";
    public override int LimitePocas => 5;
}

// TODO: Herencia - Producto que llega cerrado (refresco, agua, galletas); se cuenta por unidades
public class ProductoEmpacado : Producto
{
    public override TipoProducto Tipo => TipoProducto.ProductoEmpacado;
    public override string Medida => "unidades";
    public override int LimitePocas => 10;
}