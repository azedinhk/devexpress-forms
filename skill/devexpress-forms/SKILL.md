---
name: devexpress-forms
description: Expert guide for DevExpress WinForms (C#) - building, converting, fixing, styling, localizing and printing screens with GridControl, LayoutControl, editors and lookups, Ribbon/BarManager, charts, TreeList, PivotGrid, Scheduler, Gantt, tiles, dashboards, RichEdit, Spreadsheet, PdfViewer and XtraReports, kept editable in the Visual Studio designer, in any language including right-to-left. Use whenever the user asks to create, add, redo, modify or debug a form, screen, window, dialog, list, grid, column, total, lookup, report, print preview, Excel export, chart, tree, pivot table, calendar, dashboard, letter or mail merge, spreadsheet, PDF viewer, skin, menu or layout in a C# project that references DevExpress, or asks how something in DevExpress works, even if they don't say "DevExpress" or name a designer file.
---

# DevExpress WinForms, done properly

Good work here means three things: the user can **open the form in the Visual Studio designer**, it works in **every language of the app**, and every member used **exists in the project's DevExpress version**. Online docs describe the newest release, and memory mixes releases, so check instead of guessing.

This skill is about the interface. A form displays and edits data; where the data comes from is the project's business. Follow what the project already does and don't bring in a data technology.

## 1. Look first
1. Read the `.csproj`: DevExpress version, target framework, old-style or SDK-style, `RootNamespace`, and which `.resx` languages exist.
2. Read one or two sibling forms and any `CLAUDE.md` or `README`. The project's naming, language, layout habits and helpers win over this skill.
3. No version control? Copy the files you are about to change before a large edit.

## 2. Pick the kind of screen
| Screen | Shell |
|---|---|
| Browse / list / journal | filters on top, one read-only grid, action buttons. Start from `scripts/New-DxForm.ps1` |
| Figures at a glance, trends, hierarchy, planning | `references/data-views.md`, section 9 to choose |
| Writing letters, filling an Excel sheet, reading a PDF | `references/documents.md` |
| Record editor | `DataLayoutControl` bound to a `BindingSource`, one item per field, Save / Cancel |
| List + editor | record editor above or beside a read-only grid on the same `BindingSource` |
| Document with lines | header editors, editable detail grid with totals, action buttons |
| Report | `XtraReport` with its own designer files: `references/reports.md` |
| Main window, navigation, wizard, wait screen | `references/templates-navigation.md` |

The generator writes a form that compiles, passes the checker and contains no data access: it raises `DataRequested` and shows its `DataSource`.
```powershell
powershell -ExecutionPolicy Bypass -File scripts\New-DxForm.ps1 -Project C:\app\app.csproj -Name OrdersForm -Title "Orders" -Cultures fr,ar
```

## 3. Read what the task needs
| Task | Read |
|---|---|
| Grid: editing, adding rows, validation, totals, colours, filter, export | `references/grid.md` |
| Which control, editors, lookups, layout, skins, startup, deployment | `references/controls.md` |
| Chart, tree, pivot, calendar, Gantt, tiles, gauge, dashboard | `references/data-views.md` |
| Word documents, letters, mail merge, spreadsheet, PDF viewer | `references/documents.md` |
| Any other control: which one, when | `references/more-controls.md` |
| Report, preview, labels, export | `references/reports.md` |
| Several languages, right-to-left, clipped or unmirrored screens | `references/rtl-localization.md` |
| Ribbon, tabs, splash, wizard, Template Gallery | `references/templates-navigation.md` |
| Something not covered | `references/sources.md` |

## 4. Rules, and why
- **DevExpress controls for everything visible.** Standard ones ignore the skin and look foreign. `BindingSource` and other non-visual parts are fine.
- **One `LayoutControl` with `Dock=Fill`, every control inside it in a `LayoutControlItem`.** That is what makes resizing, fonts, DPI and mirroring work. A control added to `layoutControl1.Controls` without an item floats at 0,0.
- **Build the interface in `InitializeComponent`, not in the constructor**, so the user can edit it in the designer. No `[DesignerCategory("Code")]`.
- **`InitializeComponent` holds only simple assignments**: no loop, `if`, lambda, `var`, `?.` or helper call. It compiles, then the designer refuses to open. Logic goes in the constructor or `Load`.
- **Keep data access out of the form's drawing code.** Expose properties and events, or bind to what the project provides. The form can then be tested, reused and opened in the designer without any data.
- **Register every file** in an old-style `.csproj`; an unregistered one is silently ignored by the build. SDK-style projects do it by themselves.
  ```xml
  <Compile Include="OrdersForm.cs"><SubType>Form</SubType></Compile>
  <Compile Include="OrdersForm.Designer.cs"><DependentUpon>OrdersForm.cs</DependentUpon></Compile>
  <EmbeddedResource Include="OrdersForm.resx"><DependentUpon>OrdersForm.cs</DependentUpon></EmbeddedResource>
  ```
- **In a localized app, captions live in the `.resx`**, through `resources.ApplyResources(this.ctrl, "ctrl")`, in every language.
- **Targeted edits.** Don't rewrite or reformat a working file, and don't regenerate a Designer.cs to change one property.
- **`XtraMessageBox`, not `MessageBox`**: it follows the skin and the reading direction.
- **Print through a preview** unless the user asks to print directly.
- **Never raise the DevExpress version to get a feature.** It touches every form, the licence and the deployment. Offer the way that works in the installed version.

## 5. Verify any member before using it
```powershell
powershell -ExecutionPolicy Bypass -File scripts\Find-DxApi.ps1 GridView "RowCell|Validat"   # members of a type, inherited included
powershell -ExecutionPolicy Bypass -File scripts\Find-DxApi.ps1 -Search "CheckBoxSelector"    # which type has it
```
It reads the DevExpress installed on this PC (`-Version 20.1` to choose). For instance 20.1 has no `MaskSettings` (use `Properties.Mask`), no WXI skin and no HTML templates.

## 6. Finish: build, check, look
Each step catches what the others miss.
1. **Build** with the MSBuild of Visual Studio (find it with `vswhere`) and the project's usual configuration and platform. If the program is running its `.exe` is locked: build to another `OutDir`, don't close it.
2. **Check** `scripts\Test-DxForm.ps1 -Project app.csproj -Form OrdersForm`: registration, designer safety, missing layout items, handlers, untranslated texts. Fix every ERROR. WARNs that an old form already had are not yours to fix; mention them.
3. **Look** `scripts\Show-DxForm.ps1 -Exe ...\app.exe -Form OrdersForm -Out <folder> -Culture en-US,fr-FR`, then open the images. It only runs the constructor, so nothing is loaded. It works on reports too and lists the fields they read. Look for clipped text, a button without a word, an unmirrored layout, narrow columns. The black title bar and empty grids are normal. Use the `.exe` that sits beside its language folders.

4. **Use it**, when the form edits data: with sample objects, add a line, leave it unfinished, then try Save, Delete and closing the window. Use real clicks and keys: `PerformClick()` runs validation differently and gives false failures.

Then say what was built and checked, and what was not: opening in the designer, real data and the printed page remain for the user.
