using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;
using DevExpress.XtraSpreadsheet;
using DevExpress.Spreadsheet;
using DevExpress.XtraPdfViewer;
using DevExpress.Pdf;
using DevExpress.XtraBars.Ribbon;
using Table = DevExpress.XtraRichEdit.API.Native.Table;

public class Sale
{
    public DateTime Date { get; set; }

    public string Product { get; set; }

    public decimal Amount { get; set; }
}

public class Client
{
    public string Name { get; set; }

    public decimal Balance { get; set; }

    public string BalanceText
    {
        get
        {
            return Balance.ToString("n2", CultureInfo.InvariantCulture);
        }
    }
}

partial class H : Form
{
    static void L(string s)
    {
        Console.WriteLine(s);
    }

    static void Pump(int n = 10)
    {
        for (int i = 0; i < n; i++)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
    }

    [System.Runtime.InteropServices.DllImport("user32")]
    static extern bool PrintWindow(IntPtr h, IntPtr d, uint f);
    static bool Free(string p)
    {
        try
        {
            using (new FileStream(p, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
            }

            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }

    static string T(Action a)
    {
        try
        {
            a();
            return "no error";
        }
        catch (Exception e)
        {
            return e.GetType().Name + ": " + e.Message.Split('\n')[0];
        }
    }

    static XtraForm F(Control c)
    {
        var f = new XtraForm{ClientSize = new Size(760, 400), StartPosition = FormStartPosition.Manual, Location = new Point(60, 60), ShowInTaskbar = false, Opacity = 0.01};
        c.Dock = DockStyle.Fill;
        f.Controls.Add(c);
        return f;
    }

    static void Shot(Form f, string n)
    {
        Pump(50);
        var b = new Bitmap(f.Width, f.Height);
        using (var g = Graphics.FromImage(b))
        {
            var d = g.GetHdc();
            PrintWindow(f.Handle, d, 2);
            g.ReleaseHdc(d);
        }

        b.Save(n + ".png");
    }

    [STAThread]
    static void Main(string[] a)
    {
        DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");
        Thread.CurrentThread.CurrentCulture = new CultureInfo("fr-FR");
        File.WriteAllText("bad-" + a[0] + ".x", "this is not a document");
        try
        {
            if (a[0] == "r")
                Rich();
            if (a[0] == "s")
                Sheet();
            if (a[0] == "p")
                Pdf();
            if (a[0] == "n")
                New();
        }
        catch (Exception e)
        {
            L("FAIL " + e);
        }

        Environment.Exit(0);
    }

    static void New()
    {
        var h = new H();
        int boxes = 0;
        var tm = new System.Windows.Forms.Timer{Interval = 100};
        tm.Tick += (x, e) =>
        {
            foreach (Form o in Application.OpenForms.Cast<Form>().ToList())
                if (o.Modal)
                {
                    boxes++;
                    o.DialogResult = DialogResult.OK;
                }

            EnumClose(ref boxes);
        };
        tm.Start();
        File.WriteAllText("bad2.docx", "this is not a document");
        var r = new RichEditControl();
        var f = F(r);
        f.Show();
        h.AddRibbon(r);
        Pump();
        L("ribbon on form=" + f.Controls.OfType<RibbonControl>().Count());
        Shot(f, "ribbon2");
        L("open bad=" + h.OpenLetter(r, "bad2.docx") + " text='" + r.Text + "' boxes=" + boxes);
        L("open missing=" + h.OpenLetter(r, "no.docx") + " boxes=" + boxes);
        L("open good=" + h.OpenLetter(r, "letter.docx") + " Modified=" + r.Modified);
        r.Document.AppendText("x");
        L("changed=" + r.Modified);
        h.SaveLetter(r, "letter2.docx");
        L("saved Modified=" + r.Modified);
        r.Options.HorizontalRuler.Visibility = RichEditRulerVisibility.Hidden;
        r.Options.VerticalRuler.Visibility = RichEditRulerVisibility.Hidden;
        r.ActiveViewType = RichEditViewType.Simple;
        r.Document.AppendText("x");
        r.SaveDocument();
        Pump(30);
        L("SaveDocument() then idle: Modified=" + r.Modified);
        f.Close();
        var s = new SpreadsheetControl();
        var l = new BindingList<Sale>{new Sale{Product = "a"}};
        h.BindSheet(s, l);
        s.Document.Worksheets[0]["B2"].Value = "b";
        L("bound=" + l[0].Product);
        byte[] by = s.SaveDocument(DevExpress.Spreadsheet.DocumentFormat.Xlsx);
        L("bytes load=" + s.LoadDocument(by, DevExpress.Spreadsheet.DocumentFormat.Xlsx));
        s.Modified = false;
        L("sheet Modified reset=" + s.Modified);
        var so = s.Options.Behavior;
        so.SaveAs = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
        so.CreateNew = so.SaveAs;
        var v = new PdfViewer();
        var g = F(v);
        g.Show();
        h.ShowPdf(v, File.ReadAllBytes("letter.pdf"));
        v.PasswordRequested += (x, e) =>
        {
            e.PasswordString = null;
        };
        v.UriOpening += (x, e) =>
        {
            e.Cancel = true;
        };
        v.NavigationPaneInitialVisibility = PdfNavigationPaneVisibility.Hidden;
        File.Copy("letter.pdf", "lock.pdf", true);
        v.DetachStreamAfterLoadComplete = false;
        v.LoadDocument("lock.pdf");
        L("detach off: free=" + Free("lock.pdf"));
        v.CloseDocument();
        L("closed: free=" + Free("lock.pdf"));
        L("guide example ok=" + h.OpenPdf(v, "lock.pdf") + " free=" + Free("lock.pdf") + " find=" + h.FindInPdf(v, "Paper"));
        L("pdf pages=" + v.PageCount + " bad=" + h.OpenPdf(v, "bad2.docx") + " boxes=" + boxes);
        g.Close();
    }

    delegate bool EW(IntPtr h, IntPtr l);
    [System.Runtime.InteropServices.DllImport("user32")]
    static extern bool EnumThreadWindows(uint t, EW c, IntPtr l);
    [System.Runtime.InteropServices.DllImport("kernel32")]
    static extern uint GetCurrentThreadId();
    static void EnumClose(ref int n)
    {
        int k = 0;
        EnumThreadWindows(GetCurrentThreadId(), (w, l) =>
        {
            var c = Control.FromHandle(w) as Form;
            if (c != null && c.Visible && c.GetType().Name.Contains("MessageBox"))
            {
                k++;
                c.DialogResult = DialogResult.OK;
            }

            return true;
        }, IntPtr.Zero);
        n += k;
    }

    static void Rich()
    {
        var h = new H();
        var r = new RichEditControl();
        var f = F(r);
        int inv = 0;
        r.InvalidFormatException += (s, e) =>
        {
            inv++;
            L(" InvalidFormat event: " + e.Exception.Message.Split('\n')[0]);
        };
        f.Show();
        L("empty Modified=" + r.Modified + " Text='" + r.Text + "'");
        h.WriteLetter(r);
        L("after code Modified=" + r.Modified);
        h.AddTable(r, new[]{"Product", "Qty"}, new[]{new[]{"Paper", "3"}, new[]{"Pens", "10"}});
        Shot(f, "rich");
        r.SaveDocument("letter.docx", DevExpress.XtraRichEdit.DocumentFormat.OpenXml);
        L("after save Modified=" + r.Modified);
        var cl = new[]{new Client{Name = "Alpha", Balance = 1234.5m}, new Client{Name = "Beta", Balance = 7}};
        h.MergeLetters(r, cl, "merged.docx");
        var m = new RichEditControl();
        m.LoadDocument("merged.docx");
        L("merged: " + m.Text.Replace("\r\n", "|").Replace("\n", "|") + " sections=" + m.Document.Sections.Count + " tables=" + m.Document.Tables.Count);
        L("loaded: file free=" + Free("merged.docx"));
        r.ExportToPdf("letter.pdf");
        m.ExportToPdf("merged.pdf");
        L("pdf bytes=" + new FileInfo("merged.pdf").Length);
        var u = new RichEditControl();
        u.Document.Fields.Create(u.Document.Range.End, "MERGEFIELD Nope");
        u.Document.AppendText("X");
        h.MergeLetters(u, cl, "u.docx");
        m.LoadDocument("u.docx");
        L("unknown field gives: " + m.Text.Replace("\r\n", "|").Replace("\n", "|"));
        L("missing file: " + T(() => L(" returned " + m.LoadDocument("nothere.docx"))));
        m.InvalidFormatException += (s, e) => L(" event " + e.Exception.Message.Split('\n')[0]);
        File.Copy("bad-r.x", "bad.docx", true);
        L("damaged docx: " + T(() => L(" returned " + m.LoadDocument("bad.docx", DevExpress.XtraRichEdit.DocumentFormat.OpenXml))));
        L("after damaged Text='" + m.Text + "'");
        r.ReadOnly = true;
        L("readonly, by code: " + T(() => r.Document.AppendText("more")) + " added=" + r.Text.Contains("more"));
        r.ReadOnly = false;
        r.CreateNewDocument();
        L("new doc Modified=" + r.Modified);
        r.Options.Behavior.Open = DevExpress.XtraRichEdit.DocumentCapability.Hidden;
        r.Options.Behavior.Save = DevExpress.XtraRichEdit.DocumentCapability.Hidden;
        int n0 = f.Controls.Count;
        var rb = r.CreateRibbon();
        L("CreateRibbon parent=" + (rb.Parent == null ? "none" : rb.Parent.GetType().Name) + " controls " + n0 + "->" + f.Controls.Count + " pages=" + rb.Pages.Count + " dock=" + rb.Dock);
        if (rb.Parent == null)
            f.Controls.Add(rb);
        r.LoadDocument("letter.docx");
        Shot(f, "richribbon");
        f.Close();
    }

    static void Sheet()
    {
        var h = new H();
        var s = new SpreadsheetControl();
        var f = F(s);
        int ch = 0;
        s.CellValueChanged += (x, e) => ch++;
        f.Show();
        var sales = new List<Sale>{new Sale{Date = new DateTime(2026, 3, 1), Product = "Paper", Amount = 1234.5m}, new Sale{Date = new DateTime(2026, 3, 2), Product = "Pens", Amount = 0.1m}, new Sale{Date = new DateTime(2026, 3, 3), Product = "Ink", Amount = 0.2m}};
        h.FillSheet(s, sales);
        L("filled: total=" + s.Document.Worksheets[0].Cells["C5"].Value + " display=" + s.Document.Worksheets[0].Cells["C5"].DisplayText + " date=" + s.Document.Worksheets[0].Cells["A2"].DisplayText + " changedEvents=" + ch + " Modified=" + s.Modified);
        Shot(f, "sheet");
        var w = s.Document.Worksheets[0];
        w.Cells["E1"].Value = new DateTime(2026, 3, 1);
        L("date without format shows: " + w.Cells["E1"].DisplayText);
        w.Cells["E2"].Value = "12,5";
        L("text number stays text: " + w.Cells["E2"].Value.Type);
        w.Cells["E3"].SetValueFromText("12,5");
        L("SetValueFromText: " + w.Cells["E3"].Value.Type);
        L("Formula with ;: " + T(() => w.Cells["E4"].Formula = "=IF(1>0;5;6)") + " value=" + w.Cells["E4"].Value);
        L("Formula with ,: " + T(() => w.Cells["E5"].Formula = "=IF(1>0,5,6)") + " value=" + w.Cells["E5"].Value);
        L("FormulaInvariant ,: " + T(() => w.Cells["E6"].FormulaInvariant = "=IF(1>0,5,6)") + " value=" + w.Cells["E6"].Value);
        L("Formula 1.5: " + T(() => w.Cells["E7"].Formula = "=1.5*2") + " value=" + w.Cells["E7"].Value);
        L("unknown function: " + T(() => w.Cells["E8"].Formula = "=NOPE(1)") + " value=" + w.Cells["E8"].Value);
        w.Range["E1:E8"].Clear();
        L("read rows=" + h.ReadSheet(s).Count + " sum=" + h.ReadSheet(s).Sum(q => q.Amount));
        s.SelectedCell = w["B2"];
        s.Focus();
        s.OpenCellEditor(DevExpress.XtraSpreadsheet.CellEditorMode.Edit);
        Pump();
        L("editor active=" + s.IsCellEditorActive);
        foreach (Control c in All(s))
            if (c.Visible && c.GetType().Name.Contains("Edit"))
                L("  editor control " + c.GetType().Name);
        SendKeysTo(s, "Zed");
        L("typed, cell=" + w["B2"].Value + " active=" + s.IsCellEditorActive);
        s.SaveDocument("typing.xlsx", DevExpress.Spreadsheet.DocumentFormat.Xlsx);
        L("after save cell=" + w["B2"].Value + " active=" + s.IsCellEditorActive + " Modified=" + s.Modified);
        s.CloseCellEditor(CellEditorEnterValueMode.Default);
        L("after CloseCellEditor cell=" + w["B2"].Value + " changedEvents=" + ch);
        h.LockSheet(s, "C2:C4", "x");
        L("protected=" + w.IsProtected + " by code on locked cell: " + T(() => w["A2"].Value = "code") + " -> " + w["A2"].Value);
        s.SaveDocument("out.xlsx", DevExpress.Spreadsheet.DocumentFormat.Xlsx);
        s.ExportToPdf("sheet.pdf");
        L("pdf=" + new FileInfo("sheet.pdf").Length);
        var s2 = new SpreadsheetControl();
        L("reload: " + T(() => s2.LoadDocument("out.xlsx")) + " free=" + Free("out.xlsx") + " total=" + s2.Document.Worksheets[0].Cells["C5"].Value + " protected=" + s2.Document.Worksheets[0].IsProtected);
        s2.InvalidFormatException += (x, e) => L(" event " + e.Exception.Message.Split('\n')[0]);
        File.Copy("bad-s.x", "bad.xlsx", true);
        L("damaged: " + T(() => s2.LoadDocument("bad.xlsx")) + " sheets=" + s2.Document.Worksheets.Count);
        L("missing: " + T(() => s2.LoadDocument("nothere.xlsx")));
        var bl = new BindingList<Sale>(sales);
        var s3 = new SpreadsheetControl();
        var o = new ExternalDataSourceOptions{ImportHeaders = true};
        L("bind: " + T(() =>
        {
            var b = s3.Document.Worksheets[0].DataBindings.BindToDataSource(bl, 0, 0, o);
        }));
        var w3 = s3.Document.Worksheets[0];
        L("bound header=" + w3["A1"].Value + "," + w3["B1"].Value + "," + w3["C1"].Value + " row=" + w3["B2"].Value);
        w3["B2"].Value = "Changed";
        L("cell to list: " + bl[0].Product);
        bl[1].Product = "FromList";
        bl.ResetItem(1);
        L("list to cell: " + w3["B3"].Value);
        bl.Add(new Sale{Product = "New"});
        L("added row: " + w3["B5"].Value);
        s.ReadOnly = true;
        int n0 = f.Controls.Count;
        var rb = s.CreateRibbon();
        L("CreateRibbon parent=" + (rb.Parent == null ? "none" : rb.Parent.GetType().Name) + " " + n0 + "->" + f.Controls.Count + " pages=" + rb.Pages.Count);
        f.Close();
    }

    static IEnumerable<Control> All(Control c)
    {
        foreach (Control x in c.Controls)
        {
            yield return x;
            foreach (var y in All(x))
                yield return y;
        }
    }

    [System.Runtime.InteropServices.DllImport("user32")]
    static extern IntPtr GetFocus();
    [System.Runtime.InteropServices.DllImport("user32")]
    static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
    static void SendKeysTo(Control c, string t)
    {
        var h = GetFocus();
        foreach (var k in t)
            SendMessage(h, 0x102, (IntPtr)k, (IntPtr)1);
        Pump();
    }

    static void Pdf()
    {
        var h = new H();
        for (int i = 0; i < 150 && !File.Exists("ready.pdf"); i++)
            Thread.Sleep(100);
        var v = new PdfViewer();
        var f = F(v);
        f.Show();
        L("open=" + h.OpenPdf(v, "ready.pdf") + " pages=" + v.PageCount + " free=" + Free("ready.pdf"));
        L("find Beta=" + h.FindInPdf(v, "Beta") + " page=" + v.CurrentPageNumber + " selected=" + v.HasSelection);
        L("find nothing=" + h.FindInPdf(v, "zzz"));
        Shot(f, "pdf");
        L("save after stream: " + T(() => v.SaveDocument("copy.pdf")) + " exists=" + File.Exists("copy.pdf"));
        using (var b = v.CreateBitmap(1, 800))
            L("page image " + b.Width + "x" + b.Height);
        v.CloseDocument();
        L("closed open=" + v.IsDocumentOpened + " pages=" + v.PageCount);
        v.LoadDocument("ready.pdf");
        L("by path: free=" + Free("ready.pdf") + " path=" + v.DocumentFilePath);
        v.CloseDocument();
        L("after close free=" + Free("ready.pdf"));
        var v2 = new PdfViewer();
        f.Controls.Add(v2);
        var st = File.OpenRead("ready.pdf");
        v2.LoadDocument(st);
        L("stream kept, pages=" + v2.PageCount);
        st.Dispose();
        L("after dispose without Detach: " + T(() =>
        {
            using (var b = v2.CreateBitmap(1, 400))
            {
            }
        }) + " / find: " + T(() => v2.FindText("Alpha")));
        v.PasswordRequested += (s, e) => L("password event");
        L("damaged: " + T(() => v.LoadDocument("bad-p.x")) + " open=" + v.IsDocumentOpened);
        L("missing: " + T(() => v.LoadDocument("nothere.pdf")));
        int n0 = f.Controls.Count;
        v.CreateRibbon();
        L("CreateRibbon controls " + n0 + "->" + f.Controls.Count + " types=" + string.Join(",", f.Controls.Cast<Control>().Select(c => c.GetType().Name)));
        f.Close();
    }
}
