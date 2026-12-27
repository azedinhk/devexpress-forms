# Report

## In short
The skill does what it promises on DevExpress 20.1: every check of the test suite passes ([full list](docs/test-results.md)). The three example forms were also opened by hand in the Visual Studio designer. It has **not** been tried on another DevExpress version.

## What was tested
| Area | How |
|---|---|
| Guides | the 48 C# examples are taken from the guides and compiled; those of the charts, planning and document guides are also run on sample data |
| Example forms | an invoice, a spreadsheet price list and a PDF reader are used with simulated keys and clicks, in English, French and Arabic |
| Wrong input | negative prices, text in number cells, unfinished lines, closing without saving, wrong passwords |
| Files | damaged, missing, protected, scanned, already open, and a 500-page PDF |
| Checker | a correct form is broken in 12 ways, one at a time; each must be reported |
| Generator | a new project in a folder with a space and an accent, with four languages |
| Package | no private path, address or database code; the package is identical to the folder |

The suite itself was tested by giving it a copy of the skill with faults planted in it: it reported them.

## Problems the tests found, now fixed
| Problem | Where |
|---|---|
| The checker crashed on a damaged language file instead of reporting it | `Test-DxForm.ps1` |
| Buttons did nothing unless a cell was being edited: `CloseCellEditor` returns false when no cell is open | spreadsheet guide |
| A wrong PDF password raises no error, so the page stayed blank | PDF guide |
| The search example said "not found" after the last match | PDF guide |
| A damaged Word or Excel file raises no error, and saving would lose the original | document guide |
| The API lookup said that some existing types did not exist | `Find-DxApi.ps1` |

## Not tested
- **Visual Studio designer, beyond the three example forms.** Those were opened by hand on 27 December 2026. For any other form, the checker looks for what is known to stop the designer, which is not the same as opening it.
- **DevExpress versions other than 20.1**, and .NET 6 or newer projects.
- **A real printer.** Print windows and previews do open.
- **Pasting in the spreadsheet from the clipboard.** Wrong values set by code are refused.
- **The gain from the skill.** The same request with and without the skill has not been compared.
- **Two gallery templates**: the Dashboard Designer did not finish opening, and the Map one was not opened. 53 of the 54 C# templates compiled.

## Known limits
- In 20.1 a sheet stays left to right inside a right-to-left form.
- When the user leaves the window twice while typing in one cell of a sheet, the control selects the text and the next key replaces it.
- DevExpress's own texts (print window, OK, Cancel) stay in English unless its translations are installed; the guide explains how to supply them.
- `New-DxForm.ps1` registers files in old-style `.csproj` projects.
