using Microsoft.Data.SqlClient;

namespace CapaDatos;

// TODO: Encapsulación - Atributos privados con propiedades públicas; representa una fila de la tabla PRODUCTO
// TODO: Arquitectura en capas - Entidad (modelo) de CapaDatos
public class _Producto
{
    private int idProducto;
    private string nombre;
    private int categoria;
    private int tipo;
    private decimal precio;
    private int disponible;
    private bool activo;

    public int IdProducto { get => idProducto; set => idProducto = value; }
    public string Nombre { get => nombre; set => nombre = value; }
    public int Categoria { get => categoria; set => categoria = value; }
    public int Tipo { get => tipo; set => tipo = value; }
    public decimal Precio { get => precio; set => precio = value; }
    public int Disponible { get => disponible; set => disponible = value; }
    public bool Activo { get => activo; set => activo = value; }

    // Constructor vacío: deja el nombre vacío para evitar valores null
    public _Producto()
    {
        this.nombre = string.Empty;
        this.activo = true;
    }

    // Constructor con todos los datos: se usa al leer una fila de la base de datos
    public _Producto(int idProducto, string nombre, int categoria, int tipo, decimal precio, int disponible, bool activo)
    {
        this.idProducto = idProducto;
        this.nombre = nombre;
        this.categoria = categoria;
        this.tipo = tipo;
        this.precio = precio;
        this.disponible = disponible;
        this.activo = activo;
    }
}

// TODO: Arquitectura en capas - Clase de CapaDatos; solo habla con la tabla PRODUCTO, sin reglas de negocio
// TODO: Interfaces y genéricos - Cumple la interfaz ICrudAsync<_Producto>
public class ProductoCD : ICrudAsync<_Producto>
{
    private const string Columnas =
        "id_producto, nombre, categoria, tipo, precio, disponible, activo";

    // Trae todos los productos, activos e inactivos (para la pantalla Menú y porciones del administrador)
    // TODO: Llamadas asíncronas - Consulta la base sin congelar la ventana
    public async Task<List<_Producto>> ObtenerTodosAsync()
    {
        var lista = new List<_Producto>();
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            $"SELECT {Columnas} FROM PRODUCTO ORDER BY categoria, nombre", con);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            lista.Add(LeerProducto(reader));
        return lista;
    }

    // Trae solo los productos activos (es el menú que verá la cajera en la Caja)
    public async Task<List<_Producto>> ObtenerActivosAsync()
    {
        var lista = new List<_Producto>();
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            $"SELECT {Columnas} FROM PRODUCTO WHERE activo = 1 ORDER BY categoria, nombre", con);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            lista.Add(LeerProducto(reader));
        return lista;
    }

    // Guarda un producto nuevo en el menú
    public async Task<bool> InsertarAsync(_Producto p)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"INSERT INTO PRODUCTO (nombre, categoria, tipo, precio, disponible, activo)
              VALUES (@nombre, @categoria, @tipo, @precio, @disponible, @activo)", con);
        cmd.Parameters.AddWithValue("@nombre", p.Nombre);
        cmd.Parameters.AddWithValue("@categoria", p.Categoria);
        cmd.Parameters.AddWithValue("@tipo", p.Tipo);
        cmd.Parameters.AddWithValue("@precio", p.Precio);
        cmd.Parameters.AddWithValue("@disponible", p.Disponible);
        cmd.Parameters.AddWithValue("@activo", p.Activo);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Cambia los datos del producto; también se usa para reponer las porciones del día
    public async Task<bool> EditarAsync(_Producto p)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"UPDATE PRODUCTO SET nombre = @nombre, categoria = @categoria, tipo = @tipo,
                     precio = @precio, disponible = @disponible, activo = @activo
              WHERE id_producto = @id", con);
        cmd.Parameters.AddWithValue("@nombre", p.Nombre);
        cmd.Parameters.AddWithValue("@categoria", p.Categoria);
        cmd.Parameters.AddWithValue("@tipo", p.Tipo);
        cmd.Parameters.AddWithValue("@precio", p.Precio);
        cmd.Parameters.AddWithValue("@disponible", p.Disponible);
        cmd.Parameters.AddWithValue("@activo", p.Activo);
        cmd.Parameters.AddWithValue("@id", p.IdProducto);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // "Eliminar" un producto es sacarlo del menú: no se borra porque los pedidos viejos lo siguen usando
    public async Task<bool> EliminarAsync(int id)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            "UPDATE PRODUCTO SET activo = 0 WHERE id_producto = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Convierte una fila de la consulta en un objeto _Producto (así no se repite en cada método)
    private static _Producto LeerProducto(SqlDataReader reader)
    {
        return new _Producto(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetByte(2),        // categoria es TINYINT en SQL Server → byte en C#
            reader.GetByte(3),        // tipo también es TINYINT
            reader.GetDecimal(4),
            reader.GetInt32(5),
            reader.GetBoolean(6));
    }
}