using System.ComponentModel;
using System.Drawing.Printing;
using System.Globalization;

namespace CapaPresentacion;

// TODO: Caja - Ventana que muestra el ticket después de cobrar (el mismo texto que se guardó en el .txt)
// Desde aquí se imprime: en una impresora de verdad o en "Microsoft Print to PDF" para guardarlo como PDF
public partial class FrmTicket : Form
{
    private static readonly CultureInfo culturaRD = new CultureInfo("es-DO");
    private readonly string[] lineas;      // el ticket separado en renglones, para imprimirlo
    private int siguienteLinea = 0;        // por cuál renglón va la impresión

    public FrmTicket(string ticket, decimal devuelta)
    {
        InitializeComponent();
        txtTicket.Text = ticket;
        lineas = ticket.Replace("\r", "").Split('\n');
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
        using PrintDocument documento = new PrintDocument();
        documento.DocumentName = "Ticket - Cafetería Universitaria";
        documento.PrintPage += Documento_PrintPage;

        using PrintDialog dialogo = new PrintDialog();
        dialogo.Document = documento;
        dialogo.UseEXDialog = true;   // la ventana moderna de Windows
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            siguienteLinea = 0;
            documento.Print();
        }
        catch (Exception ex) when (ex is InvalidPrinterException || ex is Win32Exception)
        {
            MessageBox.Show(this, $"No se pudo imprimir: {ex.Message}", "Imprimir",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Windows llama este método por cada hoja: se dibujan los renglones del ticket uno debajo del otro
    private void Documento_PrintPage(object? sender, PrintPageEventArgs e)
    {
        if (e.Graphics == null) return;

        using Font letra = new Font("Consolas", 9.5F);   // letra de ancho fijo: las columnas quedan alineadas
        float alto = letra.GetHeight(e.Graphics);
        float y = e.MarginBounds.Top;

        while (siguienteLinea < lineas.Length)
        {
            if (y + alto > e.MarginBounds.Bottom)
            {
                e.HasMorePages = true;   // no cabe: sigue en otra hoja
                return;
            }
            e.Graphics.DrawString(lineas[siguienteLinea], letra, Brushes.Black, e.MarginBounds.Left, y);
            y += alto;
            siguienteLinea++;
        }
        e.HasMorePages = false;
    }
}
