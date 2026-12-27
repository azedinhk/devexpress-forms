# GridControl recipes

Every code block compiles against 20.1.6; behaviours marked **tested** were run. Names: `gridControl1`, `gridView1`, `colQuantity`, `colPrice`. The grid binds to any list: `BindingList<T>`, `List<T>`, `DataTable`, `BindingSource`.

Contents: 1 Vocabulary, 2 Saving what was typed, 3 Adding rows, 4 Validation, 5 Blocking cells, 6 Totals and computed columns, 7 Formats, 8 Colours, 9 Lookups in cells, 10 Selection and double-click, 11 Search and filter, 12 Export, 13 Speed, 14 Options, 15 When it does not work

## 1. Vocabulary
- `GridControl` holds the data; the `GridView` shows it. Columns, events and options are on the view.
- A **row handle** is a position on screen, not in the table. 0..`DataRowCount-1` are data rows, negative ones are group rows, `GridControl.NewItemRowHandle` is the row being added.
- Get the record with `GetRow(handle)` (`GetDataRow` for a `DataTable`), never with the handle as an index in your list: after a sort or filter they differ.
- Bind to `BindingList<T>` rather than `List<T>` when rows are added: `List<T>` does not tell the grid.
- Loop with `DataRowCount`. `RowCount` also counts groups and hides collapsed rows.
- While loading, call `gridControl1.ForceInitialize()` before reading cells.

## 2. Saving what was typed (the classic lost value)
**Tested:** typing puts the value in the editor only. `PostEditor()` moves it to the cell, but the record is not committed (a `DataRow` still says `Unchanged`). `UpdateCurrentRow()` finishes the job. Clicking a button that takes the focus commits by itself (**tested**), but F5, a toolbar or Ribbon item, or a button with `AllowFocus = false` leaves the editor open. So do both before saving:
```csharp
private bool CommitGrid(GridView view)
{
    if (!view.PostEditor()) return false;      // refused by ValidatingEditor
    return view.UpdateCurrentRow();            // refused by ValidateRow
}
```
For header editors bound to a `BindingSource`, also call `source.EndEdit()`.

## 3. Adding rows
**Tested:** `AddNewRow()` works without a visible new-item row, and the list receives the row only after `UpdateCurrentRow()`. Fill defaults with `e.RowHandle`:
```csharp
private void gridView1_InitNewRow(object sender, InitNewRowEventArgs e)
{
    GridView view = (GridView)sender;
    view.SetRowCellValue(e.RowHandle, "Quantity", 1);
}
```
### Fast keyboard entry
Set `OptionsNavigation.EnterMoveNextColumn = true`, then add a line when Enter is pressed at the end. Use `ProcessGridKey` of the `GridControl`: `KeyDown` of the view does not fire while a cell editor is open.
```csharp
private void gridControl1_ProcessGridKey(object sender, KeyEventArgs e)
{
    if (e.KeyCode != Keys.Enter || gridView1.FocusedColumn != colPrice) return;
    if (!CommitLine()) { e.Handled = true; return; }
    if (gridView1.FocusedRowHandle < gridView1.DataRowCount - 1) return;
    AddLine();
    e.Handled = true;
}

private void AddLine()
{
    gridView1.AddNewRow();
    gridView1.FocusedColumn = gridView1.VisibleColumns[0];
    gridView1.ShowEditor();
}

private bool CommitLine()
{
    return gridView1.PostEditor() && gridView1.UpdateCurrentRow();
}

private void DeleteLine()
{
    if (gridView1.FocusedRowHandle < 0)   // the line being added
    {
        gridView1.CancelUpdateCurrentRow();
        return;
    }
    if (XtraMessageBox.Show(this, "Delete this line?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        gridView1.DeleteRow(gridView1.FocusedRowHandle);
}
```

### An unfinished line blocks the form
**Tested:** while the current line fails `ValidateRow`, the grid keeps the focus. A click on another button is swallowed, "Delete line" included, and the window refuses to close. So whenever a grid validates its lines:
- Set `CausesValidation = false` on the Delete and Cancel buttons, in the designer.
- Let the window close:
```csharp
private void Form_FormClosing(object sender, FormClosingEventArgs e)
{
    gridView1.CancelUpdateCurrentRow();
    e.Cancel = false;   // it arrives as true when validation failed
}
```
If the form tracks unsaved changes, ask there and set `e.Cancel = true` when the user wants to stay.

