# Handoff

For the next person, or the next Claude session, working on this project.

## Where it stands
The skill is complete for DevExpress WinForms 20.1 and all tests pass. It is ready to publish once the first section of [PLAN.md](PLAN.md) is done.

## Where things are
| Path | Content |
|---|---|
| `skill/devexpress-forms/` | the skill, **the only copy to edit** |
| `skill/devexpress-forms/SKILL.md` | what Claude reads first: rules, and which guide to open |
| `skill/devexpress-forms/references/` | the guides |
| `skill/devexpress-forms/scripts/` | the five tools |
| `skill/devexpress-forms/assets/FormTemplate/` | the form that `New-DxForm.ps1` copies |
| `LICENSE` | MIT; the same file is in the skill folder, so that it travels with the package |
| `examples/Demo/` | three example forms, sample data only |
| `tests/` | the test suite; `programs/` holds the code that uses the forms |
| `dist/devexpress-forms.skill` | the package, made by `Build-Package.ps1` |

## Changing something
1. Edit in `skill/devexpress-forms`.
2. `powershell -ExecutionPolicy Bypass -File Build-Package.ps1`
3. `powershell -ExecutionPolicy Bypass -File tests\Run-Tests.ps1 -Report docs\test-results.md`

When a test fails, the suite keeps its folder and prints the path: the `.out` files and `run\<program>.<language>\log.*.txt` tell what happened.

## Decisions to keep
- **Interface only.** No database code and nothing from a particular project: the skill is for everybody.
- **A claim marked "Tested" was seen while running code.** Never add the mark from memory or from the online documentation, which describes newer versions.
- **`SKILL.md` stays short.** Details go in a guide, read only when needed.
- **Nothing from DevExpress in the repository**: no DLL, no gallery template, no copied documentation.

## How the tests read the guides
- Every ```` ```csharp ```` block must compile. For something that should not, use another fence.
- `documents.md`, `data-views.md` and `more-controls.md` are also run: their examples are methods called by name from `tests/programs/Documents.cs` and `Views.cs`. Renaming a method means changing it there too.
- The other guides are compiled only, each block in its own class based on `Base` in `Basics.cs`.

## Traps met while testing
- Use real key and mouse messages. `PerformClick()` skips validation and gives false results.
- An editor opened by a character message alone is not the same as a key press: send `WM_KEYDOWN`.
- Another window can take the keyboard focus during a test, and a key is then lost. `Focused()` takes it back before every key.
- Windows must be on the screen (almost transparent) for some controls to draw. Off the screen they stay black.
- `SchedulerControl` created in code stays black without `BeginInit` and `EndInit`.
- Print previews save their layout in the registry; two at once collide. The tests take turns.

## Not known yet
See "Not tested" in [REPORT.md](REPORT.md).
