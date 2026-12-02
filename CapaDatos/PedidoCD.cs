using Microsoft.Data.SqlClient;

namespace CapaDatos;

// TODO: Encapsulación - Atributos privados con propiedades públicas; representa una fila de ventas.PEDIDO
// TODO: Arquitectura en capas - Entidad (modelo) de CapaDatos
public class _Pedido
{
    private int idPedido;
    private DateTime fechaHora;
    private int idUsuario;
    private string nombreCajero;
    private int tipoCliente;
    private string? carnet;
    private int estado;
    private decimal subtotal;
    private decimal descuento;
    private decimal total;
    private decimal? montoRecibido;
    private string? motivoCancelacion;

    public int IdPedido { get => idPedido; set => idPedido = value; }
    public DateTime FechaHora { get => fechaHora; set => fechaHora = value; }
    public int IdUsuario { get => idUsuario; set => idUsuario = value; }
    public string NombreCajero { get => nombreCajero; set => nombreCajero = value; }   // viene de USUARIO (JOIN)
    public int TipoCliente { get => tipoCliente; set => tipoCliente = value; }
    public string? Carnet { get => carnet; set => carnet = value; }
    public int Estado { get => estado; set => estado = value; }
    public decimal Subtotal { get => subtotal; set => subtotal = value; }
    public decimal Descuento { get => descuento; set => descuento = value; }
    public decimal Total { get => total; set => total = value; }                        // columna calculada en SQL
    public decimal? MontoRecibido { get => montoRecibido; set => montoRecibido = value; }
    public string? MotivoCancelacion { get => motivoCancelacion; set => motivoCancelacion = value; }

    public _Pedido()
    {
        this.nombreCajero = string.Empty;
    }
}

// TODO: Encapsulación - Representa una fila de ventas.DETALLE_PEDIDO (una línea del ticket)
public class _DetallePedido
{
    private int idProducto;
    private string nombreProducto;
    private int cantidad;
    private decimal precioUnitario;

    public int IdProducto { get => idProducto; set => idProducto = value; }
    public string NombreProducto { get => nombreProducto; set => nombreProducto = value; }   // viene de PRODUCTO (JOIN)
    public int Cantidad { get => cantidad; set => cantidad = value; }
    public decimal PrecioUnitario { get => precioUnitario; set => precioUnitario = value; }

    public _DetallePedido()
    {
        this.nombreProducto = string.Empty;
    }

    public _DetallePedido(int idProducto, int cantidad, decimal precioUnitario)
    {
        this.idProducto = idProducto;
        this.nombreProducto = string.Empty;
        this.cantidad = cantidad;
        this.precioUnitario = precioUnitario;
    }
}

// TODO: Tipos (record) - Lo que devuelve guardar un pedido: su número, la hora, y si faltó algún producto
// IdProductoSinPorciones = 0 cuando todo salió bien
public record ResultadoGuardarPedido(int IdPedido, DateTime FechaHora, int IdProductoSinPorciones);

// TODO: Arquitectura en capas - Clase de CapaDatos; habla con PEDIDO, DETALLE_PEDIDO y las porciones de PRODUCTO
public class PedidoCD
{
    // TODO: Transacciones - Cobrar es varias instrucciones: o se guarda todo o no se guarda nada
    // porciones: cuántas porciones se le quitan a cada producto (número de producto → cantidad)
    public async Task<ResultadoGuardarPedido> GuardarPagadoAsync(
        _Pedido pedido, List<_DetallePedido> detalles, Dictionary<int, int> porciones)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var tran = (SqlTransaction)await con.BeginTransactionAsync();
        try
        {
            // 1. Se descuentan las porciones. El "AND disponible >= @cantidad" impide vender lo que ya no hay
            //    (por ejemplo, si otra caja vendió la última porción hace un segundo)
            foreach (KeyValuePair<int, int> par in porciones)
            {
                using var cmd = new SqlCommand(
                    @"UPDATE PRODUCTO SET disponible = disponible - @cantidad
                      WHERE id_producto = @id AND disponible >= @cantidad", con, tran);
                cmd.Parameters.AddWithValue("@cantidad", par.Value);
                cmd.Parameters.AddWithValue("@id", par.Key);

                if (await cmd.ExecuteNonQueryAsync() == 0)
                {
                    await tran.RollbackAsync();                                // no alcanzó: se deshace todo
                    return new ResultadoGuardarPedido(0, DateTime.Now, par.Key);
                }
            }

            // 2. Se guarda el pedido y SQL Server devuelve su número y la hora
            (int idPedido, DateTime fechaHora) = await InsertarPedidoAsync(con, tran, pedido);

            // 3. Se guardan las líneas del pedido
            await InsertarDetallesAsync(con, tran, idPedido, detalles);

            await tran.CommitAsync();                                          // todo bien: se confirma
            return new ResultadoGuardarPedido(idPedido, fechaHora, 0);
        }
        catch
        {
            await tran.RollbackAsync();
            throw;
        }
    }

