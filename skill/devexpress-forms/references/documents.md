# Word documents, spreadsheets, PDF files

`RichEditControl`, `SpreadsheetControl` and `PdfViewer`. Every example was compiled and run on 20.1; "Tested" marks observed behaviour.

Contents: 1 before starting, 2 toolbar, 3 opening and saving, 4 rich text, 5 spreadsheet, 6 PDF, 7 which one

## 1. Before starting
- Assemblies to reference and deploy: `XtraRichEdit` + `RichEdit.Core`, `XtraSpreadsheet` + `Spreadsheet.Core`, `XtraPdfViewer` + `Pdf.Core` + `Pdf.Drawing`, all with `Office.Core`. If the project has none of them yet, tell the user first.
- **Licence:** showing documents in these controls and using `control.Document` comes with the WinForms controls. Extension methods documented with "You need an active license for..." (`worksheet.Import(...)`, `CreateDataTable`, creating or editing PDF files) belong to the separate Office File API. They compile without it, so check before using them.
- Is it needed? A fixed printed layout is a report (`reports.md`), a table with totals is a `GridControl`, and an Excel file from a grid is `ExportToXlsx`. Use these controls when the **user** writes or opens documents.
- Several types share a name between the libraries (`Table`, `DocumentFormat`, `SearchOptions`): in a file that uses both, write the full name.

## 2. Toolbar
In the designer: the control's smart tag, *Create Ribbon*. In code:
```csharp
private void AddRibbon(RichEditControl editor)
{
    editor.Options.Behavior.Open = DevExpress.XtraRichEdit.DocumentCapability.Hidden;     // the form decides which file
    editor.Options.Behavior.Save = DevExpress.XtraRichEdit.DocumentCapability.Hidden;
    editor.Options.Behavior.SaveAs = DevExpress.XtraRichEdit.DocumentCapability.Hidden;
    editor.Options.Behavior.CreateNew = DevExpress.XtraRichEdit.DocumentCapability.Hidden;
    RibbonControl ribbon = editor.CreateRibbon();
    editor.FindForm().Controls.Add(ribbon);
}
```
- **Tested:** `CreateRibbon()` of the rich editor and the spreadsheet only *returns* the ribbon, so without `Controls.Add` nothing appears. `PdfViewer.CreateRibbon()` returns nothing and adds it to the form itself.
- `SpreadsheetControl` has the same `Options.Behavior`. Set the options before creating the ribbon. Hiding Save does not hide Save As.
- On a small form, skip the ribbon and offer two or three `SimpleButton`s that call the methods below.

## 3. Opening and saving
```csharp
private bool OpenLetter(RichEditControl editor, string path)
{
    string problem = null;
    RichEditInvalidFormatExceptionEventHandler onError = (s, e) => problem = e.Exception.Message;
    editor.InvalidFormatException += onError;
    try
    {
        editor.LoadDocument(path);
    }
    catch (Exception ex)       // missing file, no access
    {
        problem = ex.Message;
    }
    finally
    {
        editor.InvalidFormatException -= onError;
    }
    if (problem == null) return true;
    editor.CreateNewDocument();
    XtraMessageBox.Show(problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    return false;
}
```
- **Tested trap: a damaged file raises no exception.** The rich editor even returns `true` and shows the raw content; the spreadsheet shows an empty sheet. Only the `InvalidFormatException` event tells you (the spreadsheet has the same event). If the user then saves, the original is lost.
- **Tested trap:** `Modified` was still `true` after saving, in both controls. Set it to `false` yourself after a successful save, or the form asks about unsaved changes every time.
```csharp
private void SaveLetter(RichEditControl editor, string path)
{
    editor.SaveDocument(path, DevExpress.XtraRichEdit.DocumentFormat.OpenXml);
    editor.Modified = false;
}
```
- Code that fills a document also sets `Modified`. Reset it after filling if that isn't the user's change.
- When closing: if `Modified`, ask Yes / No / Cancel in `FormClosing`.
- Keeping the document with a record instead of a file: `OpenXmlBytes` or `RtfText` for rich text; `SaveDocument(DocumentFormat)` returns the bytes of a spreadsheet and `LoadDocument(bytes, format)` reads them. Avoid `HtmlText` for storage: it loses page layout.
- **Tested:** the rich editor and the spreadsheet release the file after opening it. `PdfViewer` keeps it **locked** until `CloseDocument()`, unless `DetachStreamAfterLoadComplete = true` was set before loading.

