using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors;
using Demo;

static class H
{
    delegate bool EW(IntPtr h, IntPtr l);
    [DllImport("user32")]
    static extern bool EnumThreadWindows(uint t, EW cb, IntPtr l);
    [DllImport("kernel32")]
    static extern uint GetCurrentThreadId();
    class L
    {
        public void Add(string x)
        {
            File.AppendAllText(file, x + "\r\n");
        }
    }

    static string file;
    static int ticks;
    [DllImport("user32")]
    static extern IntPtr GetFocus();
    [DllImport("user32")]
    static extern IntPtr SetFocus(IntPtr h);
    [DllImport("user32")]
    static extern bool IsWindowVisible(IntPtr h);
    static IntPtr last;
    // Another window may take the keyboard while the tests run: take it back, or the key is lost
    static IntPtr Focused()
    {
        var h = GetFocus();
        if (h == IntPtr.Zero)
        {
            SetFocus(IsWindowVisible(last) ? last : (v.GridControl.Handle));
            h = GetFocus();
        }

        return last = h;
    }
    [DllImport("user32")]
    static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
    static L log = new L();
    static InvoiceForm f;
    static GridView v;
    static string lastBox = "";
    static DialogResult answer = DialogResult.OK;
    static T G<T>(string n)
    {
        return (T)typeof(InvoiceForm).GetField(n, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(f);
    }

    static void Pump()
    {
        for (int i = 0; i < 6; i++)
        {
            Application.DoEvents();
            Thread.Sleep(5);
        }
    }

    static void Key(params Keys[] ks)
    {
        foreach (var k in ks)
        {
            var h = Focused();
            if (h == IntPtr.Zero)
            {
                log.Add("  no focus!");
                h = v.GridControl.Handle;
            }

            PostMessage(h, 0x100, (IntPtr)(int)k, (IntPtr)1);
            PostMessage(h, 0x101, (IntPtr)(int)k, unchecked((IntPtr)(int)0xC0000001));
            Pump();
        }
    }

    static string St()
    {
        return "rows=" + f.Invoice.Lines.Count + " [" + string.Join("; ", f.Invoice.Lines.Select(l => (l.Product ?? "-") + " x" + l.Quantity.ToString("0.###", CultureInfo.InvariantCulture) + " @" + l.Price.ToString("0.00", CultureInfo.InvariantCulture))) + "] focus=" + v.FocusedRowHandle + "/" + (v.FocusedColumn == null ? "null" : v.FocusedColumn.FieldName) + " total=" + v.Columns["Amount"].SummaryItem.SummaryValue;
    }

    static void Click(string n)
    {
        var b = G<SimpleButton>(n);
        var p = (IntPtr)((b.Height / 2 << 16) | (b.Width / 2));
        PostMessage(b.Handle, 0x201, (IntPtr)1, p);
        PostMessage(b.Handle, 0x202, IntPtr.Zero, p);
        Pump();
        Pump();
    }

    static void Shot(string n)
    {
        Pump();
        var b = new Bitmap(f.Width, f.Height);
        f.DrawToBitmap(b, new Rectangle(0, 0, f.Width, f.Height));
        b.Save(n);
    }

    [STAThread]
    static void Main(string[] a)
    {
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(a[0]);
        file = "log." + a[0] + ".txt";
        File.Delete(file);
        Thread.CurrentThread.CurrentCulture = new CultureInfo(a[1]);
        try
        {
            log.Add("start");
            f = new InvoiceForm{StartPosition = FormStartPosition.Manual, Location = new Point(-6000, -6000), ShowInTaskbar = false, Customers = new[]{new Customer{Code = "C1", Name = "Customer A"}}, Products = new[]{new Product{Code = "P1", Name = "Paper A4", Price = 450m}, new Product{Code = "P2", Name = "Pen", Price = 35.5m}}, Invoice = new Invoice{Number = "2026-001"}};
            int saved = 0;
            f.SaveRequested += (s, e) => saved++;
            log.Add("created");
            f.Show();
            log.Add("shown");
            f.Activate();
            v = G<GridView>("gridView1");
            Pump();
            var t = new System.Windows.Forms.Timer{Interval = 60};
            t.Tick += (s, e) =>
            {
                if (ticks++ < 0)
                {
                    var names = "";
                    EnumThreadWindows(GetCurrentThreadId(), (h, l) =>
                    {
                        var c = Control.FromHandle(h);
                        if (c != null)
                            names += c.GetType().Name + (c.Visible ? "+" : "-") + " ";
                        return true;
                    }, IntPtr.Zero);
                    log.Add("  tick " + names);
                }

                var fs = new List<Form>();
                EnumThreadWindows(GetCurrentThreadId(), (h, l) =>
                {
                    var c = Control.FromHandle(h) as Form;
                    if (c != null && c != f && c.Visible && c.GetType().Name.Contains("MessageBox"))
                        fs.Add(c);
                    return true;
                }, IntPtr.Zero);
                foreach (var o in fs)
                {
                    lastBox = o.Text;
                    try
                    {
                        foreach (var p in o.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(p => p.Name == "Message"))
                        {
                            var mv = p.GetValue(o);
                            if (mv == null)
                                continue;
                            var q = mv.GetType().GetProperties().FirstOrDefault(z => z.Name == "Text" && z.PropertyType == typeof(string));
                            lastBox += ": " + (q == null ? mv.ToString() : q.GetValue(mv));
                        }
                    }
                    catch (Exception x)
                    {
                        lastBox += " (" + x.GetType().Name + ")";
                    }

                    o.DialogResult = answer;
                }
            };
            t.Start();
            log.Add("timer");
            Click("btnSave");
            log.Add("save empty: box=" + lastBox + " saved=" + saved);
            lastBox = "";
            G<LookUpEdit>("lookCustomer").EditValue = "C1";
            Click("btnSave");
            log.Add("save no line: box=" + lastBox + " saved=" + saved);
            lastBox = "";
            Click("btnAddLine");
            Pump();
            log.Add("add line: " + St() + " editor=" + (v.ActiveEditor == null ? "none" : v.ActiveEditor.GetType().Name));
            Key(Keys.Enter);
            log.Add("enter on empty product: " + St());
            while (v.FocusedColumn.FieldName != "Product")
            {
                v.FocusedColumn = v.Columns["Product"];
            }

            v.ShowEditor();
            v.ActiveEditor.EditValue = "P1";
            Key(Keys.Enter);
            log.Add("product P1 + Enter: " + St() + " price cell=" + v.GetFocusedRowCellValue("Price"));
            v.ShowEditor();
            v.ActiveEditor.SelectAll();
            Key(Keys.NumPad3);
            Key(Keys.Enter);
            log.Add("typed 3 + Enter: " + St() + " qty cell=" + v.GetFocusedRowCellValue("Quantity"));
            v.ShowEditor();
            Key(Keys.Enter);
            log.Add("Enter on price: " + St() + " editor=" + (v.ActiveEditor == null ? "none" : v.ActiveEditor.GetType().Name));
            if (v.ActiveEditor == null)
                v.ShowEditor();
            v.ActiveEditor.EditValue = "P2";
            Key(Keys.Enter);
            v.ShowEditor();
            v.ActiveEditor.SelectAll();
            Key(Keys.NumPad0);
            Key(Keys.Enter);
            log.Add("typed 0 + Enter (must be refused): " + St() + " error=" + (v.ActiveEditor == null ? "none" : v.ActiveEditor.ErrorText));
            if (v.ActiveEditor != null)
            {
                v.ActiveEditor.SelectAll();
            }

            Key(Keys.NumPad1, Keys.NumPad0);
            Key(Keys.F5);
            log.Add("typed 10 then F5: " + St() + " saved=" + saved + " box=" + lastBox);
            Shot("filled." + a[0] + ".png");
            v.FocusedColumn = v.Columns["Price"];
            v.ShowEditor();
            Key(Keys.Enter);
            log.Add("Enter on last price: " + St());
            Key(Keys.Escape, Keys.Escape);
            log.Add("Esc Esc abandons the empty line: " + St());
            Click("btnAddLine");
            Pump();
            v.SetFocusedRowCellValue("Quantity", 4m);
            Click("btnSave");
            Pump();
            log.Add("save with a line without product: " + St() + " saved=" + saved + " error=" + v.GetColumnError(v.Columns["Product"]));
            Shot("error." + a[0] + ".png");
            Click("btnDeleteLine");
            Pump();
            log.Add("delete the unfinished line: " + St());
            answer = DialogResult.No;
            v.FocusedRowHandle = 0;
            Click("btnDeleteLine");
            log.Add("delete, answer No: " + St() + " box=" + lastBox);
            answer = DialogResult.Yes;
            Click("btnDeleteLine");
            log.Add("delete, answer Yes: " + St());
            Click("btnSave");
            log.Add("final save: saved=" + saved + " " + St());
            v.GridControl.ExportToPdf("p." + a[0] + ".pdf");
            Click("btnAddLine");
            log.Add("unfinished line before closing: " + St());
            PostMessage(f.Handle, 0x10, IntPtr.Zero, IntPtr.Zero);
            Pump();
            log.Add("window closed=" + (f.IsDisposed || !f.Visible));
        }
        catch (Exception e)
        {
            log.Add("ERROR " + e);
        }
    }
}
