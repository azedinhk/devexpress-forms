# DevExpress Forms: a skill for Claude

Teaches Claude to build **DevExpress WinForms screens in C#** that open in the Visual Studio designer, work in several languages including right-to-left ones, and use only what exists in the DevExpress version you have installed.

<a href="https://ko-fi.com/zinoone"><img src="https://storage.ko-fi.com/cdn/kofi5.png" alt="Support this project on Ko-fi" height="36"></a>

| Invoice | Price list in a spreadsheet, French | PDF reader, Arabic |
|---|---|---|
| ![Invoice form](docs/images/invoice-english.png) | ![Price list form](docs/images/prices-french.png) | ![PDF reader form](docs/images/reader-arabic.png) |

These three forms are in [examples/Demo](examples/Demo). They were made with the skill and use sample data only.

## Why
Asked for a DevExpress form, an AI assistant tends to mix versions, build the screen in the constructor so that the designer cannot open it, or forget one language. This skill gives it checked guides, a tool that looks up the installed API, and a checker that finds those mistakes.

## What is inside
- **Guides** for grids, editors and layout, charts, trees, pivots, calendars, Gantt, dashboards, reports, Word documents, spreadsheets, PDF files, ribbons, translation and right-to-left. Their code examples are compiled by the test suite, and the traps marked "Tested" were observed by running them.
- **Five scripts**

| Script | What it does |
|---|---|
| `New-DxForm.ps1` | creates a list screen with filters, grid, Excel and print, in the languages you want |
| `Test-DxForm.ps1` | finds the mistakes that compile but break the designer or a language |
| `Show-DxForm.ps1` | draws a form in each language, without opening Visual Studio |
| `Find-DxApi.ps1` | says which members exist in the installed version |
| `Get-DxTemplate.ps1` | reads the DevExpress Template Gallery |

The skill is about the interface only. It adds no database code and follows whatever your project already uses.

## This skill or the official ones?
DevExpress publishes its own free [agent skills](https://github.com/DevExpress/agent-skills). If you use a recent version, start there. This project is for older and multilingual WinForms applications.

| | Official WinForms skills | This skill |
|---|---|---|
| DevExpress version | written for 26.2; they keep the version of an existing project | tested with 20.1 only |
| Products | many: WinForms, WPF, Blazor, web, reports and more | WinForms and its reports |
| Designer-friendly code | yes | yes, with a script that checks for known mistakes |
| Checking that a member exists | online documentation, through the DevExpress MCP server | the DevExpress files installed on your PC |
| Translated and right-to-left forms | no guide found | guide, checks, and a picture of the form in each language |
| Spreadsheet and PDF viewer controls | no guide found | guide |
| AI chat, MVVM, property grid | a skill for each | not a focus |
| Maintained by | DevExpress | one person |

Compared on 27 December 2026 by searching the files of the official WinForms skills (release 2.2.0). Something wrong or out of date? Please open an issue.

## Install
**Claude Code:** copy the folder `skill/devexpress-forms` into `.claude/skills` of your user folder. In PowerShell:
```powershell
git clone https://github.com/azedinhk/devexpress-forms.git; Set-Location devexpress-forms
New-Item -ItemType Directory "$HOME\.claude\skills" -Force; Copy-Item skill\devexpress-forms "$HOME\.claude\skills" -Recurse -Force
```
**Claude app:** download [devexpress-forms.skill](https://github.com/azedinhk/devexpress-forms/releases/latest/download/devexpress-forms.skill) and upload it where you manage your skills.

Then ask in your own words, for example: *"Create an orders form with a customer list, a date filter and a print button, in English and French."*

## Requirements
- Windows, Visual Studio 2019 or newer, and **your own licensed DevExpress WinForms**. Nothing from DevExpress is included here.
- Tested with DevExpress **20.1** only. The scripts look for the newest version installed, but other versions have not been tried.
- The three example forms open in the Visual Studio designer (opened by hand with DevExpress 20.1).

## Tests
```powershell
powershell -ExecutionPolicy Bypass -File tests\Run-Tests.ps1
```
It takes about a minute. See the [latest results](docs/test-results.md), the [report](REPORT.md) with the known limits, and the [plan](PLAN.md).

## Support this project
This skill was built and tested with Claude, by one person with a paid Claude subscription. If it saves you time, a donation helps pay for that subscription, and so for new guides and tests. It stays free either way.

<a href="https://ko-fi.com/zinoone"><img src="https://storage.ko-fi.com/cdn/kofi5.png" alt="Support this project on Ko-fi" height="36"></a>

The Ko-fi page is also the home of my colouring books: a tip there supports this work too.

No money to spare? A star, or a bug report with your DevExpress version, helps just as much.

## Licence
[MIT](LICENSE): free to use, change and share, also in commercial work, as long as the licence text stays with it. DevExpress itself needs its own licence.

## Disclaimer
Independent project, not affiliated with or endorsed by Developer Express Inc. or Anthropic. DevExpress and Claude are trademarks of their respective owners.
