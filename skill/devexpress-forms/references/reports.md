# Reports and printing (XtraReports)

## Preview any data
A report shows whatever `DataSource` it receives: a list of objects, a `DataTable`, a `BindingSource`.
```csharp
private void ShowReport(XtraReport report, object data)
{
    report.DataMember = "";
    report.DataSource = data;
    report.RequestParameters = false;
    new ReportPrintTool(report).ShowRibbonPreviewDialog();
}
```
Tell the user when there is nothing to print: a report with no rows has zero pages and the preview is empty.

## Building the report
Its own `InvoiceReport.cs` / `.Designer.cs` / `.resx`, so it opens in the report designer. Bands: `ReportHeader` (once), `PageHeader` (column titles, every page), `GroupHeader` with `GroupFields` (one per document), `Detail` (the line), `GroupFooter` (totals), `PageFooter`.
- Lines and titles in `XRTable`, same widths in both, `Borders` on the cells. Only tables mirror in right-to-left; move free labels by hand (`x = width - x - labelWidth`).
- Binding: `new ExpressionBinding("BeforePrint", "Text", "[ProductName]")`. Expressions can compute: `[Quantity] * [Price]`, `Iif(...)`, `FormatString('{0:n2}', [Price])`.
- Totals: expression `sumSum([Amount])` **and** `Summary.Running` = `Group`, `Report` or `Page`. Format in `TextFormatString`.
- One document per page: `GroupHeader.PageBreak = BeforeBand`, `RepeatEveryPage = true`, page number restarting with the group.
- Long text: `CanGrow` on, `WordWrap` on. Hide an empty line with `CanShrink`.
- Sizes are hundredths of an inch (`ReportUnit.HundredthsOfAnInch`): A4 is 827 x 1169, and content wider than page minus margins spills onto extra pages.

**Tested, and important:** a wrong field name or a syntax error in an expression raises **no error**. The cell is just blank. So compare the "fields read" line of `Show-DxForm.ps1` with the fields of the data, letter for letter.

## Other needs
| Need | Use |
|---|---|
| Lines under a header (master-detail) | `DetailReportBand` with `DataMember` = the list property or relation name |
| Several reports in one preview | `CreateDocument()` on each, then `first.Pages.AddRange(second.Pages)` |
| Bar codes, labels | `XRBarCode` (`Symbology`), `ReportPrintOptions.DetailCountAtDesignTime`, multi-column `Detail.MultiColumn` |
| Receipt printer | `RollPaper = true`; demo `RollPaper` |
| PDF, Excel | `ExportToPdf(path)`, `ExportToXlsx(path)` |
| Let the user edit the layout | `new ReportDesignTool(etat).ShowRibbonDesignerDialog()` |
| Several grids on one page | `CompositeLink` of `PrintableComponentLink` |
| Landscape print of a grid | `gridView1.PrintInitialize` → `((PrintingSystemBase)e.PrintingSystem).PageSettings.Landscape = true` |

## Layouts saved as `.repx`
Some apps save the layout with `SaveLayoutToXml` and reload it with `LoadLayoutFromXml`, so users can personalise it. From then on, changes to the report class are invisible, because the file wins. Check for `.repx` files before concluding that an edit did nothing, and don't delete one without asking: it may hold the user's changes. Compare the class and the file with `Show-DxForm.ps1`, without and with `-Repx`. Load `.repx` files only from a trusted source: they can contain scripts.
