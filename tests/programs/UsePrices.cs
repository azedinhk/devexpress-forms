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
using DevExpress.XtraEditors;
using DevExpress.Spreadsheet;
using DevExpress.XtraSpreadsheet;
using Demo;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.7.2")]
static class P
{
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
            SetFocus(IsWindowVisible(last) ? last : (s.Handle));
            h = GetFocus();
        }

        // The cell editor selects its text when the focus comes back, whoever gave it back: the next key would replace it
        var text = Control.FromHandle(h) as TextBoxBase;
        if (text != null && text.SelectionLength > 0)
            text.Select(text.TextLength, 0);
        return last = h;
    }
    [DllImport("user32")]
    static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
    [DllImport("user32")]
    static extern bool PrintWindow(IntPtr h, IntPtr d, uint f);
    delegate bool EW(IntPtr h, IntPtr l);
    [DllImport("user32")]
    static extern bool EnumThreadWindows(uint t, EW c, IntPtr l);
    [DllImport("kernel32")]
    static extern uint GetCurrentThreadId();
    static string file;
    static void L(string s)
    {
        File.AppendAllText(file, s + "\r\n");
    }

    static PriceListForm f;
    static SpreadsheetControl s;
    static List<string> boxes = new List<string>();
    static DialogResult ans = DialogResult.OK;
    static bool busy;
    static void Pump(int n = 12)
    {
        for (int i = 0; i < n; i++)
        {
            Application.DoEvents();
            Thread.Sleep(8);
        }
    }

    static string B()
    {
        var r = boxes.Count == 0 ? "-" : string.Join(" || ", boxes);
        boxes.Clear();
        return r;
    }

    static void Ch(string t)
    {
        foreach (var c in t)
        {
            PostMessage(Focused(), 0x102, (IntPtr)c, (IntPtr)1);
            Pump(3);
        }
    }

    static void Num(string t)
    {
        foreach (var c in t)
            Key(Keys.NumPad0 + (c - 48));
    }

    static void Key(Keys k)
    {
        var h = Focused();
        PostMessage(h, 0x100, (IntPtr)(int)k, (IntPtr)1);
        PostMessage(h, 0x101, (IntPtr)(int)k, unchecked((IntPtr)(int)0xC0000001));
        Pump();
    }

    static T G<T>(string n)
    {
        return (T)typeof(PriceListForm).GetField(n, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(f);
    }

    static void Click(string n)
    {
        var b = G<SimpleButton>(n);
        var p = (IntPtr)((b.Height / 2 << 16) | (b.Width / 2));
        PostMessage(b.Handle, 0x201, (IntPtr)1, p);
        PostMessage(b.Handle, 0x202, IntPtr.Zero, p);
        Pump(25);
    }

    static Worksheet W
    {
        get
        {
            return s.Document.Worksheets[0];
        }
    }

    static void Sel(string c)
    {
        s.Focus();
        s.SelectedCell = W[c];
        Pump(3);
    }

    static string V(string c)
    {
        return W.Cells[c].Value + "(" + W.Cells[c].DisplayText + ")";
    }

    static string Ln()
    {
        return string.Join("; ", f.Lines.Select(l => l.Code + "=" + l.Price.ToString(CultureInfo.InvariantCulture) + "-" + l.Discount.ToString(CultureInfo.InvariantCulture) + "%"));
    }

    static void Shot(string n)
    {
        Pump(20);
        var b = new Bitmap(f.Width, f.Height);
        using (var g = Graphics.FromImage(b))
        {
            var d = g.GetHdc();
            PrintWindow(f.Handle, d, 2);
            g.ReleaseHdc(d);
        }

        b.Save(n);
    }

    static void Step(string n, Action a)
    {
        try
        {
            a();
        }
        catch (Exception e)
        {
            L(n + " EXCEPTION " + (e.InnerException ?? e));
        }
    }

    [STAThread]
    static void Main(string[] a)
    {
        file = "log." + a[0] + ".txt";
        File.Delete(file);
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(a[0]);
        Thread.CurrentThread.CurrentCulture = new CultureInfo(a[1], false);
        string dec = Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        Application.ThreadException += (x, e) => L("THREAD EX " + e.Exception.Message);
        var tm = new System.Windows.Forms.Timer{Interval = 60};
        tm.Tick += (x, e) =>
        {
            if (busy)
                return;
            Form hit = null;
            EnumThreadWindows(GetCurrentThreadId(), (h, l) =>
            {
                var c = Control.FromHandle(h) as Form;
                if (c != null && c != f && c.Visible && c.Modal)
                    hit = c;
                return true;
            }, IntPtr.Zero);
            if (hit == null)
                return;
            string m = "";
            foreach (var p in hit.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(p => p.Name == "Message"))
                try
                {
                    var mv = p.GetValue(hit);
                    var q = mv.GetType().GetProperties().FirstOrDefault(z => z.Name == "Text" && z.PropertyType == typeof(string));
                    m += ": " + (q == null ? mv : q.GetValue(mv));
                }
                catch
                {
                }

            boxes.Add(m);
            hit.DialogResult = hit.GetType().Name.Contains("MessageBox") ? ans : DialogResult.Cancel;
        };
        tm.Start();
        int applied = 0;
        Func<PriceListForm> mk = () =>
        {
            var n = new PriceListForm{StartPosition = FormStartPosition.Manual, Location = new Point(60, 60), ShowInTaskbar = false, Opacity = 0.01, Lines = new List<PriceLine>{new PriceLine{Code = "001", Name = "Paper A4", Price = 450m}, new PriceLine{Code = "002", Name = "Pen", Price = 35.5m, Discount = 10}, new PriceLine{Code = "003", Name = "Ink", Price = 1250m, Discount = 5}}};
            n.ApplyRequested += (x, e) => applied++;
            f = n;
            n.Show();
            s = G<SpreadsheetControl>("spreadsheet1");
            Pump();
            return n;
        };
        mk();
        L("filled: E3=" + V("E3") + " avg=" + V("E5") + " A2=" + V("A2") + " Modified=" + s.Modified);
        Step("price", () =>
        {
            Sel("C2");
            Ch("500" + dec + "25");
            Key(Keys.Enter);
            L("type 500" + dec + "25 Enter: C2=" + V("C2") + " E2=" + V("E2") + " Modified=" + s.Modified + " now at " + s.SelectedCell.GetReferenceA1() + " box=" + B());
        });
        Step("neg", () =>
        {
            Sel("C3");
            ans = DialogResult.Cancel;
            Ch("-5");
            Key(Keys.Enter);
            L("type -5: C3=" + V("C3") + " editing=" + s.IsCellEditorActive + " box=" + B());
            if (s.IsCellEditorActive)
                Key(Keys.Escape);
        });
        Step("disc", () =>
        {
            Sel("D3");
            Ch("150");
            Key(Keys.Enter);
            L("discount 150: D3=" + V("D3") + " editing=" + s.IsCellEditorActive + " box=" + B());
            if (s.IsCellEditorActive)
                Key(Keys.Escape);
        });
        Step("locked", () =>
        {
            ans = DialogResult.OK;
            Sel("B2");
            Ch("Zz");
            Key(Keys.Enter);
            L("type in locked name: B2=" + V("B2") + " editing=" + s.IsCellEditorActive + " box=" + B());
            Sel("E2");
            Key(Keys.Delete);
            L("delete a formula: E2=" + V("E2") + " box=" + B());
        });
        Step("pending", () =>
        {
            Sel("D2");
            Num("20");
            {
                var c = Control.FromHandle(GetFocus());
                L("typing 20, no Enter: editing=" + s.IsCellEditorActive + " focus=" + (c == null ? "none" : c.GetType().Name) + " D2=" + V("D2"));
            }

            Click("btnApply");
            L("click Apply: applied=" + applied + " " + Ln() + " Modified=" + s.Modified + " box=" + B());
        });
        Step("pendingbad", () =>
        {
            ans = DialogResult.Cancel;
            Sel("D2");
            Num("999");
            Click("btnApply");
            L("typing 999 then Apply: applied=" + applied + " editing=" + s.IsCellEditorActive + " D2=" + V("D2") + " box=" + B());
            if (s.IsCellEditorActive)
            {
                s.Focus();
                s.CloseCellEditor(CellEditorEnterValueMode.Cancel);
            }

            ans = DialogResult.OK;
        });
        Step("paste", () =>
        {
            W["C4"].Value = -1;
            Click("btnApply");
            L("pasted -1: applied=" + applied + " at " + s.SelectedCell.GetReferenceA1() + " box=" + B());
            W["C4"].Value = "abc";
            Click("btnApply");
            L("pasted text: applied=" + applied + " box=" + B());
            Sel("C4");
            Key(Keys.Delete);
            Click("btnApply");
            L("emptied price: applied=" + applied + " box=" + B());
            W["C4"].Value = 1300;
        });
        Shot("form." + a[0] + ".png");
        Step("save", () =>
        {
            string p = "list." + a[0] + ".xlsx";
            File.Delete(p);
            s.Modified = true;
            f.SaveFile(p);
            L("save copy: exists=" + File.Exists(p) + " Modified kept=" + s.Modified + " box=" + B());
            using (File.Open(p, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                f.SaveFile(p);
            }

            L("save over a file open elsewhere: box=" + B());
            W["C2"].Value = 1;
            W["D3"].Value = 1;
            f.OpenFile(p);
            L("open it again: C2=" + V("C2") + " D3=" + V("D3") + " protected=" + W.IsProtected + " Modified=" + s.Modified + " box=" + B());
            File.WriteAllText("bad." + a[0] + ".xlsx", "nothing");
            f.OpenFile("bad." + a[0] + ".xlsx");
            L("damaged file: C2=" + V("C2") + " box=" + B());
            f.OpenFile("none.xlsx");
            L("missing file: box=" + B());
            var o = new SpreadsheetControl();
            var ow = o.Document.Worksheets[0];
            ow["A1"].Value = "Shopping";
            ow["A2"].Value = "Milk";
            ow["B2"].Value = 2;
            o.SaveDocument("other." + a[0] + ".xlsx", DocumentFormat.Xlsx);
            f.OpenFile("other." + a[0] + ".xlsx");
            L("another Excel file: box=" + B());
            ow["A1"].Value = "Code";
            ow["A2"].Value = "999";
            ow["C2"].Value = 9;
            ow["A3"].Value = 3;
            ow["C3"].Value = 77;
            ow["A4"].Value = "002";
            ow["C4"].Value = -8;
            ow["D4"].Value = 10;
            o.SaveDocument("other." + a[0] + ".xlsx", DocumentFormat.Xlsx);
            f.OpenFile("other." + a[0] + ".xlsx");
            L("reordered, unknown 999, number 3, negative: C2=" + V("C2") + " C3=" + V("C3") + " C4=" + V("C4") + " box=" + B());
            Click("btnApply");
            L("  then Apply: applied=" + applied + " box=" + B());
            W["C3"].Value = 36;
        });
        // The preview saves its window layout in the registry when it closes: two programs at once would collide
        using (var turn = new Mutex(false, "dxforms-print-preview"))
        {
            turn.WaitOne(20000);
            Step("print", () =>
        {
            ans = DialogResult.Cancel;
            Click("btnPrint");
            Pump(40);
            L("print preview: windows=" + string.Join(",", Application.OpenForms.Cast<Form>().Select(o => o.GetType().Name)) + " box=" + B());
            foreach (var o in Application.OpenForms.Cast<Form>().Where(o => o != f).ToList())
                o.Close();
            Pump();
        });
            turn.ReleaseMutex();
        }

        Step("close", () =>
        {
            s.Modified = true;
            ans = DialogResult.Cancel;
            PostMessage(f.Handle, 0x10, IntPtr.Zero, IntPtr.Zero);
            Pump(20);
            L("close, Cancel: open=" + f.Visible + " box=" + B());
            int b = applied;
            ans = DialogResult.Yes;
            PostMessage(f.Handle, 0x10, IntPtr.Zero, IntPtr.Zero);
            Pump(20);
            L("close, Yes: open=" + f.Visible + " applied+" + (applied - b) + " box=" + B());
            mk();
            PostMessage(f.Handle, 0x10, IntPtr.Zero, IntPtr.Zero);
            Pump(20);
            L("close unchanged: open=" + f.Visible + " box=" + B());
            mk();
            Sel("C2");
            Ch("7");
            ans = DialogResult.No;
            b = applied;
            PostMessage(f.Handle, 0x10, IntPtr.Zero, IntPtr.Zero);
            Pump(20);
            L("close while typing, No: open=" + f.Visible + " applied+" + (applied - b) + " box=" + B());
        });
        Environment.Exit(0);
    }
}
