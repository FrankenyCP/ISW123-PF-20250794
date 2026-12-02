using System.Globalization;
using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// TODO: Tipos (record) - Resultado de guardar o desactivar: si salió bien y el mensaje para el usuario
public record ResultadoOperacion(bool Exito, string Mensaje);

// TODO: Arquitectura en capas - Clase de CapaNegocios; está entre FrmProductos (Presentación) y ProductoCD (Datos)
// TODO: Reglas de negocio - Valida nombre, precio y porciones antes de guardar en la base
public class GestorProductos
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly ProductoCD productoCD = new ProductoCD();

    // TODO: Llamadas asíncronas - Trae el menú completo, ya convertido en objetos Producto y ordenado
    // TODO: Captura de error (try-catch) - Si la base falla, lanza ErrorConexionException (excepción propia)
    public async Task<List<Producto>> ObtenerTodosAsync()
    {
        List<_Producto> filas;
        try
        {
            filas = await productoCD.ObtenerTodosAsync();
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo cargar el menú.", ex);
        }

        var productos = new List<Producto>();
        foreach (_Producto fila in filas)
            productos.Add(ConvertirAProducto(fila));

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
            bool coincideNombre = buscado.Length == 0 ||
                culturaRD.CompareInfo.IndexOf(p.Nombre, buscado,
                    CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

            bool coincideCategoria = categoria == null || p.Categoria == categoria;

            if (coincideNombre && coincideCategoria)
                resultado.Add(p);
        }
        return resultado;
    }

    // Guarda el producto: si no tiene Id es nuevo (INSERT); si ya tiene, se edita (UPDATE)
    public async Task<ResultadoOperacion> GuardarAsync(Producto p)
    {
        string? error = Validar(p);
        if (error != null)
            return new ResultadoOperacion(false, error);

        try
        {
            _Producto fila = ConvertirAFila(p);
            bool guardado = p.IdProducto == 0
                ? await productoCD.InsertarAsync(fila)
                : await productoCD.EditarAsync(fila);

            return guardado
                ? new ResultadoOperacion(true, $"\"{p.Nombre.Trim()}\" se guardó correctamente.")
                : new ResultadoOperacion(false, "No se encontró el producto. Actualice la lista.");
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            // 2627 y 2601 = SQL Server rechazó un nombre repetido (la restricción UNIQUE del nombre)
            return new ResultadoOperacion(false, $"Ya existe un producto llamado \"{p.Nombre.Trim()}\".");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo guardar el producto.", ex);
        }
    }

    // Saca el producto del menú (no se borra: los pedidos viejos lo siguen usando)
    public async Task<ResultadoOperacion> DesactivarAsync(Producto p)
    {
        try
        {
            bool hecho = await productoCD.EliminarAsync(p.IdProducto);
            return hecho
                ? new ResultadoOperacion(true, $"\"{p.Nombre}\" se sacó del menú.")
                : new ResultadoOperacion(false, "No se encontró el producto. Actualice la lista.");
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

        return null;
    }

    // Fila de la base (_Producto) → objeto de negocio (ComidaPreparada o ProductoEmpacado)
    private static Producto ConvertirAProducto(_Producto fila)
    {
        Producto p = Producto.Crear((TipoProducto)fila.Tipo);
        p.IdProducto = fila.IdProducto;
        p.Nombre = fila.Nombre;
        p.Categoria = (CategoriaProducto)fila.Categoria;
        p.Precio = fila.Precio;
        p.Disponible = fila.Disponible;
        p.Activo = fila.Activo;
        return p;
    }

    // Objeto de negocio → fila de la base, para guardarla
    private static _Producto ConvertirAFila(Producto p)
    {
        return new _Producto(p.IdProducto, p.Nombre.Trim(), (int)p.Categoria,
                             (int)p.Tipo, p.Precio, p.Disponible, p.Activo);
    }
}