## 4. Validation
`ValidatingEditor` = one cell. `ValidateRow` = the whole line. **Tested:** `SetRowCellValue` from code raises `CellValueChanged` but skips `ValidatingEditor`; `ValidateRow` runs at `UpdateCurrentRow` or when leaving the line.
```csharp
private void gridView1_ValidatingEditor(object sender, BaseContainerValidateEditorEventArgs e)
{
    GridView view = (GridView)sender;
    if (view.FocusedColumn.FieldName != "Quantity") return;
    double q;
    if (double.TryParse(Convert.ToString(e.Value), out q) && q > 0) return;
    e.Valid = false;
    e.ErrorText = "Enter a quantity above zero.";
}

private void gridView1_ValidateRow(object sender, ValidateRowEventArgs e)
{
    GridView view = (GridView)sender;
    if (!string.IsNullOrEmpty(Convert.ToString(view.GetRowCellValue(e.RowHandle, "Product")))) return;
    e.Valid = false;
    view.SetColumnError(view.Columns["Product"], "Choose a product.");
}

// Without this the grid asks its own question
private void gridView1_InvalidRowException(object sender, InvalidRowExceptionEventArgs e)
{
    e.ExceptionMode = ExceptionMode.NoAction;
}
```

## 5. Blocking some cells
`OptionsColumn.AllowEdit = false` for a column; `ShowingEditor` when it depends on the row or on rights:
```csharp
private void gridView1_ShowingEditor(object sender, CancelEventArgs e)
{
    GridView view = (GridView)sender;
    if (view.FocusedColumn == colPrice && Convert.ToBoolean(view.GetFocusedRowCellValue("Closed") is DBNull ? false : view.GetFocusedRowCellValue("Closed"))) e.Cancel = true;
}
```

## 6. Totals and computed columns
**Tested:** footer totals follow the data by themselves. `OptionsView.ShowFooter = true`, then `colX.Summary.Add(SummaryItemType.Sum, "Price", "{0:n2}")`. Read a total with `colPrice.SummaryItem.SummaryValue` (may be null).

A display-only amount needs no event, just an unbound column. **Tested:** an empty quantity makes the whole expression empty, hence `IsNull`:
```csharp
private void AddAmountColumn()
{
    GridColumn col = gridView1.Columns.AddVisible("AmountCalc", "Amount");
    col.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
    col.UnboundExpression = "Round(IsNull([Quantity], 0) * IsNull([Price], 0), 2)";
    col.OptionsColumn.AllowEdit = false;
}
```
If the amount is stored, compute it in `CellValueChanged` with `e.RowHandle`, and test `e.Column` first or you loop.

## 7. Formats
Set **both** parts. **Tested:** with `FormatType` left at `None`, `FormatString` does nothing.
```csharp
private void FormatColumns()
{
    colQuantity.DisplayFormat.FormatType = FormatType.Numeric;
    colQuantity.DisplayFormat.FormatString = "#,0.###############";   // every decimal, no rounding
    colPrice.DisplayFormat.FormatType = FormatType.Numeric;
    colPrice.DisplayFormat.FormatString = "n2";
}
```
- A format on the repository item wins over the column's.
- A column typed `string` ignores numeric formats: fix the type of the field, not the format.
- Editors: `Properties.Mask.EditMask = "n2"`, `Mask.MaskType = Numeric`, `Mask.UseMaskAsDisplayFormat = true`.

## 8. Colours
Prefer `FormatRules` (the user can see and edit them in the designer) to `RowStyle` code:
```csharp
private void HighlightNegatives()
{
    GridFormatRule rule = new GridFormatRule();
    rule.Column = colQuantity;
    rule.ApplyToRow = true;
    rule.Rule = new FormatConditionRuleExpression { Expression = "[Quantity] < 0", PredefinedName = "Red Fill, Red Text" };
    gridView1.FormatRules.Add(rule);
}

private void gridView1_RowStyle(object sender, RowStyleEventArgs e)
{
    if (e.RowHandle < 0) return;                       // groups, filter row, new row
    object quantity = ((GridView)sender).GetRowCellValue(e.RowHandle, "Quantity");
    if (quantity is double && (double)quantity == 0) e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
}
```
`DXSkinColors` stays readable when the skin changes; fixed colours don't. `RowStyle` runs for every painted row: keep it to reading values.

