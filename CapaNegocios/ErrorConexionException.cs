namespace CapaNegocios;

// TODO: Excepciones propias - Se lanza cuando la base de datos no responde; el formulario la atrapa y avisa sin cerrarse
public class ErrorConexionException : Exception
{
    public ErrorConexionException(string mensaje, Exception causa)
        : base(mensaje, causa)
    {
    }
}
