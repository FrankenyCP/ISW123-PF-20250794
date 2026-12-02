namespace CapaNegocios;

// TODO: Enumeraciones - Estados del pedido (RN4); los números son los mismos de la columna estado en PEDIDO
// Abierto → Pagado → Entregado, o Abierto → Cancelado
public enum EstadoPedido
{
    Abierto = 1,
    Pagado = 2,
    Entregado = 3,
    Cancelado = 4
}