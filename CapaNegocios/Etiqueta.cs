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
        // 1. Se busca el valor dentro de su enum (ej.: el campo "DocenteEmpleado" de TipoCliente)
        FieldInfo? campo = valor.GetType().GetField(valor.ToString());
        if (campo == null)
            return valor.ToString();   // un número que no es ningún valor del enum

        // 2. Se le pregunta si tiene el atributo [Etiqueta] pegado
        Etiqueta? etiqueta = campo.GetCustomAttribute<Etiqueta>();
        if (etiqueta == null)
            return valor.ToString();   // no tiene etiqueta: se usa su nombre normal (ej. "Desayuno")

        // 3. Tiene etiqueta: se devuelve su texto (ej. "Docente / Empleado")
        return etiqueta.Texto;
    }
}