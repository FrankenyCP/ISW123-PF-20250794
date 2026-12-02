namespace CapaNegocios;

// TODO: Enumeraciones - Categorías del menú; los números son los mismos de la columna categoria en PRODUCTO
public enum CategoriaProducto
{
    Desayuno = 1,
    Almuerzo = 2,
    Bebida = 3,
    Merienda = 4,
    Postre = 5,

    [Etiqueta("Combos")]
    Combo = 6
}
