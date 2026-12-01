using System.Security.Cryptography;
using System.Text;

namespace CapaNegocios;

// TODO: Métodos de extensión - Clase estática con métodos que se "pegan" a string, como si fueran suyos
public static class ExtensionesTexto
{
    // TODO: Métodos de extensión - Convierte un texto en su código SHA-256 (64 letras y números en mayúscula)
    // Se usa así: "010203".ToSha256()  →  es el mismo código que guardó SQL Server con HASHBYTES
    public static string ToSha256(this string texto)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
        return Convert.ToHexString(bytes);
    }
}
