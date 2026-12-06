using Microsoft.Data.SqlClient;

namespace CapaDatos;

// TODO: Encapsulación - Representa una fila de ventas.CUADRE (el cierre de turno de un cajero)
public class _Cuadre
{
    private int idCuadre;
    private DateTime fechaHora;
    private int idUsuario;
    private string nombreCajero;
    private int pedidos;
    private decimal totalSistema;
    private decimal efectivoContado;
    private decimal diferencia;
    private string? nota;

    public int IdCuadre { get => idCuadre; set => idCuadre = value; }
    public DateTime FechaHora { get => fechaHora; set => fechaHora = value; }
    public int IdUsuario { get => idUsuario; set => idUsuario = value; }
    public string NombreCajero { get => nombreCajero; set => nombreCajero = value; }   // viene de USUARIO (JOIN)
    public int Pedidos { get => pedidos; set => pedidos = value; }
    public decimal TotalSistema { get => totalSistema; set => totalSistema = value; }
    public decimal EfectivoContado { get => efectivoContado; set => efectivoContado = value; }
    public decimal Diferencia { get => diferencia; set => diferencia = value; }        // columna calculada en SQL
    public string? Nota { get => nota; set => nota = value; }

    public _Cuadre()
    {
        this.nombreCajero = string.Empty;
    }
}

// TODO: Arquitectura en capas - Clase de CapaDatos; habla con ventas.CUADRE y suma las ventas del turno
public class CuadreCD
{
    // La hora del último cierre de turno de un cajero en ese día, o null si todavía no ha cerrado ninguno
    public async Task<DateTime?> UltimoDelDiaAsync(int idUsuario, DateTime dia)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"SELECT MAX(fecha_hora) FROM ventas.CUADRE
              WHERE id_usuario = @usuario AND CAST(fecha_hora AS DATE) = @dia", con);
        cmd.Parameters.AddWithValue("@usuario", idUsuario);
        cmd.Parameters.AddWithValue("@dia", dia.Date);

        object? resultado = await cmd.ExecuteScalarAsync();
        return resultado is DateTime hora ? hora : null;   // MAX de nada devuelve NULL (DBNull)
    }

    // Cuántos pedidos cobró el cajero desde una hora y cuánto suman (solo Pagados = 2 y Entregados = 3)
    public async Task<(int Pedidos, decimal Total)> VentasDesdeAsync(int idUsuario, DateTime desde)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"SELECT COUNT(*), ISNULL(SUM(total), 0) FROM ventas.PEDIDO
              WHERE id_usuario = @usuario AND estado IN (2, 3)
                AND fecha_hora > @desde AND CAST(fecha_hora AS DATE) = CAST(@desde AS DATE)", con);
        cmd.Parameters.AddWithValue("@usuario", idUsuario);
        cmd.Parameters.AddWithValue("@desde", desde);

        using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        return (reader.GetInt32(0), reader.GetDecimal(1));
    }

    // Guarda el cierre de turno; devuelve la hora que puso SQL Server
    public async Task<DateTime> InsertarAsync(_Cuadre c)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"INSERT INTO ventas.CUADRE (id_usuario, pedidos, total_sistema, efectivo_contado, nota)
              OUTPUT INSERTED.fecha_hora
              VALUES (@usuario, @pedidos, @sistema, @contado, @nota)", con);
        cmd.Parameters.AddWithValue("@usuario", c.IdUsuario);
        cmd.Parameters.AddWithValue("@pedidos", c.Pedidos);
        cmd.Parameters.AddWithValue("@sistema", c.TotalSistema);
        cmd.Parameters.AddWithValue("@contado", c.EfectivoContado);
        cmd.Parameters.AddWithValue("@nota", (object?)c.Nota ?? DBNull.Value);
        return (DateTime)(await cmd.ExecuteScalarAsync())!;
    }

    // Los cierres de turno de un día, con el nombre del cajero (para el Cierre del día)
    public async Task<List<_Cuadre>> ObtenerPorFechaAsync(DateTime dia)
    {
        var lista = new List<_Cuadre>();
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"SELECT c.id_cuadre, c.fecha_hora, c.id_usuario, u.nombre_completo, c.pedidos,
                     c.total_sistema, c.efectivo_contado, c.diferencia, c.nota
              FROM ventas.CUADRE c
              JOIN USUARIO u ON u.id_usuario = c.id_usuario
              WHERE CAST(c.fecha_hora AS DATE) = @dia
              ORDER BY c.fecha_hora", con);
        cmd.Parameters.AddWithValue("@dia", dia.Date);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new _Cuadre
            {
                IdCuadre = reader.GetInt32(0),
                FechaHora = reader.GetDateTime(1),
                IdUsuario = reader.GetInt32(2),
                NombreCajero = reader.GetString(3),
                Pedidos = reader.GetInt32(4),
                TotalSistema = reader.GetDecimal(5),
                EfectivoContado = reader.GetDecimal(6),
                Diferencia = reader.GetDecimal(7),
                Nota = reader.IsDBNull(8) ? null : reader.GetString(8)
            });
        }
        return lista;
    }
}
