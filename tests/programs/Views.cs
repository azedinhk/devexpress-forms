using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using DevExpress.XtraVerticalGrid;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using DevExpress.XtraTreeList;
using DevExpress.XtraPivotGrid;
using DevExpress.Data.PivotGrid;
using DevExpress.XtraScheduler;
using DevExpress.XtraGantt;
using DevExpress.XtraGauges.Win;
using DevExpress.XtraGauges.Win.Gauges.Circular;

public class Sale
{
    public DateTime Month { get; set; }

    public string Region { get; set; }

    public string Product { get; set; }

    public decimal Amount { get; set; }
}

public class Node
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public string Name { get; set; }

    public decimal Amount { get; set; }
}

public class Room
{
    public int Id { get; set; }

    public string Name { get; set; }
}

public class Meeting
{
    public int Id { get; set; }

    public DateTime Start { get; set; }

    public DateTime End { get; set; }

    public string Subject { get; set; }

    public bool AllDay { get; set; }

    public int Type { get; set; }

    public string Recurrence { get; set; }

    public int RoomId { get; set; }
}

public class Job
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public string Name { get; set; }

    public DateTime Start { get; set; }

    public DateTime Finish { get; set; }

    public double Progress { get; set; }
}

public class Link
{
    public int FromId { get; set; }

    public int ToId { get; set; }
}

partial class H
{
    static int detail = -1;
    public void ShowDetail(PivotDrillDownDataSource r)
    {
        detail = r.RowCount;
    }

    static void L(string s)
    {
        Console.WriteLine(s);
    }

    [System.Runtime.InteropServices.DllImport("user32")]
    static extern bool PrintWindow(IntPtr h, IntPtr d, uint f);
    static void Pump()
    {
        for (int i = 0; i < 8; i++)
        {
            Application.DoEvents();
            System.Threading.Thread.Sleep(10);
        }
    }

    static void Do(string n, Control c, Action a, Action check = null)
    {
        try
        {
            var f = new XtraForm{ClientSize = new Size(620, 330), StartPosition = FormStartPosition.Manual, Location = new Point(-9000, -9000), ShowInTaskbar = false, Text = n};
            c.Dock = DockStyle.Fill;
            f.Controls.Add(c);
            if (n == "calendar" || n == "tiles" || n == "dash" || n == "steps")
            {
                f.Opacity = 0.01;
                f.Location = new Point(100, 100);
            }

            a();
            f.Show();
            Pump();
            if (check != null)
                check();
            var b = new Bitmap(f.Width, f.Height);
            if (n == "tiles" || n == "steps")
            {
                for (int k = 0; k < 12; k++)
                    Pump();
                using (var gg = Graphics.FromImage(b))
                {
                    var d = gg.GetHdc();
                    PrintWindow(f.Handle, d, 2);
                    gg.ReleaseHdc(d);
                }
            }
            else
            {
                if (n == "calendar" || n == "dash")
                    for (int k = 0; k < 14; k++)
                        Pump();
                f.DrawToBitmap(b, new Rectangle(Point.Empty, f.Size));
            }

            b.Save(n + ".png");
            f.Close();
            L(n + " ok");
        }
        catch (Exception e)
        {
            L(n + " FAIL " + (e.InnerException ?? e));
        }
    }

