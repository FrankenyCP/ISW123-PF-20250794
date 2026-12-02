using System.Globalization;

namespace CapaNegocios;

// TODO: Clase abstracta - No existe un "producto" a secas: siempre es comida preparada, empacado o combo
// TODO: Interfaces - IComparable<Producto> permite ordenar la lista con Sort(): por categoría y luego por nombre
public abstract class Producto : IComparable<Producto>
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");

    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public CategoriaProducto Categoria { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;

    // virtual: el Combo la cambia para calcularla con las porciones de sus productos
    public virtual int Disponible { get; set; }

    // TODO: Polimorfismo - Cada hija responde distinto a estas tres propiedades
    public abstract TipoProducto Tipo { get; }
    public abstract string Medida { get; }        // "porciones", "unidades" o "combos"
    public abstract int LimitePocas { get; }      // desde cuántas se avisa que quedan pocas

    public bool Agotado => Disponible == 0;
    public bool QuedanPocas => Disponible > 0 && Disponible <= LimitePocas;

    // Texto que se ve en la columna Estado
    public string Estado => Agotado ? "Agotado" : QuedanPocas ? "Por agotarse" : "Disponible";

    // Crea la hija correcta según el tipo que viene de la base de datos
    public static Producto Crear(TipoProducto tipo) => tipo switch
    {
        TipoProducto.ProductoEmpacado => new ProductoEmpacado(),
        TipoProducto.Combo => new Combo(),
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

// TODO: Herencia - Combo que arma el administrador con su propio precio; no tiene porciones propias
public class Combo : Producto
{
    public List<ComponenteCombo> Componentes { get; } = new List<ComponenteCombo>();

    public Combo()
    {
        Categoria = CategoriaProducto.Combo;   // los combos siempre van en la pestaña Combos
    }

    public override TipoProducto Tipo => TipoProducto.Combo;
    public override string Medida => "combos";
    public override int LimitePocas => 5;

    // TODO: Polimorfismo - En el combo, Disponible no se guarda: se calcula con lo que queda de cada producto
    // Ej.: el Combo merienda lleva 1 flan; si quedan 3 flanes, solo se pueden vender 3 combos
    public override int Disponible
    {
        get
        {
            if (Componentes.Count == 0) return 0;

            int minimo = int.MaxValue;
            foreach (ComponenteCombo c in Componentes)
            {
                if (!c.Producto.Activo) return 0;   // si un producto salió del menú, el combo no se puede vender
                minimo = Math.Min(minimo, c.Producto.Disponible / c.Cantidad);
            }
            return minimo;
        }
        set { }   // se ignora: el combo no tiene porciones propias
    }

    // Lo que costaría comprar cada cosa por separado
    public decimal PrecioPorSeparado
    {
        get
        {
            decimal suma = 0;
            foreach (ComponenteCombo c in Componentes)
                suma += c.Producto.Precio * c.Cantidad;
            return suma;
        }
    }

    public decimal Ahorro => PrecioPorSeparado - Precio;

    // Ej.: "Mangú con los tres golpes + Jugo natural de chinola"
    public string Contenido
    {
        get
        {
            var partes = new List<string>();
            foreach (ComponenteCombo c in Componentes)
                partes.Add(c.Cantidad > 1 ? $"{c.Cantidad} × {c.Producto.Nombre}" : c.Producto.Nombre);
            return string.Join(" + ", partes);
        }
    }
}

// Un producto dentro de un combo y cuántos lleva
public class ComponenteCombo
{
    public Producto Producto { get; }
    public int Cantidad { get; set; }

    public ComponenteCombo(Producto producto, int cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
    }
}
