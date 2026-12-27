# Template Gallery, navigation, wait screens

## The gallery without Visual Studio
In Visual Studio: *Add New Item > DevExpress Template Gallery*. The same templates, readable from here:
```powershell
powershell -ExecutionPolicy Bypass -File scripts\Get-DxTemplate.ps1                              # list
powershell -ExecutionPolicy Bypass -File scripts\Get-DxTemplate.ps1 "Wizard Form" -Out C:\tmp\tpl  # C# files
```
To use an extracted template:
1. Replace the placeholders: `$rootnamespace$` / `$safeprojectname$` (namespace), `$safeitemrootname$` / `$newitemname$` (class), `$MainFormClassName$`, and `$VersionSuffix$` (`.v20.1`) in a `.csproj`. Remove `$if$ ... $endif$`, keeping the inside when the condition holds.
2. **Don't name the class like its base**: `WaitForm`, `SplashScreen`, `XtraForm` give "circular base type". Name the `.resx` after the class, or it opens with "could not find any resources".
3. Templates hold sample data and English captions: take the structure, then apply this skill's rules.

## The 63 WinForms templates of 20.1
53 of the 54 that contain C# were compiled on 20.1; the last is a web service. "Wizard" = Visual Studio generates the code, so there is little or nothing to extract.

| Template | Gives | Good for |
|---|---|---|
| **Common, items** | | |
| Form, User Control | empty `XtraForm` / `XtraUserControl` | base of anything |
| Toolbar Form, Ribbon Form, Fluent Design Form | main window shells | a **new** app |
| Wizard Form | `WizardControl` with welcome, inner and finish pages | import, setup |
| Splash Screen, Progress Indicator | `SplashScreen`, `WaitForm` | start-up, long work |
| Code File | empty class | |
| **Common, applications** | | |
| Blank, Toolbar Based, Ribbon Based, Fluent Design | the same shells as a project | a new app |
| Tabbed UI Application | `TabForm`: browser-like tabs in the title bar | several equal documents |
| **Outlook Inspired, Tabbed MDI, Hybrid UI**, each as form and as user control | | |
| Navigation Container | Outlook: Ribbon, side panel and `OfficeNavigationBar`. Tabbed: docked list and `DocumentManager` tabs. Hybrid: `TileBar` with large tiles | main window of the three styles: office, many screens open, touch |
| Business Object Collection | read-only grid with New / Edit / Delete / Refresh / Print | list screens |
| Business Object | `DataLayoutControl` editor with Save / Save & Close / Save & New / Reset / Delete | record sheet |
| **Popular UIs** | | |
| Grid Based UI (2 styles), UI-ready Form application | Ribbon window with a grid, or an empty container | a one-screen app |
| UI-ready Form, UI-ready User Control | wizard: choose one of the styles above | |
| **Windows UI** | | |
| Blank, Tile, Wizard Application | full-screen `WindowsUIView` with tiles and pages | kiosk, touch screen |
| **MVVM** | | |
| Blank View Model, View & View Model | `INotifyPropertyChanged` class, a view with `MVVMContext` | only when the project already uses MVVM |
| **Custom controls** | | |
| Custom Data Editor | an editor with its `RepositoryItem`, view info and painter, registered for grids | an editor needed in forms **and** cells |
| Custom Data Grid | `GridControl` + `GridView` descendants with registration | shared behaviour of all grids. Try a helper method first |
| Custom Solutions | empty project for them | |
| **Business applications** | | |
| Word Processing, Spreadsheet, PdfViewer, Scheduling | wizard: only project settings when extracted | complete office-like apps |
| Map, Dashboard Designer, Dashboard Viewer | complete apps with sample data | see `data-views.md` |
| **Reports, dashboards** | | |
| Report, Scheduler Report | empty `XtraReport`, `XtraSchedulerReport` | see `reports.md` |
| Dashboard | empty `Dashboard` class | |
| **Data tools and services** | | |
| ORM Persistent Object, ORM Data Model Wizard, OData v3 Service | DevExpress's own data layer (XPO) | only if the project uses it |
| Scaffolding (4) | wizard: screens generated from an existing data model | same |
| 24x7 App Monitoring | connects the app to an online error-reporting service | ask first: it sends data outside |

The "UI Templates" in recent videos use HTML/CSS and need a version newer than 20.1.

## Existing apps keep their navigation
Whether the app uses `BarManager` menus, a Ribbon or an accordion, a new screen gets one `BarButtonItem` (next free `Id`, `MaxItemId` raised, caption in every language) and an `ItemClick` handler like its neighbours. Don't propose a new shell unless asked.

## Long work
```csharp
private void RunWithWaitForm(Action work)
{
    SplashScreenManager.ShowForm(this, typeof(MyWaitForm), true, true, false);
    try
    {
        SplashScreenManager.Default.SetWaitFormCaption("Please wait...");
        work();
    }
    finally
    {
        SplashScreenManager.CloseForm(false);     // always close it, even after an error
    }
}
```
`MyWaitForm` derives from `WaitForm` (template *Progress Indicator*). Show message boxes after closing it, or they hide behind it.

## Tabs of screens
```csharp
private void OpenTab(DevExpress.XtraBars.Docking2010.Views.Tabbed.TabbedView view, XtraForm screen)
{
    foreach (DevExpress.XtraBars.Docking2010.Views.BaseDocument d in view.Documents)
        if (d.Form != null && d.Form.GetType() == screen.GetType()) { view.ActivateDocument(d.Form); screen.Dispose(); return; }
    screen.MdiParent = this;
    screen.Show();
}
```
The main form needs `IsMdiContainer = true` and a `DocumentManager` with `MdiParent` set.
