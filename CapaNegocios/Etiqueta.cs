using System.Reflection;

namespace CapaNegocios;

// TODO: Atributo propio - Etiqueta que se pega a un valor de enum con el texto que se ve en pantalla
[AttributeUsage(AttributeTargets.Field)]
public class Etiqueta : Attribute
{
    public string Texto { get; }

    public Etiqueta(string texto)
    {
        Texto = texto;
    }
}

// TODO: Métodos de extensión - Agrega el método ObtenerEtiqueta() a cualquier enum
public static class ExtensionesEnum
{
    // TODO: Reflection - Revisa en tiempo de ejecución si el valor tiene [Etiqueta] y devuelve su texto
    public static string ObtenerEtiqueta(this Enum valor)
    {
        FieldInfo? campo = valor.GetType().GetField(valor.ToString());
        Etiqueta? etiqueta = campo?.GetCustomAttribute<Etiqueta>();

        // Si el valor no tiene etiqueta, se usa su nombre normal (ej. "Desayuno")
        return etiqueta?.Texto ?? valor.ToString();
    }
}