<#
Runs every test of the skill, in parallel, in a new temporary folder. Nothing outside that folder is changed, except -Report
and the window layout that the DevExpress print preview keeps in the registry.
  powershell -ExecutionPolicy Bypass -File tests\Run-Tests.ps1
  powershell -ExecutionPolicy Bypass -File tests\Run-Tests.ps1 -Report docs\test-results.md -Keep
Needs Windows, Visual Studio 2019 or newer (MSBuild) and DevExpress WinForms 20.1. Almost transparent windows appear for a moment.
Exit code: 1 when a test fails.
#>
param([string]$Skill, [string]$Version = '20.1', [string]$Report, [switch]$Keep)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
if (!$Skill) { $Skill = "$repo\skill\devexpress-forms" }
$Skill = (Resolve-Path $Skill).Path
$bin = "${env:ProgramFiles(x86)}\DevExpress $Version\Components\Bin\Framework"
if (!(Test-Path $bin)) { Write-Output "DevExpress $Version not found: $bin"; exit 2 }
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (!$msbuild) { Write-Output 'MSBuild not found'; exit 2 }
$csc = "$(Split-Path $msbuild)\Roslyn\csc.exe"
$clock = [Diagnostics.Stopwatch]::StartNew()
$work = Join-Path ([IO.Path]::GetTempPath()) "dxforms-$PID"; New-Item -ItemType Directory $work, "$work\use", "$work\guide", "$work\shots" | Out-Null
$results = New-Object Collections.Generic.List[object]
function Check($group, $name, $ok, $detail) { $results.Add([pscustomobject]@{ Group = $group; Name = $name; Ok = [bool]$ok; Detail = "$detail" }) }
function Launch($name, $file, $arguments, $dir) {
    if ($file -like "$work*" -and !(Test-Path $file)) { Check 'Runner' "$name can start" $false "$file was not built"; return }
    $p = @{ FilePath = $file; WorkingDirectory = $dir; PassThru = $true; WindowStyle = 'Hidden'; RedirectStandardOutput = "$work\$name.out"; RedirectStandardError = "$work\$name.err" }
    if ($arguments) { $p.ArgumentList = $arguments }
    $x = Start-Process @p; $null = $x.Handle; $x | Add-Member Label $name -PassThru
}
function Finish($list, $seconds) {
    $end = (Get-Date).AddSeconds($seconds)
    foreach ($p in $list) { $left = [int][Math]::Max(1, ($end - (Get-Date)).TotalMilliseconds); if (!$p.WaitForExit($left)) { $p.Kill(); Check 'Runner' "$($p.Label) finished in time" $false "stopped after $seconds s" } }
}
function Out($name) { $t = ''; foreach ($e in 'out', 'err') { if (Test-Path "$work\$name.$e") { $t += [IO.File]::ReadAllText("$work\$name.$e") } }; $t }
function Expect($group, $text, $table) { foreach ($k in $table.Keys) { Check $group $k ($text -match "(?m)$($table[$k])") '' } }