## 4. Rich text: `RichEditControl`
A letter with fields, then one copy per record:
```csharp
private void WriteLetter(RichEditControl editor)
{
    Document document = editor.Document;
    document.BeginUpdate();
    document.AppendText("Dear ");
    document.Fields.Create(document.Range.End, "MERGEFIELD Name");
    document.AppendText(",\nYour balance is ");
    document.Fields.Create(document.Range.End, "MERGEFIELD BalanceText");
    document.AppendText(".\n");
    document.Fields.Update();
    document.EndUpdate();
}
```
```csharp
private void MergeLetters(RichEditControl template, object records, string path)
{
    DevExpress.XtraRichEdit.API.Native.MailMergeOptions options = template.CreateMailMergeOptions();
    options.DataSource = records;
    options.MergeMode = MergeMode.NewSection;      // one page per record
    template.MailMerge(options, path, DevExpress.XtraRichEdit.DocumentFormat.OpenXml);
}
```
- `records` is any list; field names are its property names. Users can write the template in Word (*Insert > Quick Parts > Field > MergeField*).
- **Tested trap:** a number format inside the field follows Word's rules, not .NET's: `\# "#,##0.00"` prints 7 as `  ,  7.00`. Give the record a ready-made text property (`BalanceText`), as here. `\# "0.00"` is safe.
- **Tested:** an unknown field name leaves an empty space, with no error. Compare the names with the properties.
- Simple placeholders: `document.ReplaceAll("{name}", value, SearchOptions.CaseSensitive)` returns the number replaced; 0 means that the template has changed.

Tables:
```csharp
private void AddTable(RichEditControl editor, string[] headers, IList<string[]> rows)
{
    Document document = editor.Document;
    document.BeginUpdate();
    Table table = document.Tables.Create(document.Range.End, rows.Count + 1, headers.Length, AutoFitBehaviorType.AutoFitToWindow);
    for (int c = 0; c < headers.Length; c++)
    {
        document.InsertText(table[0, c].Range.Start, headers[c]);
        for (int r = 0; r < rows.Count; r++)
            document.InsertText(table[r + 1, c].Range.Start, rows[r][c]);
    }
    CharacterProperties bold = document.BeginUpdateCharacters(table.Rows[0].Range);
    bold.Bold = true;
    document.EndUpdateCharacters(bold);
    document.EndUpdate();
}
```
- Put many changes between `BeginUpdate` and `EndUpdate`. Positions move after each insertion: take `table[r, c].Range` again, don't keep old ranges.
- `ReadOnly` stops the user, not your code (tested).
- Look: `ActiveViewType` `PrintLayout` (pages), `Draft`, or `Simple` for a comment box. For a comment box also hide the rulers: `Options.HorizontalRuler.Visibility`, `Options.VerticalRuler.Visibility`.
- Right-to-left text: `ParagraphProperties.RightToLeft = true` between `BeginUpdateParagraphs` and `EndUpdateParagraphs`. The form's own direction does not change the text.
- Output: `ExportToPdf(path)`, `ShowPrintPreview()`.
- `RichEditDocumentServer` does the same without a window, for a batch. Dispose it.

