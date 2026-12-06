using System.Globalization;

namespace CapaPresentacion;

// TODO: Caja - Ventana que muestra el ticket después de cobrar (el mismo texto que se guardó en el .txt)
// Desde aquí se imprime: en una impresora de verdad o en "Microsoft Print to PDF" para guardarlo como PDF
public partial class FrmTicket : Form
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");

    public FrmTicket(string ticket, decimal devuelta)
    {
        InitializeComponent();
        txtTicket.Text = ticket;
        lblDevuelta.Text = "Devuelta: RD$ " + devuelta.ToString("N2", culturaRD);
    }

    // Para ver la copia de un ticket desde Pedidos del día (sin devuelta)
    public FrmTicket(string ticket, int idPedido) : this(ticket, 0m)
    {
        lblTitulo.Text = $"Ticket N.º {idPedido:D6}";
        lblInstruccion.Text = "Copia del ticket de este pedido.";
        lblDevuelta.Visible = false;
        btnNuevo.Text = "Cerrar";
    }

    // Al abrir, el cursor no se queda dentro del texto del ticket
    private void FrmTicket_Shown(object? sender, EventArgs e)
    {
        btnNuevo.Focus();
    }

    // TODO: Impresión - Abre la ventana de Windows para escoger la impresora (o "Microsoft Print to PDF")
    private void btnImprimir_Click(object? sender, EventArgs e)
    {
        ImpresoraTexto.Imprimir(this, txtTicket.Text, "Ticket - Cafetería Universitaria");
    }
}
