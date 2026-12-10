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

    // No queda ninguna
    public bool Agotado
    {
        get { return Disponible == 0; }
    }

    // Quedan algunas, pero ya llegó al límite de aviso (5 porciones o 10 unidades)
    public bool QuedanPocas
    {
        get { return Disponible > 0 && Disponible <= LimitePocas; }
    }

    // Texto que se ve en la columna Estado
    public string Estado
    {
        get
        {
            if (Agotado)
                return "Agotado";
            if (QuedanPocas)
                return "Por agotarse";
            return "Disponible";
        }
    }

    // Crea la hija correcta según el tipo que viene de la base de datos
    public static Producto Crear(TipoProducto tipo)
    {
        switch (tipo)
        {
            case TipoProducto.ProductoEmpacado:
                return new ProductoEmpacado();
            case TipoProducto.Combo:
                return new Combo();
            default:
                return new ComidaPreparada();
        }
    }

    // Ordena primero por categoría (Desayuno, Almuerzo...) y dentro de cada una por nombre
    public int CompareTo(Producto? otro)
    {
        if (otro == null) return 1;

        int porCategoria = Categoria.CompareTo(otro.Categoria);
        if (porCategoria != 0) return porCategoria;

        return string.Compare(Nombre, otro.Nombre, StringComparison.CurrentCultureIgnoreCase);
    }

    // Ej.: "Flan de vainilla · RD$ 90.00 · quedan 3 porciones"
    public override string ToString()
    {
        return $"{Nombre} · RD$ {Precio.ToString("N2", culturaRD)} · quedan {Disponible} {Medida}";
    }
}

// TODO: Herencia - Comida que se cocina en la cafetería; se cuenta por porciones
public class ComidaPreparada : Producto
{
    public override TipoProducto Tipo
    {
        get { return TipoProducto.ComidaPreparada; }
    }

    public override string Medida
    {
        get { return "porciones"; }
    }

    public override int LimitePocas
    {
        get { return 5; }
    }
}

// TODO: Herencia - Producto que llega cerrado (refresco, agua, galletas); se cuenta por unidades
public class ProductoEmpacado : Producto
{
    public override TipoProducto Tipo
    {
        get { return TipoProducto.ProductoEmpacado; }
    }

    public override string Medida
    {
        get { return "unidades"; }
    }

    public override int LimitePocas
    {
        get { return 10; }
    }
}

// TODO: Herencia - Combo que arma el administrador con su propio precio; no tiene porciones propias
public class Combo : Producto
{
    public List<ComponenteCombo> Componentes { get; } = new List<ComponenteCombo>();

    public Combo()
    {
        Categoria = CategoriaProducto.Combo;   // los combos siempre van en la pestaña Combos
    }

    public override TipoProducto Tipo
    {
        get { return TipoProducto.Combo; }
    }

    public override string Medida
    {
        get { return "combos"; }
    }

    public override int LimitePocas
    {
        get { return 5; }
    }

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

                // cuántos combos alcanzan con este producto (ej.: 3 flanes / 1 por combo = 3 combos)
                int alcanzan = c.Producto.Disponible / c.Cantidad;
                if (alcanzan < minimo)
                    minimo = alcanzan;   // el combo depende del producto que menos alcanza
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

    // Lo que se ahorra el cliente al comprar el combo
    public decimal Ahorro
    {
        get { return PrecioPorSeparado - Precio; }
    }

    // Ej.: "Mangú con los tres golpes + Jugo natural de chinola"
    public string Contenido
    {
        get
        {
            var partes = new List<string>();
            foreach (ComponenteCombo c in Componentes)
            {
                if (c.Cantidad > 1)
                    partes.Add($"{c.Cantidad} × {c.Producto.Nombre}");   // "2 × Mangú"
                else
                    partes.Add(c.Producto.Nombre);                        // "Mangú"
            }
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
