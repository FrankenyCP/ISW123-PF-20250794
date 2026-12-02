namespace CapaNegocios;

// TODO: Enumeraciones - Tipo de cliente; los números son los mismos de la columna tipo_cliente en PEDIDO
// TODO: Atributo propio - [Etiqueta] da el texto que se ve en la Caja y en el ticket
public enum TipoCliente
{
    [Etiqueta("Estudiante")]
    Estudiante = 1,

    [Etiqueta("Docente / Empleado")]
    DocenteEmpleado = 2,

    [Etiqueta("Visitante")]
    Visitante = 3
}