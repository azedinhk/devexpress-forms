# Charts, trees, cross tables, calendars, plans, tiles, dashboards

Every example was compiled and run on 20.1 with lists of plain objects; "tested" marks observed behaviour. Each control needs its own assemblies (`XtraCharts`, `XtraTreeList`, `XtraPivotGrid`, `XtraScheduler`, `XtraGantt`, `XtraGauges`, `Dashboard`), and some need a wider licence than the grid. If the project doesn't reference one yet, tell the user before adding it: it also has to be deployed.

Contents: 1 charts, 2 trees, 3 cross tables, 4 calendars, 5 project plans, 6 tiles, 7 gauges, 8 dashboards, 9 which one

## 1. Charts: `ChartControl`
```csharp
private void ShowChart(ChartControl chart, object data)
{
    chart.SeriesTemplate.ChangeView(ViewType.Bar);
    chart.SeriesTemplate.ArgumentDataMember = "Month";
    chart.SeriesTemplate.ValueDataMembers.AddRange(new string[] { "Amount" });
    chart.SeriesTemplate.CrosshairLabelPattern = "{S}: {V:n2}";
    chart.SeriesDataMember = "Region";      // one series per region
    chart.DataSource = data;
    XYDiagram diagram = (XYDiagram)chart.Diagram;
    diagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Month;
    diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Month;
    diagram.AxisX.DateTimeScaleOptions.AggregateFunction = AggregateFunction.Sum;
    diagram.AxisX.Label.TextPattern = "{A:MMM yyyy}";
    diagram.AxisY.Label.TextPattern = "{V:n0}";
}
```
Give `data` as records with `Month` (date), `Region`, `Amount`. For parts of a whole:
```csharp
private void ShowShares(ChartControl chart, object data)
{
    Series series = new Series("Shares", ViewType.Doughnut);
    series.ArgumentDataMember = "Region";
    series.ValueDataMembers.AddRange(new string[] { "Amount" });
    series.QualitativeSummaryOptions.SummaryFunction = "SUM([Amount])";
    series.Label.TextPattern = "{A}: {VP:p0}";
    series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
    series.DataSource = data;
    chart.Series.Add(series);
    chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
}
```
- **Tested:** a wrong field name, or a text field used as value, throws `ArgumentException` as soon as the data is set. An empty list is fine.
- **Tested:** `Diagram` is null until the chart has a series, so read it after the members and the data are set. It is an `XYDiagram` for bars, lines and areas, and a `SimpleDiagram` for pie and doughnut: cast only what you created.
- **Tested trap:** dates are grouped by day and several records of a day are **averaged**. For amounts set `MeasureUnit` and `AggregateFunction.Sum`, as above. For text arguments use `QualitativeSummaryOptions`.
- A pie beyond about 6 slices is unreadable: use a horizontal bar chart, sorted.
- `PaletteName` changes colours; `CrosshairEnabled` the hover panel; `ExportToImage`, `ExportToPdf`, `ShowRibbonPrintPreview` output. Click on a point: `CalcHitInfo(point).SeriesPoint.Tag` holds your record.

## 2. Trees: `TreeList`
```csharp
private void ShowTree(TreeList tree, object data)
{
    tree.KeyFieldName = "Id";
    tree.ParentFieldName = "ParentId";
    tree.RootValue = null;
    tree.OptionsBehavior.Editable = false;
    tree.OptionsView.ShowSummaryFooter = true;
    tree.DataSource = data;
    tree.Columns["Amount"].Format.FormatType = DevExpress.Utils.FormatType.Numeric;
    tree.Columns["Amount"].Format.FormatString = "n2";
    tree.Columns["Amount"].SummaryFooter = DevExpress.XtraTreeList.SummaryItemType.Sum;
    tree.Columns["Amount"].SummaryFooterStrFormat = "{0:n2}";
    tree.Columns["Amount"].AllNodesSummary = true;
    tree.ExpandToLevel(0);
}
```
- Data is a flat list: every record has a key and its parent's key.
- **Tested:** a record whose parent is missing from the list appears as a root. It isn't lost, but it looks misplaced.
- **Tested:** `AllNodesSummary = true` totals every level; without it only the top level is summed.
- With a `BindingList<T>` new records appear by themselves (tested). Get the record with `GetDataRecordByNode(node)`; `node.Id` is not your key.
- `RootValue` is 0 by default; use `null` when parents are nullable.
- Moving nodes: `OptionsDragAndDrop.DragNodesMode = DragNodesMode.Single` writes the new parent into the record. Refuse a move in `BeforeDropNode`.
- Checks: `OptionsView.ShowCheckBoxes`, `OptionsBehavior.AllowRecursiveNodeChecking`, then `GetAllCheckedNodes()`.
- Style by value: `NodeCellStyle`. Validation, editors and search work as in `GridView`.