    [STAThread]
    static void Main()
    {
        DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");
        var h = new H();
        int y = 2026;
        var sales = (
            from m in Enumerable.Range(1, 6)from r in new[]{"North", "South", "East"}from p in new[]{"Paper", "Pens"}select new Sale{Month = new DateTime(y, m, m + 3), Region = r, Product = p, Amount = 100 * m + r.Length * 40 + p.Length}).ToList();
        var ch = new ChartControl();
        Do("chart", ch, () => h.ShowChart(ch, sales), () =>
        {
            L(" series=" + ch.Series.Count + " generated=" + string.Join(",", ch.Series.Cast<Series>().Select(s => s.Name + ":" + s.Points.Count)));
        });
        var ch2 = new ChartControl();
        Do("shares", ch2, () => h.ShowShares(ch2, sales));
        var ce = new ChartControl();
        try
        {
            h.ShowChart(ce, new List<Sale>());
            L("empty chart ok");
        }
        catch (Exception e)
        {
            L("EMPTY CHART: " + e.GetType().Name + " " + e.Message);
        }

        var ce2 = new ChartControl();
        try
        {
            ce2.SeriesTemplate.ArgumentDataMember = "Nope";
            ce2.SeriesTemplate.ValueDataMembers.AddRange("Amount");
            ce2.DataSource = sales;
            L("wrong field: no error");
        }
        catch (Exception e)
        {
            L("wrong field: " + e.GetType().Name + " " + e.Message);
        }

        var ce3 = new ChartControl();
        try
        {
            ce3.SeriesTemplate.ArgumentDataMember = "Month";
            ce3.SeriesTemplate.ValueDataMembers.AddRange("Region");
            ce3.DataSource = sales;
            L("text as value: no error");
        }
        catch (Exception e)
        {
            L("text as value: " + e.GetType().Name + " " + e.Message);
        }

        var nodes = new BindingList<Node>{new Node{Id = 1, Name = "Company"}, new Node{Id = 2, ParentId = 1, Name = "Sales", Amount = 10}, new Node{Id = 3, ParentId = 1, Name = "IT", Amount = 20}, new Node{Id = 4, ParentId = 3, Name = "Support", Amount = 5.5m}, new Node{Id = 5, ParentId = 99, Name = "Orphan", Amount = 1}};
        var tl = new TreeList();
        Do("tree", tl, () => h.ShowTree(tl, nodes), () =>
        {
            L(" roots=" + tl.Nodes.Count + " all=" + tl.AllNodesCount + " footer=" + tl.GetSummaryValue(tl.Columns["Amount"]) + " record=" + tl.GetDataRecordByNode(tl.Nodes[0]).GetType().Name + " expanded=" + tl.Nodes[0].Expanded);
            nodes.Add(new Node{Id = 6, ParentId = 2, Name = "New"});
            Pump();
            L(" after list add all=" + tl.AllNodesCount);
            foreach (DevExpress.XtraTreeList.Nodes.TreeListNode n in tl.Nodes)
                L("  root " + n.GetValue("Name"));
        });
        var t0 = new TreeList();
        Do("tree0", t0, () =>
        {
            t0.KeyFieldName = "Id";
            t0.ParentFieldName = "ParentId";
            t0.DataSource = nodes;
        }, () => L(" default RootValue=" + (t0.RootValue ?? "null") + " roots=" + t0.Nodes.Count + " all=" + t0.AllNodesCount));
        var tz = new TreeList();
        Do("treeZero", tz, () =>
        {
            tz.KeyFieldName = "Id";
            tz.ParentFieldName = "ParentId";
            tz.RootValue = 0;
            tz.DataSource = new List<Node>{new Node{Id = 1, ParentId = 0, Name = "a"}, new Node{Id = 2, ParentId = 1, Name = "b"}};
        }, () => L(" zero roots=" + tz.Nodes.Count));
        var pv = new PivotGridControl();
        pv.CellDoubleClick += h.pivotGridControl1_CellDoubleClick;
        Do("pivot", pv, () => h.ShowPivot(pv, sales), () =>
        {
            L(" cells=" + pv.Cells.ColumnCount + "x" + pv.Cells.RowCount + " grand=" + pv.Cells.GetCellInfo(pv.Cells.ColumnCount - 1, pv.Cells.RowCount - 1).Value + " expect=" + sales.Sum(s => s.Amount) + " drill(0,0)=" + pv.Cells.GetCellInfo(0, 0).CreateDrillDownDataSource().RowCount);
            pv.ExportToXlsx("pivot.xlsx");
        });
        var two = new[]{new Sale{Month = new DateTime(2025, 1, 1), Amount = 1}, new Sale{Month = new DateTime(2026, 1, 1), Amount = 2}};
        var p2 = new PivotGridControl();
        Do("pivotyears", p2, () => h.ShowPivot(p2, two), () => L(" January 2025 and 2026 with DateMonthYear: columns=" + p2.Cells.ColumnCount));
        var mon = new DateTime(2026, 3, 2);
        var ms = new BindingList<Meeting>{new Meeting{Id = 1, Start = mon.AddHours(9), End = mon.AddHours(11), Subject = "Review", RoomId = 1}, new Meeting{Id = 2, Start = mon.AddDays(1).AddHours(10), End = mon.AddDays(1).AddHours(12), Subject = "Training", RoomId = 2}};
        var rooms = new[]{new Room{Id = 1, Name = "Room A"}, new Room{Id = 2, Name = "Room B"}};
        var sc = new SchedulerControl();
        ((ISupportInitialize)sc).BeginInit();
        Do("calendar", sc, () =>
        {
            ((ISupportInitialize)sc).EndInit();
            h.ShowCalendar(sc, ms, rooms);
            sc.Start = mon;
        }, () =>
        {
            int ins = 0;
            sc.DataStorage.AppointmentsInserted += (s, e) => ins++;
            L(" appointments=" + sc.DataStorage.Appointments.Count);
            var a = sc.DataStorage.CreateAppointment(AppointmentType.Normal, mon.AddHours(13), mon.AddHours(14), "Added");
            a.ResourceId = 2;
            sc.DataStorage.Appointments.Add(a);
            L(" added: list=" + ms.Count + " last=" + ms.Last().Subject + " room=" + ms.Last().RoomId + " id=" + ms.Last().Id + " insertedEvents=" + ins);
            a.Subject = "Renamed";
            L(" change reaches the object: " + ms.Last().Subject);
            var pat = sc.DataStorage.CreateAppointment(AppointmentType.Pattern, mon.AddHours(15), mon.AddHours(16), "Weekly");
            pat.RecurrenceInfo.Type = RecurrenceType.Weekly;
            pat.RecurrenceInfo.WeekDays = WeekDays.Monday;
            pat.ResourceId = 1;
            sc.DataStorage.Appointments.Add(pat);
            L(" recurrence stored=" + !string.IsNullOrEmpty(ms.Last().Recurrence) + " type=" + ms.Last().Type);
        });
        var s2 = new SchedulerDataStorage();
        s2.Appointments.Mappings.Start = "Start";
        s2.Appointments.Mappings.End = "End";
        s2.Appointments.Mappings.Subject = "Subject";
        try
        {
            s2.Appointments.DataSource = ms;
            var a = s2.CreateAppointment(AppointmentType.Pattern);
            L("without Type/Recurrence mapping: SupportsRecurrence=" + s2.SupportsRecurrence);
        }
        catch (Exception e)
        {
            L("nomap " + e.Message);
        }

        var jobs = new[]{new Job{Id = 1, Name = "Project", Start = mon, Finish = mon.AddDays(9), Progress = 40}, new Job{Id = 2, ParentId = 1, Name = "Design", Start = mon, Finish = mon.AddDays(3), Progress = 100}, new Job{Id = 3, ParentId = 1, Name = "Build", Start = mon.AddDays(4), Finish = mon.AddDays(9), Progress = 10}};
        var g = new GanttControl();
        Do("gantt", g, () => h.ShowPlan(g, jobs, new[]{new Link{FromId = 2, ToId = 3}}), () => L(" nodes=" + g.AllNodesCount));
        var tc = new TileControl();
        Do("tiles", tc, () =>
        {
            var gr = new TileGroup();
            tc.Groups.Add(gr);
            h.AddFigure(tc, gr, "Orders today", "128", Color.SteelBlue);
            h.AddFigure(tc, gr, "Late", "7", Color.IndianRed);
            tc.ItemClick += (s, e) =>
            {
            };
        });
        var gc = new GaugeControl();
        Do("gauge", gc, () => h.ShowGauge(gc, 72));
        More();
        var dv = new DevExpress.DashboardWin.DashboardViewer();
        Do("dash", dv, () => h.ShowDashboard(dv, sales));
        var host = new PanelControl();
        Do("calendar2", host, () =>
        {
            var q = h.CreateScheduler(host);
            h.ShowCalendar(q, ms, rooms);
            q.Start = mon;
        });
        var de = new DateEdit();
        de.Properties.VistaCalendarViewStyle = DevExpress.XtraEditors.VistaCalendarViewStyle.YearView;
        Environment.Exit(0);
    }
}

