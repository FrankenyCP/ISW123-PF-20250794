using System.ComponentModel;
using System.Drawing.Printing;

namespace CapaPresentacion;

// TODO: Impresión - Imprime cualquier texto (ticket o reporte) en la impresora que se escoja,
// o en "Microsoft Print to PDF" para guardarlo como PDF. La usan FrmTicket y FrmCierre.
internal static class ImpresoraTexto
{
    public static void Imprimir(IWin32Window ventana, string texto, string nombreDocumento)
    {
        string[] lineas = texto.Replace("\r", "").Split('\n');
        int siguiente = 0;   // por cuál renglón va la impresión

        using PrintDocument documento = new PrintDocument();
        documento.DocumentName = nombreDocumento;

        // Windows llama esto por cada hoja: se dibujan los renglones uno debajo del otro
        // "(sender, e) => { ... }" es una lambda: un método sin nombre que se suscribe al evento PrintPage
        documento.PrintPage += (sender, e) =>
        {
            if (e.Graphics == null) return;

            using Font letra = new Font("Consolas", 9.5F);   // ancho fijo: las columnas quedan alineadas
            float alto = letra.GetHeight(e.Graphics);
            float y = e.MarginBounds.Top;

            while (siguiente < lineas.Length)
            {
                if (y + alto > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;   // no cabe: sigue en otra hoja
                    return;
                }
                e.Graphics.DrawString(lineas[siguiente], letra, Brushes.Black, e.MarginBounds.Left, y);
                y += alto;
                siguiente++;
            }
            e.HasMorePages = false;
        };

        using PrintDialog dialogo = new PrintDialog();
        dialogo.Document = documento;
        dialogo.UseEXDialog = true;   // la ventana moderna de Windows
        if (dialogo.ShowDialog(ventana) != DialogResult.OK) return;

        try
        {
            documento.Print();
        }
        catch (Exception ex) when (ex is InvalidPrinterException || ex is Win32Exception)
        {
            MessageBox.Show(ventana, $"No se pudo imprimir: {ex.Message}", "Imprimir",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
