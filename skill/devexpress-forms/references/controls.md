# Controls, editors, layout, skins

Checked against 20.1. Newer versions add to this; for any other member use `scripts/Find-DxApi.ps1`.

Contents: controls and roles, why, customizing, editors, layout, skins, startup, deployment

## Controls and roles
| Need | Use | Instead of |
|---|---|---|
| Form, dialog, message | `XtraForm`, `XtraUserControl`, `XtraMessageBox`, `XtraInputBox`, `XtraOpenFileDialog`, `XtraSaveFileDialog` | Form, MessageBox, dialogs |
| Layout | `LayoutControl` (`LayoutControlGroup`, `LayoutControlItem`, `TabbedControlGroup`, `EmptySpaceItem`, `SplitterItem`), `DataLayoutControl` | TableLayoutPanel |
| Containers | `PanelControl`, `GroupControl`, `SplitContainerControl`, `XtraTabControl`, `XtraScrollableControl`, `SidePanel` (inside a LayoutControlItem) | Panel, GroupBox, TabControl |
| Text | `TextEdit`, `MemoEdit`, `ButtonEdit`, `LabelControl`, `HyperlinkLabelControl` | TextBox, Label |
| Numbers, dates | `SpinEdit`, `CalcEdit`, `DateEdit`, `TimeEdit`, `ProgressBarControl` | NumericUpDown, DateTimePicker |
| Yes/no, choice | `CheckEdit`, `ToggleSwitch`, `RadioGroup`, `ComboBoxEdit`, `ImageComboBoxEdit`, `CheckedComboBoxEdit` | CheckBox, RadioButton, ComboBox |
| Data lookup | `LookUpEdit` (short list), `GridLookUpEdit` (grid popup), `SearchLookUpEdit` (large list with search), `TreeListLookUpEdit` | bound ComboBox |
| Lists | `ListBoxControl`, `ImageListBoxControl`, `CheckedListBoxControl` | ListBox |
| Buttons | `SimpleButton`, `CheckButton`, `DropDownButton`, `WindowsUIButtonPanel` | Button |
| Data | `GridControl` (`GridView`, `BandedGridView`, `CardView`, `LayoutView`, `TileView`), `TreeList`, `VGridControl`, `PivotGridControl`, `DataNavigator` | DataGridView, TreeView |
| Menus | `RibbonControl`, `BarManager`, `AccordionControl`, `NavBarControl`, `DocumentManager`, `DockManager` | MenuStrip, ToolStrip |
| Visuals | `ChartControl`, `GaugeControl`, `SchedulerControl`, `PictureEdit`, `BarCodeControl` | |
| Documents | `XtraReport`, `PrintableComponentLink`, `PdfViewer`, `RichEditControl`, `SpreadsheetControl` | PrintDocument |
| Feedback | `AlertControl`, `ToastNotificationsManager`, `SplashScreenManager`, `ProgressPanel`, `DXValidationProvider`, `DXErrorProvider` | ErrorProvider |

Charts, trees, pivots, calendars, plans, tiles and dashboards have tested recipes in `data-views.md`; rich text, spreadsheet and PDF are in `documents.md`; about 50 less common controls are in `more-controls.md`.

## Why they are better than standard controls
Skins apply to everything, editors work both on forms and inside grid cells (`RepositoryItem*`), masks and formats are built in, RTL is supported, grids give sorting, filtering, grouping, totals, export and print preview without extra code.

