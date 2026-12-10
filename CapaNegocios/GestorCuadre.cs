using System.Globalization;
using CapaDatos;
using Microsoft.Data.SqlClient;

namespace CapaNegocios;

// TODO: Tipos (record) - El turno que se va a cerrar: desde qué hora, cuántos pedidos y cuánto debe haber en la gaveta.
// Un record es una clase pequeña que solo sirve para llevar datos juntos; se crea en una sola línea.
public record TurnoActual(DateTime Desde, int Pedidos, decimal TotalSistema);

// Un cierre de turno ya guardado (para mostrarlo en el Cierre del día)
public class CuadreRegistrado
{
    public DateTime FechaHora { get; set; }
    public int IdUsuario { get; set; }
    public string Cajero { get; set; } = string.Empty;
    public int Pedidos { get; set; }
    public decimal TotalSistema { get; set; }
    public decimal EfectivoContado { get; set; }
    public decimal Diferencia { get; set; }
    public string? Nota { get; set; }
}

// TODO: Arquitectura en capas - Clase de CapaNegocios; está entre FrmCuadre (Presentación) y CuadreCD (Datos)
// TODO: Reglas de negocio - Cada cajero cuadra su efectivo al terminar su turno; si hay diferencia, la explica
public class GestorCuadre
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly CuadreCD cuadreCD = new CuadreCD();

    // El turno del usuario que está en el sistema: desde su último cierre de turno de hoy (o desde que empezó el día)
    public async Task<TurnoActual> ObtenerTurnoActualAsync()
    {
        try
        {
            // El turno empieza en el último cierre de turno de hoy; si no ha cerrado ninguno, desde que empezó el día
            DateTime? ultimoCierre = await cuadreCD.UltimoDelDiaAsync(Sesion.IdUsuario, DateTime.Today);
            DateTime desde;
            if (ultimoCierre == null)
                desde = DateTime.Today;
            else
                desde = ultimoCierre.Value;

            // VentasDesdeAsync devuelve dos datos juntos (una "tupla"): cuántos pedidos y cuánto suman
            (int pedidos, decimal total) = await cuadreCD.VentasDesdeAsync(Sesion.IdUsuario, desde);
            return new TurnoActual(desde, pedidos, total);
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudieron leer las ventas del turno.", ex);
        }
    }

    // TODO: Switch con patrones - Requisito del enunciado: patrones relacionales (> 0, < 0).
    // Describe la diferencia entre lo que contó el cajero y lo que dice el sistema. Se lee así:
    //   - si es 0             → entonces "Cuadra exacto"
    //   - si es mayor que 0   → entonces sobró dinero
    //   - si es menor que 0   → entonces faltó dinero (se le quita el signo para mostrarlo)
    public static string DescribirDiferencia(decimal diferencia)
    {
        return diferencia switch
        {
            0m => "Cuadra exacto",
            > 0m => "Sobrante de RD$ " + diferencia.ToString("N2", culturaRD),
            < 0m => "Faltante de RD$ " + (-diferencia).ToString("N2", culturaRD)
        };
    }

    // Guarda el cierre del turno con lo que contó el cajero
    public async Task<ResultadoOperacion> CerrarTurnoAsync(TurnoActual turno, decimal efectivoContado, string nota)
    {
        nota = nota.Trim();
        decimal diferencia = efectivoContado - turno.TotalSistema;

        if (turno.Pedidos == 0)
            return new ResultadoOperacion(false, "No ha cobrado pedidos desde su último cierre de turno.");
        if (efectivoContado < 0)
            return new ResultadoOperacion(false, "El efectivo contado no puede ser negativo.");
        if (diferencia != 0 && nota.Length < 5)
            return new ResultadoOperacion(false, "Hay una diferencia: explique en la nota qué pasó (mínimo 5 letras).");
        if (nota.Length > 150)
            return new ResultadoOperacion(false, "La nota no puede pasar de 150 caracteres.");

        // Si no escribió nota, en la base se guarda vacía (NULL)
        string? notaParaGuardar = null;
        if (nota.Length > 0)
            notaParaGuardar = nota;

        try
        {
            await cuadreCD.InsertarAsync(new _Cuadre
            {
                IdUsuario = Sesion.IdUsuario,
                Pedidos = turno.Pedidos,
                TotalSistema = turno.TotalSistema,
                EfectivoContado = efectivoContado,
                Nota = notaParaGuardar
            });
            return new ResultadoOperacion(true, $"Turno cerrado. {DescribirDiferencia(diferencia)}.");
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudo guardar el cierre de turno.", ex);
        }
    }

    // Los cierres de turno de un día (los usa GestorCierre para el reporte)
    public async Task<List<CuadreRegistrado>> ObtenerDelDiaAsync(DateTime dia)
    {
        List<_Cuadre> filas;
        try
        {
            filas = await cuadreCD.ObtenerPorFechaAsync(dia);
        }
        catch (SqlException ex)
        {
            throw new ErrorConexionException("No se pudieron leer los cierres de turno.", ex);
        }

        var lista = new List<CuadreRegistrado>();
        foreach (_Cuadre f in filas)
        {
            lista.Add(new CuadreRegistrado
            {
                FechaHora = f.FechaHora,
                IdUsuario = f.IdUsuario,
                Cajero = f.NombreCajero,
                Pedidos = f.Pedidos,
                TotalSistema = f.TotalSistema,
                EfectivoContado = f.EfectivoContado,
                Diferencia = f.Diferencia,
                Nota = f.Nota
            });
        }
        return lista;
    }
}
