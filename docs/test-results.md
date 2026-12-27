# Test results

2026-12-27, DevExpress 20.1, Microsoft Windows NT 10.0.26300.0. Written by `tests\Run-Tests.ps1`.

**166 of 166 checks passed**, including 48 code examples from the guides, in 102 s.

## Build

- pass: example project compiles without warnings
- pass: UseInvoice compiles
- pass: UsePrices compiles
- pass: UseReader compiles

## Guides

- pass: Basics examples compile
- pass: Views examples compile
- pass: Documents examples compile
- pass: example runs: chart
- pass: example runs: shares
- pass: example runs: tree
- pass: example runs: pivot
- pass: example runs: calendar
- pass: example runs: gantt
- pass: example runs: tiles
- pass: example runs: gauge
- pass: example runs: tokens
- pass: example runs: search
- pass: example runs: steps
- pass: example runs: props
- pass: example runs: flyout
- pass: example runs: dash
- pass: pivot total is right
- pass: tree keeps orphan rows
- pass: appointment added in the calendar reaches the list
- pass: letter merged for two people
- pass: sheet total
- pass: sheet edits reach the list and back
- pass: FormulaInvariant works in French
- pass: PDF text found on page 2
- pass: PDF unknown text not found
- pass: damaged letter refused
- pass: saved letter is no longer modified
- pass: open PDF is not locked
- pass: no example failed while running

## Invoice form (en)

- pass: empty invoice is not saved
- pass: typed quantity is kept
- pass: quantity 0 is refused
- pass: F5 saves
- pass: line without product blocks saving
- pass: unfinished line can be deleted
- pass: delete asks first
- pass: closes with an unfinished line

## Price list form (en)

- pass: price typed in the local format
- pass: negative price is refused
- pass: locked cell is refused
- pass: unfinished typing is applied
- pass: discount 999 is refused
- pass: bad value set by code is refused
- pass: saved and opened again
- pass: damaged file changes nothing
- pass: print preview opens
- pass: closing asks, then applies
- pass: closing unchanged does not ask

## PDF reader form (en)

- pass: pages
- pass: search goes round
- pass: copy is identical, file not locked
- pass: damaged and missing files explained
- pass: wrong then right password
- pass: three wrong passwords explained
- pass: scanned PDF shown, search finds nothing
- pass: 500 pages open under 5 s
- pass: last of 500 pages found under 10 s

## Forms

- pass: UseInvoice (en): no exception
- pass: UsePrices (en): no exception
- pass: UseReader (en): no exception
- pass: UseInvoice (fr): no exception
- pass: UsePrices (fr): no exception
- pass: UseReader (fr): no exception
- pass: UseInvoice (ar): no exception
- pass: UsePrices (ar): no exception
- pass: UseReader (ar): no exception

## Invoice form (fr)

- pass: empty invoice is not saved
- pass: typed quantity is kept
- pass: quantity 0 is refused
- pass: F5 saves
- pass: line without product blocks saving
- pass: unfinished line can be deleted
- pass: delete asks first
- pass: closes with an unfinished line

## Price list form (fr)

- pass: price typed in the local format
- pass: negative price is refused
- pass: locked cell is refused
- pass: unfinished typing is applied
- pass: discount 999 is refused
- pass: bad value set by code is refused
- pass: saved and opened again
- pass: damaged file changes nothing
- pass: print preview opens
- pass: closing asks, then applies
- pass: closing unchanged does not ask

## PDF reader form (fr)

- pass: pages
- pass: search goes round
- pass: copy is identical, file not locked
- pass: damaged and missing files explained
- pass: wrong then right password
- pass: three wrong passwords explained
- pass: scanned PDF shown, search finds nothing
- pass: 500 pages open under 5 s
- pass: last of 500 pages found under 10 s

## Invoice form (ar)

- pass: empty invoice is not saved
- pass: typed quantity is kept
- pass: quantity 0 is refused
- pass: F5 saves
- pass: line without product blocks saving
- pass: unfinished line can be deleted
- pass: delete asks first
- pass: closes with an unfinished line

## Price list form (ar)

- pass: price typed in the local format
- pass: negative price is refused
- pass: locked cell is refused
- pass: unfinished typing is applied
- pass: discount 999 is refused
- pass: bad value set by code is refused
- pass: saved and opened again
- pass: damaged file changes nothing
- pass: print preview opens
- pass: closing asks, then applies
- pass: closing unchanged does not ask

## PDF reader form (ar)

- pass: pages
- pass: search goes round
- pass: copy is identical, file not locked
- pass: damaged and missing files explained
- pass: wrong then right password
- pass: three wrong passwords explained
- pass: scanned PDF shown, search finds nothing
- pass: 500 pages open under 5 s
- pass: last of 500 pages found under 10 s

## Scripts

- pass: Show-DxForm draws InvoiceForm en-US
- pass: Show-DxForm draws InvoiceForm fr-FR
- pass: Show-DxForm draws InvoiceForm ar-DZ
- pass: Show-DxForm draws PriceListForm en-US
- pass: Show-DxForm draws PriceListForm fr-FR
- pass: Show-DxForm draws PriceListForm ar-DZ
- pass: Show-DxForm draws DocumentsForm en-US
- pass: Show-DxForm draws DocumentsForm fr-FR
- pass: Show-DxForm draws DocumentsForm ar-DZ
- pass: Find-DxApi lists an inherited member
- pass: Find-DxApi says when a type does not exist
- pass: Find-DxApi says when the version is absent
- pass: Get-DxTemplate lists the gallery
- pass: Get-DxTemplate extracts a template

## checker

- pass: all 13 tests ran
- pass: correct form is accepted
- pass: form missing from the project
- pass: translation missing from the project
- pass: lambda in InitializeComponent
- pass: condition in InitializeComponent
- pass: EndInit forgotten
- pass: control not declared
- pass: event handler missing
- pass: control outside the layout
- pass: designer switched off
- pass: invalid resource file
- pass: text not translated
- pass: standard message box

## generator

- pass: all 5 tests ran
- pass: New-DxForm creates the form and its languages
- pass: the new form compiles
- pass: the new form passes the checker
- pass: the new form is drawn, English and Arabic
- pass: an existing form is never overwritten

## Package

- pass: description under 1024 characters
- pass: every file named in SKILL.md exists
- pass: every file is named in SKILL.md or a guide
- pass: dist package matches the skill folder
- pass: no private path, address or database code