## 9. Lookups in cells
- Short list: `RepositoryItemLookUpEdit`. Thousands of records: `RepositoryItemSearchLookUpEdit` (columns in its `PopupView`).
- Add the item to `gridControl1.RepositoryItems`, then `colX.ColumnEdit = item`. One item can serve several columns.
- **Tested:** a value absent from the list shows as **blank**, not as an error. A blank cell therefore usually means a deleted record or a list not filled yet.
- `NullText` defaults to `[EditValue is null]`: set it to `""`.
- A cascading list (products of a category) is filtered in `ShownEditor` on `gridView1.ActiveEditor`, never on the shared repository item, which would blank the other rows.
- React as soon as a choice is made: `EditValueChanged` of the repository item, then `gridView1.PostEditor()`.

## 10. Selection and double-click
```csharp
private void gridView1_DoubleClick(object sender, EventArgs e)
{
    GridView view = (GridView)sender;
    GridHitInfo hit = view.CalcHitInfo(view.GridControl.PointToClient(Control.MousePosition));
    if (!hit.InRow && !hit.InRowCell) return;        // otherwise a header opens it too
    object record = view.GetRow(hit.RowHandle);
    if (record != null) OpenRecord(record);
}

private List<string> SelectedCodes()
{
    return gridView1.GetSelectedRows().Where(h => h >= 0)
        .Select(h => Convert.ToString(gridView1.GetRowCellValue(h, "Code"))).ToList();
}
```
- Double-click fires only if the grid is not editable (or `OptionsBehavior.EditorShowMode = MouseDownFocused`/`Click`).
- Check boxes to choose rows: `OptionsSelection.MultiSelect = true` and `MultiSelectMode = CheckBoxRowSelect`.

## 11. Search and filter
- `OptionsFind.AlwaysVisible = true` gives a search box. `OptionsView.ShowAutoFilterRow = true` gives a filter per column.
- From code: `gridView1.ActiveFilterString = "[Quantity] > 0"`. Build one with typed text through `CriteriaOperator`, so an apostrophe does not break it:
```csharp
private void FilterByName(string text)
{
    gridView1.ActiveFilterCriteria = string.IsNullOrWhiteSpace(text) ? null
        : new FunctionOperator(FunctionOperatorType.Contains, new OperandProperty("Name"), new OperandValue(text));
}
```

## 12. Export
`gridView1.ExportToXlsx(path)` keeps filter, groups and totals. The file open in Excel raises `IOException`: catch it and say so. `ShowRibbonPrintPreview()` prints the grid as it is; an official document deserves an `XtraReport`.

## 13. Speed
- Changing many rows: `BeginDataUpdate()` ... `EndDataUpdate()` in `finally`. Changing options or columns: `BeginUpdate` / `EndUpdate`.
- Load what the grid needs up front; no lookup per row in `CustomColumnDisplayText` or `CustomUnboundColumnData`.
- `BestFitColumns()` on thousands of rows is slow; set `BestFitMaxRowCount`.
- Keep the user's place after a reload: remember the code, then `FocusedRowHandle = gridView1.LocateByValue("Code", code)`.

## 14. Options by kind of grid
| Setting | Editable detail | Read-only list |
|---|---|---|
| `OptionsBehavior` | `AllowAddRows`, `AllowDeleteRows` = True | `Editable=false`, `ReadOnly=true` |
| `OptionsSelection` | `MultiSelectMode=CellSelect`, `EnableAppearanceFocusedCell=false` | `MultiSelect=true` to print several |
| `OptionsView` | `ShowFooter`, `ShowGroupPanel=false`, `ShowIndicator=false`, `EnableAppearanceEvenRow`, `ColumnAutoWidth=false` | the same |
| `OptionsNavigation` | `EnterMoveNextColumn=true` | the same |
| `GridControl` | `TabStop=false` | `TabStop=false` |

## 15. When it does not work
| Symptom | Usual cause |
|---|---|
| Last typed value not saved | section 2 |
| Column empty | `FieldName` differs from the property or column in the data (case matters) |
| Lookup cell blank | value missing from the list, or list filled later (section 9) |
| Extra columns appear | columns not defined before `DataSource`; set `OptionsBehavior.AutoPopulateColumns=false` |
| Format ignored | `FormatType` is None, or the column is a string (section 7) |
| Double-click does nothing | grid editable: the editor takes the click (section 10) |
| `VisibleColumns` empty | read during loading: `ForceInitialize()` |
| Wrong record edited | row handle used as a table index (section 1) |
