namespace CapaNegocios;

// TODO: Eventos - Datos que viajan con el aviso de porciones bajas: qué producto y cuántas quedan
public class PorcionesBajasEventArgs : EventArgs
{
    public string NombreProducto { get; }
    public int Quedan { get; }
    public string Medida { get; }
    public bool Agotado
    {
        get { return Quedan == 0; }
    }

    public PorcionesBajasEventArgs(Producto producto)
    {
        NombreProducto = producto.Nombre;
        Quedan = producto.Disponible;
        Medida = producto.Medida;
    }

    // Ej.: "Flan de vainilla: quedan 2 porciones" o "Flan de vainilla: AGOTADO"
    public string Texto
    {
        get
        {
            if (Agotado)
                return $"{NombreProducto}: AGOTADO";
            return $"{NombreProducto}: quedan {Quedan} {Medida}";
        }
    }
}

// TODO: Eventos - Segundo suscriptor del aviso: anota cada aviso en un archivo .txt para el administrador
public static class RegistroAvisos
{
    private static readonly string carpeta = Path.Combine(AppContext.BaseDirectory, "Avisos");

    // Tiene la misma forma que pide EventHandler<PorcionesBajasEventArgs>: (object? sender, argumentos)
    public static void Anotar(object? sender, PorcionesBajasEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(carpeta);
            string archivo = Path.Combine(carpeta, $"avisos_{DateTime.Now:yyyy-MM-dd}.txt");
            File.AppendAllText(archivo, $"{DateTime.Now:HH:mm:ss}  {e.Texto}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // si no se puede escribir el archivo, la venta sigue igual: el aviso es un extra
        }
    }
}
