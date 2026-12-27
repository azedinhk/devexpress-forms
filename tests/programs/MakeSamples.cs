using System;
using System.IO;
using System.Drawing;
using System.Linq;
using DevExpress.XtraRichEdit;
using DevExpress.XtraPrinting;

class Gen
{
    static void Mk(string p, string[] pages, string pw)
    {
        using (var s = new RichEditDocumentServer())
        {
            var d = s.Document;
            for (int i = 0; i < pages.Length; i++)
            {
                d.AppendText(pages[i]);
                if (i < pages.Length - 1)
                    d.AppendText("\f");
            }

            var o = new PdfExportOptions();
            if (pw != null)
                o.PasswordSecurityOptions.OpenPassword = pw;
            using (var f = File.Create(p))
                s.ExportToPdf(f, o);
        }
    }

    static void Main(string[] a)
    {
        Mk("locked.pdf", new[]{"Protected sample, page one", "Page two"}, "test-only");
        File.WriteAllText("bad.pdf", "not a pdf");
        Mk("big.pdf", Enumerable.Range(1, 500).Select(i => "Page " + i + (i == 500 ? " needle" : " text")).ToArray(), null);
        using (var b = new Bitmap(600, 800))
            using (var gr = Graphics.FromImage(b))
                using (var s = new RichEditDocumentServer())
                {
                    gr.Clear(Color.White);
                    gr.DrawString("Scanned paper", new Font("Arial", 30), Brushes.Black, 60, 60);
                    s.Document.Images.Append(b);
                    using (var f = File.Create("scan.pdf"))
                        s.ExportToPdf(f);
                }
    }
}
