# Languages and right-to-left

Tested on 20.1.6 unless marked otherwise.

## How a form changes language
`Program.Main` sets `CurrentUICulture` before the first form. Then `ApplyResources` reads `OrdersForm.ar.resx` (or `.fr.resx`, `.he.resx`...) over the neutral `OrdersForm.resx`. The form needs `Localizable = True`. A language file needs only what differs: texts, some widths and, for a right-to-left language,
```xml
<data name="$this.RightToLeft" type="System.Windows.Forms.RightToLeft, System.Windows.Forms"><value>Yes</value></data>
<data name="$this.RightToLeftLayout" type="System.Boolean, mscorlib"><value>True</value></data>
```
Set RTL on the form, not with the global `WindowsFormsSettings.RightToLeft` when the app also runs in a left-to-right language.

## Who mirrors
| Element | In right-to-left |
|---|---|
| `LayoutControl` / `DataLayoutControl` | swaps its items by itself |
| `GridControl` | column order, alignment and footer reversed by itself |
| `XtraMessageBox` | by itself (one more reason to avoid `MessageBox`) |
| `Panel` and other standard containers | no; children keep their left coordinate |
| Report tables | yes, with `RightToLeft` and `RightToLeftLayout` = Yes on the report |
| Report labels placed freely | no: compute `x = width - x - labelWidth`, or put them in a table |

## The mirroring flag
`layoutControl1.OptionsView.RightToLeftMirroringApplied`:
- absent or `false`: the layout mirrors when the form is RTL. **Want this in new forms.**
- `true`: "these positions are already mirrored", so nothing moves.

Visual Studio writes `true` when the form is saved while its `Language` is a right-to-left one. Item positions are in the Designer.cs, shared by every language, so arranging the layout in Arabic also rearranges English. Arrange with `Language = (Default)` and switch language only for texts and widths. In an existing form that has `true`, leave it unless the user complains: its layout may have been built around it.

## Data with one name per language
Choose the column in the constructor, after `InitializeComponent()`:
```csharp
private void ApplyLanguage()
{
    if (RightToLeft != System.Windows.Forms.RightToLeft.Yes) return;
    lookUpEdit1.Properties.DisplayMember = "NameAr";
    repositoryItemLookUpEdit1.DisplayMember = "NameAr";
}
```
Change the lookup's popup columns too, otherwise the list stays in the first language.

## Texts of DevExpress itself (filter menu, find panel, buttons)
DevExpress installs satellite assemblies for a few languages (de, es, ja); others come from its localization service. Without them, write `Localizer` classes (`class MyGridLocalizer : GridLocalizer`, `class MyEditorsLocalizer : Localizer`) and set them once at startup with `GridLocalizer.Active = ...`, `Localizer.Active = ...`. To translate one more text, override its `GridStringId` / `StringId`.

## Small traps
- Negative numbers in a right-to-left grid can show the minus on the right. Prefix the format with U+200E: `"\u200E#,0.00;\u200E-#,0.00"`.
- Arabic text is taller than Latin and may be clipped in some fonts and sizes. Look at the rendered form, then try Tahoma around 9.75.
- `HorzAlignment.Near` / `Far` follow the direction; `Near` is the right side in Arabic. Don't swap them by hand on top of it.
- Source files with accents or non-Latin text: UTF-8 **with BOM**. Without it the compiler or an editor may read them wrongly.
- Reports: `XtraReport.ApplyLocalization("ar")` applies the language of a localizable report before it is created.
