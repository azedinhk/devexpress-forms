using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Demo
{
    internal static class Program
    {
        // Sample data only. Language: Demo.exe fr, Demo.exe ar (English by default). Demo.exe fr prices opens the price list, Demo.exe fr documents the PDF reader
        [STAThread]
        private static void Main(string[] args)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(args.Length > 0 ? args[0] : "en");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length > 1 && args[1] == "prices")
            {
                Application.Run(new PriceListForm
                {
                    Lines = new[]
                    {
                        new PriceLine { Code = "001", Name = "Paper A4", Price = 450m },
                        new PriceLine { Code = "002", Name = "Pen", Price = 35.5m, Discount = 10 },
                        new PriceLine { Code = "003", Name = "Ink", Price = 1250m, Discount = 5 }
                    }
                });
                return;
            }
            if (args.Length > 1 && args[1] == "documents")
            {
                Application.Run(new DocumentsForm
                {
                    Documents = Directory.GetFiles(Path.Combine(Application.StartupPath, "samples"), "*.pdf")
                        .Select(f => new DocumentItem { Title = Path.GetFileNameWithoutExtension(f), Date = File.GetLastWriteTime(f), Path = f }).ToList()
                });
                return;
            }
            InvoiceForm form = new InvoiceForm
            {
                Customers = new[] { new Customer { Code = "C1", Name = "Customer A" }, new Customer { Code = "C2", Name = "Customer B" } },
                Products = new[] { new Product { Code = "P1", Name = "Paper A4", Price = 450m }, new Product { Code = "P2", Name = "Pen", Price = 35.5m } },
                Invoice = new Invoice { Number = "2026-001" }
            };
            form.SaveRequested += (s, e) => XtraMessageBox.Show(form, form.Invoice.Lines.Count + " / " + form.Invoice.Lines.Sum(l => l.Quantity * l.Price).ToString("n2"), form.Text);
            Application.Run(form);
        }
    }
}
