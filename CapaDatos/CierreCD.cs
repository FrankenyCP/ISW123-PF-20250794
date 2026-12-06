using Microsoft.Data.SqlClient;

namespace CapaDatos;

// TODO: Encapsulación - Representa una fila de ventas.CIERRE (el cierre de un día)
public class _Cierre
{
    private int idCierre;
    private DateTime fechaCierre;
    private int idUsuario;
    private string nombreUsuario;
    private decimal totalVendido;
    private int cantidadPedidos;
    private int pedidosCancelados;

    public int IdCierre { get => idCierre; set => idCierre = value; }
    public DateTime FechaCierre { get => fechaCierre; set => fechaCierre = value; }
    public int IdUsuario { get => idUsuario; set => idUsuario = value; }
    public string NombreUsuario { get => nombreUsuario; set => nombreUsuario = value; }   // viene de USUARIO (JOIN)
    public decimal TotalVendido { get => totalVendido; set => totalVendido = value; }
    public int CantidadPedidos { get => cantidadPedidos; set => cantidadPedidos = value; }
    public int PedidosCancelados { get => pedidosCancelados; set => pedidosCancelados = value; }

    public _Cierre()
    {
        this.nombreUsuario = string.Empty;
    }
}

// Cuánto se vendió de un producto en el día (resultado de un GROUP BY)
public class _VentaProducto
{
    public string Nombre { get; set; } = string.Empty;
    public int Categoria { get; set; }
    public int Cantidad { get; set; }
    public decimal Importe { get; set; }
}

// TODO: Arquitectura en capas - Clase de CapaDatos; habla con ventas.CIERRE y resume las ventas del día
public class CierreCD
{
    // El cierre de un día, o null si ese día todavía no se ha cerrado
    public async Task<_Cierre?> ObtenerPorFechaAsync(DateTime dia)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"SELECT c.id_cierre, c.fecha_cierre, c.id_usuario, u.nombre_completo,
                     c.total_vendido, c.cantidad_pedidos, c.pedidos_cancelados
              FROM ventas.CIERRE c
              JOIN USUARIO u ON u.id_usuario = c.id_usuario
              WHERE c.fecha_cierre = @dia", con);
        cmd.Parameters.AddWithValue("@dia", dia.Date);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

        return new _Cierre
        {
            IdCierre = reader.GetInt32(0),
            FechaCierre = reader.GetDateTime(1),
            IdUsuario = reader.GetInt32(2),
            NombreUsuario = reader.GetString(3),
            TotalVendido = reader.GetDecimal(4),
            CantidadPedidos = reader.GetInt32(5),
            PedidosCancelados = reader.GetInt32(6)
        };
    }

    // Lo vendido de cada producto en el día, del más vendido al menos (solo pedidos Pagados = 2 y Entregados = 3)
    public async Task<List<_VentaProducto>> ObtenerVentasPorProductoAsync(DateTime dia)
    {
        var lista = new List<_VentaProducto>();
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"SELECT pr.nombre, pr.categoria, SUM(d.cantidad), SUM(d.cantidad * d.precio_unitario)
              FROM ventas.DETALLE_PEDIDO d
              JOIN ventas.PEDIDO p ON p.id_pedido = d.id_pedido
              JOIN PRODUCTO pr ON pr.id_producto = d.id_producto
              WHERE CAST(p.fecha_hora AS DATE) = @dia AND p.estado IN (2, 3)
              GROUP BY pr.nombre, pr.categoria
              ORDER BY SUM(d.cantidad) DESC, pr.nombre", con);
        cmd.Parameters.AddWithValue("@dia", dia.Date);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new _VentaProducto
            {
                Nombre = reader.GetString(0),
                Categoria = reader.GetByte(1),
                Cantidad = reader.GetInt32(2),
                Importe = reader.GetDecimal(3)
            });
        }
        return lista;
    }

    // Guarda el cierre del día (la tabla no deja dos cierres con la misma fecha: UQ_CIERRE_fecha)
    public async Task<bool> InsertarAsync(_Cierre c)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"INSERT INTO ventas.CIERRE (fecha_cierre, id_usuario, total_vendido, cantidad_pedidos, pedidos_cancelados)
              VALUES (@fecha, @usuario, @total, @pedidos, @cancelados)", con);
        cmd.Parameters.AddWithValue("@fecha", c.FechaCierre.Date);
        cmd.Parameters.AddWithValue("@usuario", c.IdUsuario);
        cmd.Parameters.AddWithValue("@total", c.TotalVendido);
        cmd.Parameters.AddWithValue("@pedidos", c.CantidadPedidos);
        cmd.Parameters.AddWithValue("@cancelados", c.PedidosCancelados);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
