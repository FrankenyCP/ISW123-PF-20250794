namespace CapaNegocios;

// TODO: Enumeraciones - Tipo de producto; los números son los mismos de la columna tipo en PRODUCTO
// TODO: Atributo propio - [Etiqueta] da el texto con espacio que se muestra en pantalla
public enum TipoProducto
{
    [Etiqueta("Comida preparada")]
    ComidaPreparada = 1,

    [Etiqueta("Producto empacado")]
    ProductoEmpacado = 2,

    [Etiqueta("Combo")]
    Combo = 3
}
