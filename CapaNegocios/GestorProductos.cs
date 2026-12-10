using System.Globalization;
using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// TODO: Tipos (record) - Resultado de guardar o desactivar: si salió bien y el mensaje para el usuario
public record ResultadoOperacion(bool Exito, string Mensaje);

// TODO: Arquitectura en capas - Clase de CapaNegocios; está entre FrmProductos (Presentación) y ProductoCD/ComboCD (Datos)
// TODO: Reglas de negocio - Valida nombre, precio, porciones y combos antes de guardar en la base
public class GestorProductos
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly ProductoCD productoCD = new ProductoCD();
    private readonly ComboCD comboCD = new ComboCD();

    // TODO: Llamadas asíncronas - Trae el menú completo, con los combos ya armados, y ordenado
    // TODO: Captura de error (try-catch) - Si la base falla, lanza ErrorConexionException (excepción propia)
    public async Task<List<Producto>> ObtenerTodosAsync()
    {
        List<_Producto> filas;
        List<_ComboDetalle> detallesCombos;
        try
        {
            filas = await productoCD.ObtenerTodosAsync();
            detallesCombos = await comboCD.ObtenerTodosAsync();
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo cargar el menú.", ex);
        }

        // TODO: Colecciones (Dictionary) - Guarda cada producto por su número para encontrarlo al instante
        var porId = new Dictionary<int, Producto>();
        var productos = new List<Producto>();
        foreach (_Producto fila in filas)
        {
            Producto p = ConvertirAProducto(fila);
            productos.Add(p);
            porId[p.IdProducto] = p;
        }

        // A cada combo se le agregan los productos que lleva
        // (cada fila de COMBO_DETALLE dice: este combo lleva este producto, tantas veces)
        foreach (_ComboDetalle d in detallesCombos)
        {
            if (!porId.ContainsKey(d.IdCombo) || !porId.ContainsKey(d.IdProducto))
                continue;   // el combo o el producto ya no existe

            if (porId[d.IdCombo] is Combo combo)
            {
                Producto parte = porId[d.IdProducto];
                combo.Componentes.Add(new ComponenteCombo(parte, d.Cantidad));
            }
        }

        productos.Sort();   // usa el CompareTo de Producto: por categoría y luego por nombre
        return productos;
    }

    // TODO: Búsqueda - Filtra por nombre sin importar mayúsculas ni tildes ("mangu" encuentra "Mangú")
    public List<Producto> Filtrar(List<Producto> productos, string texto, CategoriaProducto? categoria)
    {
        var resultado = new List<Producto>();
        string buscado = texto.Trim();

        foreach (Producto p in productos)
        {
            if (CoincideNombre(p, buscado) && CoincideCategoria(p, categoria))
                resultado.Add(p);
        }
        return resultado;
    }

    // Si no se escribió nada, sirve cualquiera; si no, el nombre tiene que contener lo escrito
    // IgnoreCase = no importa mayúscula o minúscula; IgnoreNonSpace = no importan las tildes
    private static bool CoincideNombre(Producto p, string buscado)
    {
        if (buscado.Length == 0)
            return true;

        int posicion = culturaRD.CompareInfo.IndexOf(p.Nombre, buscado,
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
        return posicion >= 0;   // -1 quiere decir que no lo encontró
    }

    // Si no se eligió categoría (null = "Todas"), sirve cualquiera
    private static bool CoincideCategoria(Producto p, CategoriaProducto? categoria)
    {
        if (categoria == null)
            return true;
        return p.Categoria == categoria;
    }

    // Guarda el producto: si no tiene Id es nuevo (INSERT); si ya tiene, se edita (UPDATE)
    // Los combos se guardan aparte, con sus productos, en una transacción (ComboCD)
    public async Task<ResultadoOperacion> GuardarAsync(Producto p)
    {
        string? error = Validar(p);
        if (error != null)
            return new ResultadoOperacion(false, error);

        try
        {
            _Producto fila = ConvertirAFila(p);
            bool guardado;

            if (p is Combo combo)
            {
                var detalles = new List<_ComboDetalle>();
                foreach (ComponenteCombo c in combo.Componentes)
                    detalles.Add(new _ComboDetalle(combo.IdProducto, c.Producto.IdProducto, c.Cantidad));

                await comboCD.GuardarAsync(fila, detalles);
                guardado = true;
            }
            else
            {
                if (p.IdProducto == 0)
                    guardado = await productoCD.InsertarAsync(fila);   // nuevo
                else
                    guardado = await productoCD.EditarAsync(fila);     // ya existía
            }

            if (!guardado)
                return new ResultadoOperacion(false, "No se encontró el producto. Actualice la lista.");
            return new ResultadoOperacion(true, $"\"{p.Nombre.Trim()}\" se guardó correctamente.");
        }
        catch (SqlException ex)
        {
            // 2627 y 2601 = SQL Server rechazó un nombre repetido (la restricción UNIQUE del nombre)
            if (ex.Number == 2627 || ex.Number == 2601)
                return new ResultadoOperacion(false, $"Ya existe un producto llamado \"{p.Nombre.Trim()}\".");

            throw new ErrorConexionException("No se pudo guardar el producto.", ex);
        }
    }

    // Saca el producto del menú (no se borra: los pedidos viejos lo siguen usando)
    public async Task<ResultadoOperacion> DesactivarAsync(Producto p)
    {
        try
        {
            bool hecho = await productoCD.EliminarAsync(p.IdProducto);
            if (!hecho)
                return new ResultadoOperacion(false, "No se encontró el producto. Actualice la lista.");
            return new ResultadoOperacion(true, $"\"{p.Nombre}\" se sacó del menú.");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo desactivar el producto.", ex);
        }
    }

    // Reglas del producto; devuelve el error o null si todo está bien
    private static string? Validar(Producto p)
    {
        if (string.IsNullOrWhiteSpace(p.Nombre))
            return "Escriba el nombre del producto.";

        if (p.Nombre.Trim().Length > 60)
            return "El nombre no puede pasar de 60 caracteres.";

        if (p.Precio <= 0)
            return "El precio debe ser mayor que cero.";

        if (p.Disponible < 0)
            return $"Las {p.Medida} disponibles no pueden ser negativas.";

        // Reglas que solo aplican a los combos
        if (p is Combo combo)
        {
            int piezas = 0;
            foreach (ComponenteCombo c in combo.Componentes)
            {
                if (c.Producto is Combo)
                    return "Un combo no puede llevar otro combo.";
                piezas += c.Cantidad;
            }

            if (piezas < 2)
                return "Un combo debe llevar por lo menos 2 productos.";

            if (combo.Precio >= combo.PrecioPorSeparado)
                return $"El combo debe costar menos que por separado (RD$ {combo.PrecioPorSeparado.ToString("N2", culturaRD)}).";
        }

        return null;
    }

    // Fila de la base (_Producto) → objeto de negocio (ComidaPreparada, ProductoEmpacado o Combo)
    private static Producto ConvertirAProducto(_Producto fila)
    {
        Producto p = Producto.Crear((TipoProducto)fila.Tipo);
        p.IdProducto = fila.IdProducto;
        p.Nombre = fila.Nombre;
        p.Categoria = (CategoriaProducto)fila.Categoria;
        p.Precio = fila.Precio;
        p.Disponible = fila.Disponible;   // en el Combo esto se ignora
        p.Activo = fila.Activo;
        return p;
    }

    // Objeto de negocio → fila de la base, para guardarla (el combo guarda 0 en disponible)
    private static _Producto ConvertirAFila(Producto p)
    {
        int disponible = p.Disponible;
        if (p is Combo)
            disponible = 0;   // el combo no tiene porciones propias: usa las de sus productos
        return new _Producto(p.IdProducto, p.Nombre.Trim(), (int)p.Categoria,
                             (int)p.Tipo, p.Precio, disponible, p.Activo);
    }
}