## 3. Cross tables: `PivotGridControl`
```csharp
private void ShowPivot(PivotGridControl pivot, object data)
{
    PivotGridField region = pivot.Fields.Add("Region", PivotArea.RowArea);
    PivotGridField product = pivot.Fields.Add("Product", PivotArea.RowArea);
    PivotGridField month = pivot.Fields.Add("Month", PivotArea.ColumnArea);
    month.GroupInterval = PivotGroupInterval.DateMonthYear;
    month.Caption = "Month";
    PivotGridField amount = pivot.Fields.Add("Amount", PivotArea.DataArea);
    amount.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Sum;
    amount.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
    amount.CellFormat.FormatString = "n2";
    pivot.DataSource = data;
    pivot.BestFit();
}
```
Show the records behind a figure:
```csharp
private void pivotGridControl1_CellDoubleClick(object sender, PivotCellEventArgs e)
{
    PivotDrillDownDataSource rows = e.CreateDrillDownDataSource();
    ShowDetail(rows);
}
```
- **Tested trap:** `PivotGroupInterval.DateMonth` adds January 2025 and January 2026 into one column. Use `DateMonthYear`, or a `DateYear` field before the month field (both on the same `FieldName`).
- One data field has one `Area`; `AreaIndex` orders them. Users can drag fields unless `OptionsCustomization.AllowDrag = false`.
- Totals off: `OptionsView.ShowRowTotals`, `ShowColumnTotals`, `ShowRowGrandTotals`, `ShowColumnGrandTotals`.
- Computed field: `UnboundType` + `UnboundExpression`. For a ratio, compute from the totals (`UnboundExpressionMode`), not a sum of ratios.
- A chart takes the pivot itself as source: `chart.DataSource = pivot` (tested: it sets up its own members).
- `BestFit()` after the data. `ExportToXlsx` keeps the grouping.

## 4. Calendars: `SchedulerControl`
```csharp
private void ShowCalendar(SchedulerControl scheduler, object meetings, object rooms)
{
    SchedulerDataStorage storage = new SchedulerDataStorage();
    storage.Appointments.Mappings.AppointmentId = "Id";
    storage.Appointments.Mappings.Start = "Start";
    storage.Appointments.Mappings.End = "End";
    storage.Appointments.Mappings.Subject = "Subject";
    storage.Appointments.Mappings.AllDay = "AllDay";
    storage.Appointments.Mappings.Type = "Type";
    storage.Appointments.Mappings.RecurrenceInfo = "Recurrence";
    storage.Appointments.Mappings.ResourceId = "RoomId";
    storage.Resources.Mappings.Id = "Id";
    storage.Resources.Mappings.Caption = "Name";
    storage.Resources.DataSource = rooms;
    storage.Appointments.DataSource = meetings;
    scheduler.DataStorage = storage;
    scheduler.ActiveViewType = SchedulerViewType.WorkWeek;
    scheduler.GroupType = SchedulerGroupType.Resource;
    scheduler.WorkWeekView.ShowWorkTimeOnly = true;
}
```
- **Tested trap:** a scheduler created in code stays **completely black**, without any error, unless it is initialized the way the designer does it:
```csharp
private SchedulerControl CreateScheduler(Control parent)
{
    SchedulerControl scheduler = new SchedulerControl();
    ((System.ComponentModel.ISupportInitialize)scheduler).BeginInit();
    scheduler.Dock = DockStyle.Fill;
    parent.Controls.Add(scheduler);
    ((System.ComponentModel.ISupportInitialize)scheduler).EndInit();
    return scheduler;
}
```
- `Type` is an `int` and `Recurrence` a long string in the record. **Tested:** without these two mappings `SupportsRecurrence` is false, so users can't repeat an appointment.
- **Tested:** adding or changing an appointment writes to your list immediately. Save in `AppointmentsInserted`, `AppointmentsChanged` and `AppointmentsDeleted` of the storage.
- **Tested:** a new record keeps `Id = 0`. Give it its key in your `AppointmentsInserted` handler, or by the list that creates records.
- Use `SchedulerDataStorage` and `DataStorage`; `SchedulerStorage` and `Storage` are the older pair. Don't mix them.
- Own edit window: handle `EditAppointmentFormShowing`, show your form, set `e.DialogResult` and `e.Handled = true`.
- Read-only: `OptionsCustomization.AllowAppointmentCreate / Edit / Delete / Drag / Resize = UsedAppointmentType.None`.