## 5. Spreadsheet: `SpreadsheetControl`
```csharp
private void FillSheet(SpreadsheetControl sheet, IList<Sale> sales)
{
    IWorkbook workbook = sheet.Document;
    Worksheet page = workbook.Worksheets[0];
    workbook.BeginUpdate();
    try
    {
        page.Name = "Sales";
        page.Cells[0, 0].Value = "Date";
        page.Cells[0, 1].Value = "Product";
        page.Cells[0, 2].Value = "Amount";
        for (int i = 0; i < sales.Count; i++)
        {
            page.Cells[i + 1, 0].Value = sales[i].Date;
            page.Cells[i + 1, 1].Value = sales[i].Product;
            page.Cells[i + 1, 2].Value = (double)sales[i].Amount;
        }
        int last = sales.Count + 1;                // Excel numbers rows from 1
        page.Cells[last, 2].FormulaInvariant = "=SUM(C2:C" + last + ")";
        page.Range["A2:A" + last].NumberFormat = "dd/mm/yyyy";
        page.Range["C2:C" + (last + 1)].NumberFormat = "#,##0.00";
        page.Range["A1:C1"].Font.Bold = true;
        page.FreezeRows(0);
        page.Columns.AutoFit(0, 2);
    }
    finally
    {
        workbook.EndUpdate();
    }
}
```
```csharp
private List<Sale> ReadSheet(SpreadsheetControl sheet)
{
    sheet.CloseCellEditor(CellEditorEnterValueMode.Default);
    List<Sale> sales = new List<Sale>();
    Worksheet page = sheet.Document.Worksheets[0];
    CellRange used = page.GetUsedRange();
    for (int r = 1; r <= used.BottomRowIndex; r++)
    {
        CellValue date = page.Cells[r, 0].Value, amount = page.Cells[r, 2].Value;
        if (!date.IsDateTime || !amount.IsNumeric) continue;      // totals, blanks, text
        sales.Add(new Sale { Date = date.DateTimeValue, Product = page.Cells[r, 1].Value.TextValue, Amount = (decimal)amount.NumericValue });
    }
    return sales;
}
```
- **Tested trap:** `Formula` expects the separators of the PC's language. In French `=IF(1>0,5,6)` and `=1.5*2` throw `ArgumentException`. **Use `FormulaInvariant`** in code: comma, point, English names. Function names are English in both: `SOMME` gives `#NAME?`.
- **Tested:** text that looks like a number stays text and is left out of sums. Assign numbers and dates as such, or use `SetValueFromText`, which reads the PC's format.
- `Value` keeps full precision; `DisplayText` is what is seen. Check `IsNumeric` / `IsDateTime` before reading.
- While the user is typing, the value isn't in the cell: `CloseCellEditor` before reading, as above. `SaveDocument` does it by itself (tested).
- Leaving the window twice while typing in the same cell selects the text typed so far, and the next key replaces it (tested). The control does this itself; know it before searching for a fault in the form.
- `CellValueChanged` fires for the user's changes, not for your code (tested).
- Rows and columns count from 0 in `Cells[r, c]` and from 1 in `"A1"`.

Bound to a list, both ways:
```csharp
private void BindSheet(SpreadsheetControl sheet, BindingList<Sale> sales)
{
    ExternalDataSourceOptions options = new ExternalDataSourceOptions();
    options.ImportHeaders = true;
    sheet.Document.Worksheets[0].DataBindings.BindToDataSource(sales, 0, 0, options);
}
```
**Tested:** an edited cell changes the object, and an added record appears as a new row.

Only some cells editable:
```csharp
private void LockSheet(SpreadsheetControl sheet, string editable, string password)
{
    Worksheet page = sheet.Document.Worksheets[0];
    page.Range[editable].Protection.Locked = false;
    page.Protect(password, WorksheetProtectionPermissions.Default);
}
```
Protection stops the user, not your code (tested), and it prevents mistakes; it does not keep a secret.

A form where the user fills in a sheet also needs these, all found by using one (tested):
- **`CloseCellEditor` returns `false` when no cell is being edited**, not only when a value is refused. `if (!sheet.CloseCellEditor(...)) return;` makes a Save button do nothing, silently. Use:
```csharp
private bool CommitCell(SpreadsheetControl sheet)      // false: the value being typed was refused
{
    return !sheet.IsCellEditorActive || sheet.CloseCellEditor(CellEditorEnterValueMode.Default);
}
```
- Call it before saving, printing and reading. In `FormClosing`, test `Modified || IsCellEditorActive`: unfinished typing doesn't set `Modified`.
- Typing in a locked cell shows a built-in message about an "Unprotect Sheet" button of the ribbon. Handle `ProtectionWarning`, set `e.Handled = true` and show your own words.
- Rules per cell: `page.DataValidations.Add(range, DataValidationType.Decimal, DataValidationOperator.Between, 0, 100)`, then `ErrorTitle` and `ErrorMessage`. They check typing only; values set by code pass, so check again when reading.
- To show a refused cell, set `SelectedCell`, then `ScrollTo` a few rows **above** it: `ScrollTo` puts that row at the top and hides the ones before.
- Codes such as `001`: set `NumberFormat = "@"` before the value. The format `0.##` shows 10 as `10.`; use `General`.
- Opening a file into such a form: load it in a second `SpreadsheetControl`, check it, and copy the values by code. Loading it into the visible one replaces your locks and formulas.
- Right-to-left form: the sheet itself stays left to right in 20.1, but its scroll bar is mirrored. Set the control's `RightToLeft = No`; the rest of the form still mirrors.

