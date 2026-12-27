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
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPdfViewer;
using Demo;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.7.2")]
static class Q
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
            SetFocus(IsWindowVisible(last) ? last : (f.ActiveControl == null ? f.Handle : f.ActiveControl.Handle));
            h = GetFocus();
        }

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

    static DocumentsForm f;
    static PdfViewer v;
    static List<string> boxes = new List<string>();
    static string[] pw = {};
    static int pi;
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

    static void Key(Keys k)
    {
        var h = Focused();
        PostMessage(h, 0x100, (IntPtr)(int)k, (IntPtr)1);
        PostMessage(h, 0x101, (IntPtr)(int)k, unchecked((IntPtr)(int)0xC0000001));
        Pump(20);
    }

    static T G<T>(string n)
    {
        return (T)typeof(DocumentsForm).GetField(n, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(f);
    }

    static void Click(string n)
    {
        var b = G<SimpleButton>(n);
        var p = (IntPtr)((b.Height / 2 << 16) | (b.Width / 2));
        PostMessage(b.Handle, 0x201, (IntPtr)1, p);
        PostMessage(b.Handle, 0x202, IntPtr.Zero, p);
        Pump(25);
    }

    static string St()
    {
        return "[" + G<LabelControl>("labelStatus").Text + "] prev=" + G<SimpleButton>("btnPrevious").Enabled + " next=" + G<SimpleButton>("btnNext").Enabled + " save=" + G<SimpleButton>("btnSaveCopy").Enabled + " box=" + B();
    }

    static void Shot(Form w, string n)
    {
        Pump(25);
        var b = new Bitmap(w.Width, w.Height);
        using (var g = Graphics.FromImage(b))
        {
            var d = g.GetHdc();
            PrintWindow(w.Handle, d, 2);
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

    static string Sel()
    {
        try
        {
            return v.HasSelection ? "sel" : "nosel";
        }
        catch
        {
            return "?";
        }
    }

    static void Find(string t)
    {
        var e = G<ButtonEdit>("searchText");
        e.Focus();
        e.Text = t;
        Pump(4);
        Key(Keys.Enter);
    }

    static bool Free(string p)
    {
        try
        {
            using (File.Open(p, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                return true;
        }
        catch (IOException)
        {
            return false;
        }
    }

    [STAThread]
    static void Main(string[] a)
    {
        string c = a[0];
        file = "log." + c + ".txt";
        File.Delete(file);
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(c);
        Application.ThreadException += (x, e) => L("THREAD EX " + e.Exception);
        bool shot = false;
        var tm = new System.Windows.Forms.Timer{Interval = 80};
        tm.Tick += (x, e) =>
        {
            Form hit = null;
            EnumThreadWindows(GetCurrentThreadId(), (h, l) =>
            {
                var w = Control.FromHandle(h) as Form;
                if (w != null && w != f && w.Visible && w.Modal)
                    hit = w;
                return true;
            }, IntPtr.Zero);
            if (hit == null)
                return;
            tm.Stop();
            string tn = hit.GetType().Name;
            if (!shot && !tn.Contains("MessageBox"))
            {
                Shot(hit, "dlg." + c + "." + tn + ".png");
                if (tn.Contains("Print"))
                    shot = true;
            }

            Func<Control, IEnumerable<Control>> all = null;
            all = z => z.Controls.Cast<Control>().SelectMany(q => new[]{q}.Concat(all(q)));
            boxes.Add(tn + "/" + hit.Text + "/" + string.Join("|", all(hit).Where(q => q is LabelControl || q is SimpleButton).Select(q => q.Text).Where(q => q != "").Take(6)));
            var te = all(hit).OfType<TextEdit>().FirstOrDefault();
            if (te != null && pi < pw.Length && pw[pi] != null && !tn.Contains("Print"))
            {
                te.Text = pw[pi++];
                hit.DialogResult = DialogResult.OK;
            }
            else
            {
                pi++;
                hit.DialogResult = DialogResult.Cancel;
            }

            tm.Start();
        };
        tm.Start();
        string bad = "bad." + c + ".pdf";
        File.WriteAllText(bad, "not a pdf");
        string lk = "locked." + c + ".pdf";
        File.Copy("locked.pdf", lk, true);
        string ct = "contract." + c + ".pdf";
        File.Copy("samples/Contract.pdf", ct, true);
        Func<string, string, DocumentItem> D = (t, p) => new DocumentItem{Title = t, Date = new DateTime(2026, 3, 1), Path = p};
        f = new DocumentsForm{StartPosition = FormStartPosition.Manual, Location = new Point(60, 60), ShowInTaskbar = false, Opacity = 0.01};
        f.Show();
        v = G<PdfViewer>("pdfViewer1");
        Pump();
        L("empty: " + St());
        f.Documents = new List<DocumentItem>{D("Contract", ct), D("Damaged", bad), D("Missing", "none.pdf"), D("Locked", lk), D("Delivery", "samples/Delivery note.pdf")};
        Pump(20);
        L("list set: opened=" + v.IsDocumentOpened + " " + St());
        Shot(f, "form." + c + ".png");
        Step("pages", () =>
        {
            Click("btnNext");
            L("next: " + St());
            Click("btnNext");
            L("next: " + St());
            Click("btnPrevious");
            L("previous: " + St());
            v.CurrentPageNumber = 1;
            Pump();
        });
        Step("find", () =>
        {
            for (int i = 0; i < 4; i++)
            {
                Find("paper");
                L("find paper " + (i + 1) + ": page=" + v.CurrentPageNumber + " " + Sel() + " " + St());
            }

            Find("zebra");
            L("find zebra: " + St());
            Find("PAYMENT");
            L("find PAYMENT: page=" + v.CurrentPageNumber + " " + St());
            Find("zebra");
            Click("btnPrevious");
            L("not found then previous: " + St());
            v.CurrentPageNumber = 3;
            Pump();
            Find("sample");
            L("from page 3, find sample: page=" + v.CurrentPageNumber + " " + St());
        });
        Step("files", () =>
        {
            L("file free while shown=" + Free(ct));
            f.SaveCopy("copy." + c + ".pdf");
            L("copy same=" + File.ReadAllBytes("copy." + c + ".pdf").SequenceEqual(File.ReadAllBytes(ct)) + " box=" + B());
            f.SaveCopy(ct);
            L("copy over itself: box=" + B());
        });
        Step("print", () =>
        {
            Click("btnPrint");
            Pump(60);
            L("print, Cancel: " + St());
        });
        var g = G<GridControl>("gridDocuments");
        g.Focus();
        Step("keys", () =>
        {
            Key(Keys.Down);
            L("down, damaged: opened=" + v.IsDocumentOpened + " " + St());
            Key(Keys.Down);
            L("down, missing: " + St());
            pw = new string[]{null};
            pi = 0;
            Key(Keys.Down);
            Pump(20);
            L("down, locked + Cancel: opened=" + v.IsDocumentOpened + " asked=" + pi + " " + St());
            pw = new string[0];
            Key(Keys.Down);
            Shot(f, "form2." + c + ".png");
            L("down, delivery: " + St() + " focus in grid=" + g.ContainsFocus);
            pw = new[]{"wrong", "test-only"};
            pi = 0;
            Key(Keys.Up);
            Pump(20);
            L("up, locked wrong then right: opened=" + v.IsDocumentOpened + " asked=" + pi + " " + St());
            Key(Keys.Down);
            pw = new[]{"w1", "w2", "w3", "w4", "w5", "w6"};
            pi = 0;
            Key(Keys.Up);
            Pump(40);
            L("always wrong: opened=" + v.IsDocumentOpened + " asked=" + pi + " " + St());
        });
        Step("scan", () =>
        {
            f.Documents = new List<DocumentItem>{D("Scan", "scan.pdf"), D("Big", "big.pdf")};
            Pump(20);
            L("scanned: opened=" + v.IsDocumentOpened + " " + St());
            Find("paper");
            L("scanned, find: " + St());
            g.Focus();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Key(Keys.Down);
            L("big: pages=" + v.PageCount + " under5s=" + (sw.ElapsedMilliseconds < 5000));
            sw.Restart();
            Find("needle");
            L("big, find on last page: page=" + v.CurrentPageNumber + " under10s=" + (sw.ElapsedMilliseconds < 10000));
            Click("btnNext");
            L("big, end: " + St());
        });
        Step("end", () =>
        {
            f.Documents = new List<DocumentItem>();
            Pump();
            L("empty list: opened=" + v.IsDocumentOpened + " " + St());
            f.Close();
            L("closed");
        });
        Environment.Exit(0);
    }
}