partial class H
{
    string Text = "Test";
    public class Cfg
    {
        [Category("General"), DisplayName("Company name")]
        public string Name { get; set; }

        public int Copies { get; set; }
    }

    [System.Runtime.InteropServices.DllImport("user32")]
    static extern IntPtr GetForegroundWindow();
    public static void More()
    {
        var h = new H();
        var te = new TokenEdit();
        Do("tokens", te, () =>
        {
            h.SetUpTags(te, new[]{"new", "urgent", "late"});
            te.EditValue = "new;urgent";
        }, () => L(" tokens=" + te.SelectedItems.Count + " value=" + te.EditValue));
        var p = new PanelControl();
        var g = new GridControl{Dock = DockStyle.Fill};
        var sc = new SearchControl{Dock = DockStyle.Top};
        var fc = new FilterControl{Dock = DockStyle.Right, Width = 260};
        Do("search", p, () =>
        {
            p.Controls.Add(g);
            p.Controls.Add(fc);
            p.Controls.Add(sc);
            g.DataSource = new[]{new Room{Id = 1, Name = "Alpha"}, new Room{Id = 2, Name = "Beta"}, new Room{Id = 3, Name = "Gamma"}}.ToList();
            h.LinkSearch(sc, fc, g);
        }, () =>
        {
            var v = (DevExpress.XtraGrid.Views.Grid.GridView)g.MainView;
            fc.FilterString = "[Id] > 1";
            fc.ApplyFilter();
            Pump();
            L(" filter rows=" + v.DataRowCount);
            sc.Text = "Beta";
            for (int i = 0; i < 20; i++)
                Pump();
            L(" search rows=" + v.DataRowCount);
        });
        var sb = new StepProgressBar();
        Do("steps", sb, () => h.ShowSteps(sb, new[]{"Ordered", "Paid", "Shipped", "Received"}, 1));
        var pg = new DevExpress.XtraVerticalGrid.PropertyGridControl();
        var cfg = new Cfg{Name = "ACME", Copies = 2};
        Do("props", pg, () => h.EditSettings(pg, cfg), () => L(" rows=" + pg.VisibleRows.Count));
        var host = new PanelControl();
        var fp = new FlyoutPanel{Size = new Size(200, 200)};
        Do("flyout", host, () =>
        {
            host.Controls.Add(fp);
            h.SetUpDetails(fp, host);
        }, () =>
        {
            fp.ShowPopup();
            for (int i = 0; i < 8; i++)
                Pump();
            L(" flyout open=" + fp.IsPopupOpen);
            fp.HidePopup(true);
        });
        var w = System.Diagnostics.Stopwatch.StartNew();
        h.Inform("Saved");
        L("message closed by itself after " + w.ElapsedMilliseconds / 1000 + " s");
    }
}