    // Guarda un pedido cancelado con su motivo (no toca las porciones porque nunca se vendió)
    public async Task<ResultadoGuardarPedido> GuardarCanceladoAsync(_Pedido pedido, List<_DetallePedido> detalles)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var tran = (SqlTransaction)await con.BeginTransactionAsync();
        try
        {
            (int idPedido, DateTime fechaHora) = await InsertarPedidoAsync(con, tran, pedido);
            await InsertarDetallesAsync(con, tran, idPedido, detalles);
            await tran.CommitAsync();
            return new ResultadoGuardarPedido(idPedido, fechaHora, 0);
        }
        catch
        {
            await tran.RollbackAsync();
            throw;
        }
    }

    // Trae los pedidos de un día, con el nombre del cajero (para Pedidos del día y el Cierre)
    public async Task<List<_Pedido>> ObtenerPorFechaAsync(DateTime dia)
    {
        var lista = new List<_Pedido>();
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"SELECT p.id_pedido, p.fecha_hora, p.id_usuario, u.nombre_completo, p.tipo_cliente, p.carnet,
                     p.estado, p.subtotal, p.descuento, p.total, p.monto_recibido, p.motivo_cancelacion
              FROM ventas.PEDIDO p
              JOIN USUARIO u ON u.id_usuario = p.id_usuario
              WHERE CAST(p.fecha_hora AS DATE) = @dia
              ORDER BY p.id_pedido DESC", con);
        cmd.Parameters.AddWithValue("@dia", dia.Date);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new _Pedido
            {
                IdPedido = reader.GetInt32(0),
                FechaHora = reader.GetDateTime(1),
                IdUsuario = reader.GetInt32(2),
                NombreCajero = reader.GetString(3),
                TipoCliente = reader.GetByte(4),                                   // TINYINT → byte
                Carnet = reader.IsDBNull(5) ? null : reader.GetString(5),          // puede venir vacío (NULL)
                Estado = reader.GetByte(6),
                Subtotal = reader.GetDecimal(7),
                Descuento = reader.GetDecimal(8),
                Total = reader.GetDecimal(9),
                MontoRecibido = reader.IsDBNull(10) ? null : reader.GetDecimal(10),
                MotivoCancelacion = reader.IsDBNull(11) ? null : reader.GetString(11)
            });
        }
        return lista;
    }

    // Trae las líneas de un pedido con el nombre de cada producto (para volver a ver el ticket)
    public async Task<List<_DetallePedido>> ObtenerDetallesAsync(int idPedido)
    {
        var lista = new List<_DetallePedido>();
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"SELECT d.id_producto, pr.nombre, d.cantidad, d.precio_unitario
              FROM ventas.DETALLE_PEDIDO d
              JOIN PRODUCTO pr ON pr.id_producto = d.id_producto
              WHERE d.id_pedido = @id
              ORDER BY d.id_detalle", con);
        cmd.Parameters.AddWithValue("@id", idPedido);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new _DetallePedido
            {
                IdProducto = reader.GetInt32(0),
                NombreProducto = reader.GetString(1),
                Cantidad = reader.GetInt32(2),
                PrecioUnitario = reader.GetDecimal(3)
            });
        }
        return lista;
    }

    // Cambia el estado de un pedido, solo si está en el estado que se espera
    // Ej.: de Pagado (2) a Entregado (3). Si alguien ya lo cambió, no hace nada y devuelve false
    public async Task<bool> CambiarEstadoAsync(int idPedido, int estadoActual, int estadoNuevo)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"UPDATE ventas.PEDIDO SET estado = @nuevo
              WHERE id_pedido = @id AND estado = @actual", con);
        cmd.Parameters.AddWithValue("@nuevo", estadoNuevo);
        cmd.Parameters.AddWithValue("@id", idPedido);
        cmd.Parameters.AddWithValue("@actual", estadoActual);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Escribe la fila de PEDIDO; OUTPUT devuelve el número y la hora que puso SQL Server
    private static async Task<(int, DateTime)> InsertarPedidoAsync(SqlConnection con, SqlTransaction tran, _Pedido p)
    {
        using var cmd = new SqlCommand(
            @"INSERT INTO ventas.PEDIDO
                  (id_usuario, tipo_cliente, carnet, estado, subtotal, descuento, monto_recibido, motivo_cancelacion)
              OUTPUT INSERTED.id_pedido, INSERTED.fecha_hora
              VALUES (@usuario, @tipo, @carnet, @estado, @subtotal, @descuento, @recibido, @motivo)", con, tran);
        cmd.Parameters.AddWithValue("@usuario", p.IdUsuario);
        cmd.Parameters.AddWithValue("@tipo", p.TipoCliente);
        cmd.Parameters.AddWithValue("@carnet", (object?)p.Carnet ?? DBNull.Value);          // null en C# → NULL en SQL
        cmd.Parameters.AddWithValue("@estado", p.Estado);
        cmd.Parameters.AddWithValue("@subtotal", p.Subtotal);
        cmd.Parameters.AddWithValue("@descuento", p.Descuento);
        cmd.Parameters.AddWithValue("@recibido", (object?)p.MontoRecibido ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@motivo", (object?)p.MotivoCancelacion ?? DBNull.Value);

        using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        return (reader.GetInt32(0), reader.GetDateTime(1));
    }

    // Escribe cada línea del pedido en DETALLE_PEDIDO
    private static async Task InsertarDetallesAsync(SqlConnection con, SqlTransaction tran, int idPedido,
                                                    List<_DetallePedido> detalles)
    {
        foreach (_DetallePedido d in detalles)
        {
            using var cmd = new SqlCommand(
                @"INSERT INTO ventas.DETALLE_PEDIDO (id_pedido, id_producto, cantidad, precio_unitario)
                  VALUES (@pedido, @producto, @cantidad, @precio)", con, tran);
            cmd.Parameters.AddWithValue("@pedido", idPedido);
            cmd.Parameters.AddWithValue("@producto", d.IdProducto);
            cmd.Parameters.AddWithValue("@cantidad", d.Cantidad);
            cmd.Parameters.AddWithValue("@precio", d.PrecioUnitario);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}