## Customizing (main options; use only what the screen needs)
- Any control: `Appearance` (Font, ForeColor, BackColor, TextOptions; set the matching `Options.Use*`), `LookAndFeel`, `ToolTip` / `SuperTip`, `StyleController`.
- Editors (`Properties`): `Mask`, `DisplayFormat`, `EditFormat`, `NullText`, `NullValuePrompt`, `ReadOnly`, `Buttons`, `ImageOptions`, `AppearanceFocused`, `AppearanceReadOnly`.
- Lookups: `DataSource`, `ValueMember`, `DisplayMember`, `Columns`, `PopupFormSize`, `BestFitMode`, `SearchMode`.
- SimpleButton: `ImageOptions` (Image, SvgImage, Location), `PaintStyle`, `Appearance`, `AllowFocus`.
- LayoutControl: item `Text`, `TextVisible`, `TextLocation`, `Padding`, `Spacing`, `SizeConstraintsType`, `MinSize`, `MaxSize`; groups with borders or tabs; `SaveLayoutToXml`.
- GridView: `OptionsBehavior`, `OptionsView`, `OptionsSelection`, `OptionsNavigation`, `OptionsFind`, `OptionsCustomization`, `OptionsPrint`; columns (`Width`, `Fixed`, `VisibleIndex`, `GroupIndex`, `SortOrder`, `Summary`, `UnboundType`); `FormatRules`; events `RowCellStyle`, `RowStyle`, `CustomDrawCell`, `CustomColumnDisplayText`, `ValidateRow`, `ShowingEditor`.
- XtraForm: `IconOptions`, `Text`, `RightToLeft`, `RightToLeftLayout`.

## Editors: facts that save time
- Mask: `Properties.Mask.MaskType`, `Mask.EditMask`, `Mask.UseMaskAsDisplayFormat`. `MaskSettings` came later.
- `LookUpEdit.Properties.NullText` defaults to `[EditValue is null]`, visible to the user: set it. A value not in the list shows blank.
- Use `EditValue`, not `Text`, to read or bind. An empty editor holds `null` or `DBNull.Value`: test both.
- `SpinEdit.MinValue/MaxValue` limit what the user types, not a value set by code (tested).
- `EnterMoveNextControl = true` moves on Enter. Hint text: `Properties.NullValuePrompt`.
- Required fields: `DXValidationProvider` with `ConditionValidationRule`; free checks: `DXErrorProvider.SetError(control, text)`.

## Layout
- Build order: `LayoutControl` (`Dock=Fill`), a `Root` group (`GroupBordersVisible=false`, `EnableIndentsWithoutBorders=True`), then items whose `Location` + `Size` tile the group without a hole. Fill a hole with `EmptySpaceItem`.
- Every hosted editor and button gets `StyleController = this.layoutControl1`, and its item is in some group's `Items`.
- `TextSize` is shared by the items of a group so the editors line up; `TextVisible=false` for grids and buttons.
- Fixed width: `SizeConstraintsType = Custom` with `MinSize` and `MaxSize` (0 = free).
- Hide a field: `layoutItem.Visibility = LayoutVisibility.Never`. Hiding only the control leaves its label and a gap.
- `DataLayoutControl` adds binding: `DataSource` = the `BindingSource`, one item per field.
- A full, tested example is `assets/FormTemplate`.

## Skins (styles)
Apply once at startup, never per form. Keep the project's current skin unless asked.
```csharp
private static void ChooseSkin()
{
    DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");
}
```
- Vector (sharp at any DPI, have palettes): `Basic`, `The Bezier`, `Office 2019 Colorful` / `Black` / `White` / `Dark Gray`.
- Raster: `DevExpress Style`, `DevExpress Dark Style`, Office 2016, 2013, 2010 and 2007 families, Visual Studio themes.
- Extra themes need `DevExpress.BonusSkins` and `DevExpress.UserSkins.BonusSkins.Register()`.
- **A misspelt or missing skin name gives no error** (tested with WXI). Installed names: `DevExpress.Skins.SkinManager.Default.Skins`.
- Colours in code: `DXSkinColors.ForeColors` / `FillColors`, so they follow the skin.
- Icons: `ImageOptions.SvgImage`, or `ImageOptions.ImageUri.Uri = "Preview"` with `SvgImageSize` 16x16 for the built-in set (needs `DevExpress.Images`).

## Startup order in `Program.Main`
Culture first, then skins, then `WindowsFormsSettings.DefaultFont` / `DefaultMenuFont`, then the localizers, then the first form. After a form exists these no longer reach it fully.

## Deployment
The exe needs every referenced DevExpress DLL, plus the ones they load (`Data`, `Utils`, `Printing.Core`, `Office.Core`, `Images`...), and the language folders. Test on a machine without DevExpress: on a developer PC the global assembly cache hides a missing file. `Properties/licenses.licx` lists licensed controls; duplicated lines are harmless, a wrong version breaks the build.