# ---- 1. guides: every csharp example goes into a class, with #line so that an error names the guide
function Blocks($file) {
    $t = [IO.File]::ReadAllText("$Skill\references\$file")
    foreach ($m in [regex]::Matches($t, '(?s)```csharp\r?\n(.*?)```')) { [pscustomobject]@{ Line = ($t.Substring(0, $m.Index) -split "`n").Count + 1; File = $file; Code = $m.Groups[1].Value } }
}
function Usings($name) { (([IO.File]::ReadAllLines("$PSScriptRoot\programs\$name.cs") | Where-Object { $_ -match '^using [\w.]+( = [\w.]+)?;' }) -join "`n") + "`n" }
$views = 'data-views.md', 'more-controls.md'; $docs = @('documents.md')
$basic = @(Get-ChildItem "$Skill\references" -Filter *.md | ForEach-Object Name | Where-Object { $_ -notin ($views + $docs) })
$n = 0; $total = 0
$s = Usings Basics; foreach ($b in $basic | ForEach-Object { Blocks $_ }) { $n++; $total++; $s += "class B$n : Base {`n#line $($b.Line) `"$($b.File)`"`n$($b.Code)`n}`n" }
[IO.File]::WriteAllText("$work\guide\Basics.g.cs", $s)
foreach ($x in @(@('Views', $views, ''), @('Documents', $docs, ' : Form'))) {
    $s = (Usings $x[0]) + "partial class H$($x[2]) {`n"; foreach ($b in $x[1] | ForEach-Object { Blocks $_ }) { $total++; $s += "#line $($b.Line) `"$($b.File)`"`n" + ($b.Code -replace 'private (void|bool)', 'public $1') + "`n" }
    [IO.File]::WriteAllText("$work\guide\$($x[0]).g.cs", $s + '}')
}
$refs = Get-ChildItem $bin -Filter DevExpress.*.dll | Where-Object { $_.Name -notmatch 'Xpf|Web|Mvc|AspNet|\.Design|Blazor|Wpf|Installers|CodeRush|Xaf|ExpressApp|Persistent|Core\.Reporting' } | ForEach-Object { "/r:`"$($_.FullName)`"" }
[IO.File]::WriteAllLines("$work\refs.rsp", @('/nologo', '/utf8output', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', '/r:System.Data.dll', '/r:System.Configuration.dll') + $refs)

# ---- 2. build the example and the test programs
Copy-Item "$repo\examples\Demo" "$work\Demo" -Recurse
foreach ($d in 'bin', 'obj') { if (Test-Path "$work\Demo\$d") { Remove-Item "$work\Demo\$d" -Recurse -Force } }
$src = "$PSScriptRoot\programs"
$jobs = @(Launch build $msbuild "`"$work\Demo\Demo.csproj`" -nologo -v:q -m" $work
    Launch c.Basics $csc "`"@$work\refs.rsp`" /target:library /out:Basics.dll `"$src\Basics.cs`" Basics.g.cs" "$work\guide"
    Launch c.Views $csc "`"@$work\refs.rsp`" /out:Views.exe `"$src\Views.cs`" Views.g.cs" "$work\guide"
    Launch c.Documents $csc "`"@$work\refs.rsp`" /out:Documents.exe `"$src\Documents.cs`" Documents.g.cs" "$work\guide"
    Launch c.MakeSamples $csc "`"@$work\refs.rsp`" /out:MakeSamples.exe `"$src\MakeSamples.cs`"" "$work\use")
Finish $jobs 80
Check 'Build' 'example project compiles without warnings' ($jobs[0].ExitCode -eq 0 -and (Out build) -notmatch 'warning|error') (Out build)
foreach ($c in 'Basics', 'Views', 'Documents') { $o = Out "c.$c"; Check 'Guides' "$c examples compile" ($o -notmatch 'error CS') (($o -split "`n" | Where-Object { $_ -match 'error CS' } | Select-Object -First 3) -join ' ') }
Copy-Item "$work\Demo\bin\*" "$work\use" -Recurse -Force
$jobs = @('UseInvoice', 'UsePrices', 'UseReader' | ForEach-Object { Launch "c.$_" $csc "`"@$work\refs.rsp`" /r:Demo.exe /out:$_.exe `"$src\$_.cs`"" "$work\use" })
$jobs += Launch samples "$work\use\MakeSamples.exe" '' "$work\use"
$jobs += Launch docs.r "$work\guide\Documents.exe" 'r' "$work\guide"
Finish $jobs 60
foreach ($c in 'UseInvoice', 'UsePrices', 'UseReader') { Check 'Build' "$c compiles" ((Out "c.$c") -notmatch 'error CS') '' }
if (Test-Path "$work\guide\merged.pdf") { Copy-Item "$work\guide\merged.pdf" "$work\guide\ready.pdf" }

# ---- 3. run everything at the same time
$ps = 'powershell'; $o = '-NoProfile -ExecutionPolicy Bypass -File'
$jobs = @(Launch views "$work\guide\Views.exe" '' "$work\guide")
foreach ($x in 's', 'p', 'n') { $jobs += Launch "docs.$x" "$work\guide\Documents.exe" $x "$work\guide" }
foreach ($c in @(@('en', 'en-US'), @('fr', 'fr-FR'), @('ar', 'ar-DZ'))) { foreach ($e in 'UseInvoice', 'UsePrices', 'UseReader') { New-Item -ItemType Directory "$work\run\$e.$($c[0])" -Force | Out-Null; Copy-Item "$work\use\*" "$work\run\$e.$($c[0])" -Recurse; $jobs += Launch "$e.$($c[0])" "$work\run\$e.$($c[0])\$e.exe" "$($c[0]) $($c[1])" "$work\run\$e.$($c[0])" } }
$jobs += Launch checker $ps "$o `"$PSScriptRoot\Checker.Tests.ps1`" -Skill `"$Skill`" -Project `"$work\Demo`" -Work `"$work\checker`"" $work
$jobs += Launch generator $ps "$o `"$PSScriptRoot\Generator.Tests.ps1`" -Skill `"$Skill`" -Project `"$work\Demo`" -Work `"$work\generator`" -MSBuild `"$msbuild`"" $work
$jobs += Launch find1 $ps "$o `"$Skill\scripts\Find-DxApi.ps1`" GridView FocusedRow" $work
$jobs += Launch find2 $ps "$o `"$Skill\scripts\Find-DxApi.ps1`" NoSuchTypeAtAll" $work
$jobs += Launch find3 $ps "$o `"$Skill\scripts\Find-DxApi.ps1`" GridView -Version 1.1" $work
$jobs += Launch gallery $ps "$o `"$Skill\scripts\Get-DxTemplate.ps1`"" $work
$jobs += Launch gallery2 $ps "$o `"$Skill\scripts\Get-DxTemplate.ps1`" `"Wizard Form`" -Out `"$work\tpl`"" $work
foreach ($f in 'InvoiceForm', 'PriceListForm', 'DocumentsForm') { $jobs += Launch "show.$f" $ps "$o `"$Skill\scripts\Show-DxForm.ps1`" -Exe `"$work\Demo\bin\Demo.exe`" -Form $f -Out `"$work\shots`" -Culture en-US,fr-FR,ar-DZ" $work }
Finish $jobs 110

# ---- 4. judge
$t = Out views
foreach ($x in 'chart', 'shares', 'tree', 'pivot', 'calendar', 'gantt', 'tiles', 'gauge', 'tokens', 'search', 'steps', 'props', 'flyout', 'dash') { Check 'Guides' "example runs: $x" ($t -match "(?m)^$x ok") '' }
Expect 'Guides' $t ([ordered]@{ 'pivot total is right' = 'grand=(\d+) expect=\1 '; 'tree keeps orphan rows' = 'roots=2 all=5 footer=36.5'; 'appointment added in the calendar reaches the list' = 'added: list=3 last=Added room=2' })
$r = Out docs.r; $sheet = Out docs.s; $p = Out docs.p; $new = Out docs.n
Expect 'Guides' $r ([ordered]@{ 'letter merged for two people' = 'merged: Dear Alpha.*1,234\.50.*Dear Beta.*7\.00' })
Expect 'Guides' $sheet ([ordered]@{ 'sheet total' = 'read rows=3 sum=1234[.,]8'; 'sheet edits reach the list and back' = 'cell to list: Changed[\s\S]*list to cell: FromList[\s\S]*added row: New'; 'FormulaInvariant works in French' = 'FormulaInvariant ,: no error value=5' })
Expect 'Guides' $p ([ordered]@{ 'PDF text found on page 2' = 'find Beta=True page=2'; 'PDF unknown text not found' = 'find nothing=False' })
Expect 'Guides' $new ([ordered]@{ 'damaged letter refused' = 'open bad=False'; 'saved letter is no longer modified' = 'saved Modified=False'; 'open PDF is not locked' = 'guide example ok=True free=True find=True' })
Check 'Guides' 'no example failed while running' ("$t$r$sheet$p$new" -notmatch 'FAIL|Unhandled') ''
foreach ($c in 'en', 'fr', 'ar') {
    $l = @{}; foreach ($e in 'UseInvoice', 'UsePrices', 'UseReader') { $f = "$work\run\$e.$c\log.$c.txt"; $l[$e] = if (Test-Path $f) { [IO.File]::ReadAllText($f) } else { '' } }
    Expect "Invoice form ($c)" $l.UseInvoice ([ordered]@{ 'empty invoice is not saved' = 'save empty: .*saved=0'; 'typed quantity is kept' = 'typed 3 \+ Enter: .*P1 x3 @450\.00'; 'quantity 0 is refused' = 'typed 0 \+ Enter .*error=\S'; 'F5 saves' = 'then F5: .*x10 .*saved=1'; 'line without product blocks saving' = 'without product: .*saved=1 error=\S'; 'unfinished line can be deleted' = 'delete the unfinished line: rows=2'; 'delete asks first' = 'answer No: rows=2[\s\S]*answer Yes: rows=1'; 'closes with an unfinished line' = 'window closed=True' })
    Expect "Price list form ($c)" $l.UsePrices ([ordered]@{ 'price typed in the local format' = 'type 500[.,]25 Enter: C2=500[.,]25'; 'negative price is refused' = 'type -5: C3=35[.,]5.*box=.*\S{3}'; 'locked cell is refused' = 'locked name: B2=Paper A4.*box=.*\S{3}'; 'unfinished typing is applied' = 'click Apply: applied=1 001=500\.25-20%'; 'discount 999 is refused' = 'typing 999 then Apply: .*D2=20'; 'bad value set by code is refused' = 'pasted -1: applied=2'; 'saved and opened again' = 'open it again: C2=500[.,]25.* D3=10.*protected=True'; 'damaged file changes nothing' = 'damaged file: C2=500[.,]25'; 'print preview opens' = 'print preview: .*PrintPreview'; 'closing asks, then applies' = 'close, Cancel: open=True[\s\S]*close, Yes: open=False applied\+1'; 'closing unchanged does not ask' = 'close unchanged: open=False box=-' })
    Expect "PDF reader form ($c)" $l.UseReader ([ordered]@{ 'pages' = 'next: \[[^\]]*2[^\]]*3[^\]]*\] prev=True next=True'; 'search goes round' = 'paper 2: page=3[\s\S]*paper 3: page=1'; 'copy is identical, file not locked' = 'shown=True[\s\S]*copy same=True'; 'damaged and missing files explained' = 'down, damaged: opened=False \[.{5,}\][^\r\n]*box=-[\s\S]*down, missing: \[.{5,}\]'; 'wrong then right password' = 'wrong then right: opened=True asked=2'; 'three wrong passwords explained' = 'always wrong: opened=False asked=3 \[.{5,}\]'; 'scanned PDF shown, search finds nothing' = 'scanned: opened=True[\s\S]*scanned, find: \[[^\]]*paper'; '500 pages open under 5 s' = 'big: pages=500 under5s=True'; 'last of 500 pages found under 10 s' = 'last page: page=500 under10s=True' })
    foreach ($e in 'UseInvoice', 'UsePrices', 'UseReader') { Check 'Forms' "$e ($c): no exception" ($l[$e] -and $l[$e] -notmatch 'EXCEPTION|THREAD EX|^ERROR') '' }
}
foreach ($f in 'InvoiceForm', 'PriceListForm', 'DocumentsForm') { foreach ($c in 'en-US', 'fr-FR', 'ar-DZ') { $x = "$work\shots\$f.$c.png"; Check 'Scripts' "Show-DxForm draws $f $c" ((Test-Path $x) -and (Get-Item $x).Length -gt 5000) '' } }
Expect 'Scripts' (Out find1) ([ordered]@{ 'Find-DxApi lists an inherited member' = 'FocusedRowHandle : Int32' })
Check 'Scripts' 'Find-DxApi says when a type does not exist' ((Out find2) -match 'NoSuchTypeAtAll' -and (Out find2) -notmatch 'Property ') (Out find2)
Expect 'Scripts' (Out find3) ([ordered]@{ 'Find-DxApi says when the version is absent' = 'not installed' })
Check 'Scripts' 'Get-DxTemplate lists the gallery' (((Out gallery) -split "`n").Count -gt 30) ''
Check 'Scripts' 'Get-DxTemplate extracts a template' (@(Get-ChildItem "$work\tpl" -Recurse -Filter *.cs -ErrorAction SilentlyContinue).Count -gt 0) (Out gallery2)
foreach ($s in 'checker', 'generator') { $x = @((Out $s) -split "`r?`n" | Where-Object { $_ -match '^(PASS|FAIL) ' }); $need = if ($s -eq 'checker') { 13 } else { 5 }; Check $s "all $need tests ran" ($x.Count -eq $need) "only $($x.Count): $([IO.File]::ReadAllText("$work\$s.err"))"; foreach ($l in $x) { $a = $l.Substring(5) -split ' \| ', 2; Check $s $a[0] $l.StartsWith('PASS') $a[1] } }

# ---- 5. the skill's own files
$md = [IO.File]::ReadAllText("$Skill\SKILL.md"); $desc = [regex]::Match($md, '(?m)^description: (.+)$').Groups[1].Value.Trim()
Check 'Package' "description under 1024 characters" ($desc.Length -gt 50 -and $desc.Length -le 1024) "$($desc.Length)"
$named = @([regex]::Matches($md, '(?:references|scripts)[/\\][\w.-]+\.(?:md|ps1)') | ForEach-Object { $_.Value -replace '\\', '/' } | Sort-Object -Unique)
$there = @(Get-ChildItem "$Skill\references", "$Skill\scripts" -File | ForEach-Object { "$($_.Directory.Name)/$($_.Name)" })
$all = (Get-ChildItem $Skill -Recurse -Filter *.md | ForEach-Object { [IO.File]::ReadAllText($_.FullName) }) -join ' '; $lost = @($there | Where-Object { $all -notmatch [regex]::Escape(($_ -replace '.*/', '')) })
Check 'Package' 'every file named in SKILL.md exists' (!($named | Where-Object { $_ -notin $there })) (($named | Where-Object { $_ -notin $there }) -join ', ')
Check 'Package' 'every file is named in SKILL.md or a guide' (!$lost) ($lost -join ', ')
$private = @(Get-ChildItem $repo -Recurse -File -Include *.md, *.ps1, *.cs, *.resx, *.csproj, *.yml | Where-Object { $_.FullName -notmatch '\\(bin|obj|\.git)\\' } | Select-String -Pattern 'C:\\Users\\(?!Public)\w+', '[\w.]+@(gmail|outlook|hotmail|yahoo)\.', 'Ole[D]b', 'Sql[C]onnection' | ForEach-Object { "$($_.Filename):$($_.LineNumber)" })
$pack = "$repo\dist\devexpress-forms.skill"
if ((Test-Path $pack) -and $Skill -eq "$repo\skill\devexpress-forms") {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = [IO.Compression.ZipFile]::OpenRead($pack); $diff = @(); $files = @(Get-ChildItem $Skill -Recurse -File)
    foreach ($f in $files) {
        $e = $zip.GetEntry('devexpress-forms/' + $f.FullName.Substring($Skill.Length + 1).Replace('\', '/'))
        if (!$e) { $diff += $f.Name; continue }
        $m = New-Object IO.MemoryStream; $st = $e.Open(); $st.CopyTo($m); $st.Close()
        if ([Convert]::ToBase64String($m.ToArray()) -ne [Convert]::ToBase64String([IO.File]::ReadAllBytes($f.FullName))) { $diff += $f.Name }
    }
    if ($zip.Entries.Count -ne $files.Count) { $diff += "$($zip.Entries.Count) entries for $($files.Count) files" }
    $zip.Dispose(); Check 'Package' 'dist package matches the skill folder' (!$diff) ($diff -join ', ')
}
Check 'Package' 'no private path, address or database code' (!$private) ($private -join ', ')

$bad = @($results | Where-Object { !$_.Ok }); $time = [int]$clock.Elapsed.TotalSeconds
$results | Group-Object Group | ForEach-Object { '{0,-24} {1,3} of {2}' -f $_.Name, @($_.Group | Where-Object Ok).Count, $_.Count }
foreach ($b in $bad) { $d = $b.Detail -replace '\s+', ' '; "FAIL  $($b.Group): $($b.Name)  $($d.Substring(0, [Math]::Min(300, $d.Length)))" }
"$($results.Count - $bad.Count) of $($results.Count) checks passed, $total guide examples, $time s"
if ($Report) {
    $m = @('# Test results', '', "$(Get-Date -Format yyyy-MM-dd), DevExpress $Version, $([Environment]::OSVersion.VersionString). Written by ``tests\Run-Tests.ps1``.", '', "**$($results.Count - $bad.Count) of $($results.Count) checks passed**, including $total code examples from the guides, in $time s.", '')
    foreach ($g in $results | Group-Object Group) { $m += "## $($g.Name)"; $m += ''; $m += $g.Group | ForEach-Object { "- $(if ($_.Ok) { 'pass' } else { '**FAIL**' }): $($_.Name)" }; $m += '' }
    [IO.File]::WriteAllText((Join-Path (Get-Location) $Report), ($m -join "`r`n"), (New-Object Text.UTF8Encoding $false))
}
if ($Keep -or $bad) { "Kept: $work" } else { Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue }
if ($bad) { exit 1 }