## 5. Project plans: `GanttControl`
```csharp
private void ShowPlan(GanttControl gantt, object tasks, object links)
{
    gantt.KeyFieldName = "Id";
    gantt.ParentFieldName = "ParentId";
    gantt.RootValue = null;
    gantt.ChartMappings.TextFieldName = "Name";
    gantt.ChartMappings.StartDateFieldName = "Start";
    gantt.ChartMappings.FinishDateFieldName = "Finish";
    gantt.ChartMappings.ProgressFieldName = "Progress";
    gantt.DependencyMappings.PredecessorFieldName = "FromId";
    gantt.DependencyMappings.SuccessorFieldName = "ToId";
    gantt.DependencySource = links;
    gantt.DataSource = tasks;
    gantt.ExpandAll();
}
```
- It derives from `TreeList`, so section 2 applies. Progress is 0 to 100. Links are a second list with the two task keys.
- The left part starts narrow: give the task list room with `SplitterPosition` and set the column widths.
- `OptionsBehavior.ScheduleMode` decides whether moving a task moves the ones that follow.

## 6. Tiles: `TileControl`, `TileBar`
```csharp
private void AddFigure(TileControl tiles, TileGroup group, string caption, string figure, System.Drawing.Color color)
{
    TileItem item = new TileItem();
    item.ItemSize = TileItemSize.Wide;
    item.AppearanceItem.Normal.BackColor = color;
    item.AppearanceItem.Normal.Options.UseBackColor = true;
    TileItemElement title = new TileItemElement();
    title.Text = caption;
    title.TextAlignment = TileItemContentAlignment.TopLeft;
    TileItemElement value = new TileItemElement();
    value.Text = figure;
    value.TextAlignment = TileItemContentAlignment.BottomRight;
    value.Appearance.Normal.FontSizeDelta = 12;
    value.Appearance.Normal.Options.UseFont = true;
    item.Elements.Add(title);
    item.Elements.Add(value);
    group.Items.Add(item);
}
```
- Tiles live in a `TileGroup` in `Groups`. React in `ItemClick`, with your own key in `item.Tag`.
- Good for a start page of a few large choices or figures. For records shown as cards use `TileView` in a `GridControl`: it binds to data and tiles don't.

## 7. Gauges: `GaugeControl`
```csharp
private void ShowGauge(GaugeControl host, float percent)
{
    CircularGauge gauge = host.AddCircularGauge();
    gauge.AddDefaultElements();
    gauge.Scales[0].MinValue = 0;
    gauge.Scales[0].MaxValue = 100;
    gauge.Scales[0].Value = percent;
}
```
One figure against a range. For several figures, tiles or cards say more in less space.

## 8. Dashboards: `DashboardViewer`
```csharp
private void ShowDashboard(DashboardViewer viewer, object data)
{
    DashboardObjectDataSource source = new DashboardObjectDataSource("Sales", data);
    Dashboard dashboard = new Dashboard();
    dashboard.Title.Text = "Sales";
    dashboard.DataSources.Add(source);

    CardDashboardItem total = new CardDashboardItem();
    total.Name = "Total";
    total.DataSource = source;
    Measure amount = new Measure("Amount", SummaryType.Sum);
    amount.NumericFormat.FormatType = DataItemNumericFormatType.Number;
    amount.NumericFormat.Unit = DataItemNumericUnit.Ones;
    total.Cards.Add(new Card(amount));

    ChartDashboardItem chart = new ChartDashboardItem();
    chart.Name = "By month";
    chart.DataSource = source;
    chart.Arguments.Add(new Dimension("Month", DateTimeGroupInterval.MonthYear));
    chart.SeriesDimensions.Add(new Dimension("Region"));
    ChartPane pane = new ChartPane();
    pane.Series.Add(new SimpleSeries(new Measure("Amount", SummaryType.Sum), SimpleSeriesType.Bar));
    chart.Panes.Add(pane);

    dashboard.Items.AddRange(new DashboardItem[] { total, chart });
    viewer.Dashboard = dashboard;
}
```
- `DashboardObjectDataSource` takes any list, so a dashboard needs no connection of its own. A dashboard file made in the designer carries its own connection: use `DataLoading` / `ConfigureDataConnection` to supply the project's.
- **Tested trap:** a decimal measure is displayed as **currency**, in thousands (`6.64K €`), unless `NumericFormat` is set as above.
- Users who arrange dashboards themselves need `DashboardDesigner`; `SaveToXml` / `LoadFromXml` store the result.
- For two or three fixed charts, plain `ChartControl`s in a `LayoutControl` are lighter to load and deploy.

## 9. Which one?
| The user wants | Use |
|---|---|
| exact figures, editing | `GridControl` |
| a hierarchy | `TreeList` |
| totals by two or more criteria | `PivotGridControl` |
| a trend or a comparison | `ChartControl` |
| who is busy when | `SchedulerControl` |
| tasks with dependencies | `GanttControl` |
| several linked views, filtering each other | `DashboardViewer` |