## 6. PDF: `PdfViewer`
```csharp
private bool OpenPdf(PdfViewer viewer, string path)
{
    try
    {
        viewer.DetachStreamAfterLoadComplete = true;      // otherwise the file stays locked
        viewer.LoadDocument(path);
        viewer.ZoomMode = PdfZoomMode.FitToWidth;
        return true;
    }
    catch (Exception ex)       // missing, damaged
    {
        XtraMessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }
}
```
From memory, for example a document kept with a record:
```csharp
private void ShowPdf(PdfViewer viewer, byte[] content)
{
    viewer.DetachStreamAfterLoadComplete = true;      // allows closing the stream
    using (MemoryStream stream = new MemoryStream(content)) viewer.LoadDocument(stream);
}
```
```csharp
private bool FindInPdf(PdfViewer viewer, string text)
{
    PdfTextSearchStatus status = viewer.FindText(text).Status;      // each call goes to the next match and selects it
    if (status == PdfTextSearchStatus.Finished) status = viewer.FindText(text).Status;      // after the last one: start again
    return status == PdfTextSearchStatus.Found;
}
```
- Unlike the other two, a damaged file **does** throw (tested).
- A scanned PDF is a picture: the search finds nothing, and that is not a fault.
- **Tested trap:** after the last match `FindText` returns `Finished`, not `Found`, once; the next call starts again from the first. Testing only `Found` tells the user that a word on the page doesn't exist. `NotFound` is the real "no".
- **Tested trap: a wrong password or Cancel raises no exception.** `LoadDocument` returns and nothing is shown. Test `IsDocumentOpened` after loading and say why it is empty. Only one attempt is allowed by default: set `PasswordAttemptsLimit = 3`. Your own prompt, in the app's language (`viewer.PasswordRequested += ...`):
```csharp
private void AskPassword(object sender, PdfPasswordRequestedEventArgs e)
{
    using (TextEdit editor = new TextEdit())
    {
        editor.Properties.UseSystemPasswordChar = true;
        XtraInputBoxArgs box = new XtraInputBoxArgs { Owner = this, Caption = Text, Prompt = "Password", Editor = editor };
        e.PasswordString = XtraInputBox.Show(box) as string;      // null, from Cancel, stops the questions
    }
}
```
- A list beside the viewer: load in the grid's `FocusedRowObjectChanged`, which also fires for the first row and with a null `Row` for an empty list. Write problems in a label, not a message box, or the arrow keys stop at every bad file.
- Page buttons: `CurrentPageNumber` from 1 to `PageCount`; refresh them in `CurrentPageChanged`, which also follows scrolling and searching.
- `Print()` opens a dialog with its own preview. Saving a copy of an unchanged file: `File.Copy`; with filled fields: `SaveDocument(path)`.
- In a right-to-left form the viewer needs no setting; the page stays as written.
- Links: handle `UriOpening` and set `e.Cancel = true` to block or confirm them.
- It shows, searches, prints and fills forms; it does not edit pages. `ReadOnly = true` blocks form filling and comments. `NavigationPaneInitialVisibility = Hidden` removes the side panel.
- Page as a picture: `CreateBitmap(pageNumber, largestEdge)`, pages from 1.
- To show your **own** report, use its preview directly instead of a PDF.
- `CloseDocument()` when the user moves to another record.

## 7. Which one?
| The user wants | Use |
|---|---|
| letters, contracts, notes with formatting | `RichEditControl` |
| one letter for many people | `MailMerge` |
| an Excel file to fill in or calculate | `SpreadsheetControl` |
| only a list exported to Excel | `gridView1.ExportToXlsx` |
| reading a supplier's PDF | `PdfViewer` |
| an invoice, a label, a statement | `XtraReport` |
