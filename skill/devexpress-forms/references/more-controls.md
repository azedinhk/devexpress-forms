# Less common controls

When to use each one. For its members run `scripts/Find-DxApi.ps1 <name>`. Not listed here means not reviewed, not that it doesn't exist: search with `-Search`.

Contents: catalogue, tested examples

## Catalogue
| Control | Use it for |
|---|---|
| **Choosing and entering** | |
| `TokenEdit` | several values as removable chips: tags, recipients |
| `PopupContainerEdit` + `PopupContainerControl` | any panel in a drop-down |
| `ColorPickEdit`, `FontEdit`, `ImageEdit`, `MemoExEdit` | colour, font, picture or long text in a drop-down |
| `TimeSpanEdit`, `DurationEdit` | a length of time (not a time of day) |
| `CalendarControl`, `DateNavigator` | a visible calendar, the calendar beside a scheduler. Month only: `DateEdit` with `Properties.VistaCalendarViewStyle = YearView` |
| `TrackBarControl`, `RangeTrackBarControl`, `ZoomTrackBarControl` | an approximate number, a from-to, a zoom |
| `RatingControl` | stars |
| `PopupGalleryEdit`, `GalleryControl` | choosing by picture |
| `BreadCrumbEdit` | a path |
| **Finding and filtering** | |
| `SearchControl` | a search box outside the grid or list it filters (`Client`) |
| `FilterControl` | the user builds conditions (`SourceControl`, `FilterString`) |
| `RangeControl` | selecting a period on a small chart (`Client`) |
| **Showing** | |
| `StepProgressBar` | where a process stands |
| `MarqueeProgressBarControl` | work of unknown length |
| `SparklineEdit` | a tiny trend, also inside a grid cell |
| `SvgImageBox`, `ImageSlider` | vector drawing with clickable parts, a series of pictures |
| `TreeMapControl`, `SunburstControl` | shares inside a hierarchy |
| `MapControl` | points and regions; online backgrounds need internet and usually a provider key |
| `DiagramControl` | flow charts and organisation charts, editable |
| `DocumentViewer` | a report preview inside your own form |
| **Arranging** | |
| `TablePanel`, `StackPanel` | a fixed table or a simple row. `LayoutControl` stays the default for forms |
| `FlyoutPanel` | a panel sliding in over the form: details, filters |
| `NavigationPane`, `TabPane`, `NavigationFrame` | pages with side tabs, top tabs, or no tabs |
| `SeparatorControl`, `SplitterControl` | a line, a movable border |
| `BackstageViewControl`, `RecentItemControl` | the File page of a Ribbon |
| `RibbonStatusBar` | status line of a Ribbon form |
| `TileNavPane`, `ToolboxControl` | navigation by tiles, a palette of tools |
| **Settings and devices** | |
| `PropertyGridControl` | editing the properties of an object without building a form |
| `CameraControl` | a picture from a webcam (`TakeSnapshot`); start and stop it with the form |
| `SnapControl` | documents laid out by users in a Word-like editor |

## Tested examples
Chips:
```csharp
private void SetUpTags(TokenEdit edit, string[] tags)
{
    edit.Properties.EditValueSeparatorChar = ';';
    edit.Properties.Tokens.BeginUpdate();
    foreach (string tag in tags) edit.Properties.Tokens.AddToken(tag, tag);
    edit.Properties.Tokens.EndUpdate();
}
```
`EditValue` is one string: `"new;urgent"`.

Search box for a grid, and conditions built by the user:
```csharp
private void LinkSearch(SearchControl search, FilterControl filter, GridControl grid)
{
    search.Client = grid;
    filter.SourceControl = grid;      // then filter.ApplyFilter() on a button
}
```
Steps of a process:
```csharp
private void ShowSteps(StepProgressBar bar, string[] steps, int current)
{
    foreach (string step in steps)
    {
        StepProgressBarItem item = new StepProgressBarItem();
        item.ContentBlock2.Caption = step;
        bar.Items.Add(item);
    }
    bar.SelectedItemIndex = current;
}
```
A panel over the form:
```csharp
private void SetUpDetails(FlyoutPanel panel, Control owner)
{
    panel.OwnerControl = owner;
    panel.Options.AnchorType = DevExpress.Utils.Win.PopupToolWindowAnchor.Right;
    panel.Options.CloseOnOuterClick = true;
}                                     // panel.ShowPopup() and panel.HidePopup()
```
Settings of an object, without building a form:
```csharp
private void EditSettings(PropertyGridControl properties, object settings)
{
    properties.SelectedObject = settings;
    properties.RetrieveFields();
    properties.BestFit();
}
```
Names, groups and help come from `[DisplayName]`, `[Category]` and `[Description]` on the class.

A message that closes by itself:
```csharp
private void Inform(string text)
{
    XtraMessageBoxArgs args = new XtraMessageBoxArgs();
    args.Caption = Text;
    args.Text = text;
    args.Buttons = new DialogResult[] { DialogResult.OK };
    args.AutoCloseOptions.Delay = 3000;
    args.AutoCloseOptions.ShowTimerOnDefaultButton = true;
    XtraMessageBox.Show(args);
}
```
