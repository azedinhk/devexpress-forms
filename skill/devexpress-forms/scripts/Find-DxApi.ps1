<#
Looks up the DevExpress API that is really installed on this PC. Read-only.
  Find-DxApi.ps1 GridView                       members of a type, with descriptions
  Find-DxApi.ps1 GridView 'Row.*Changed'        only members matching a regex (inherited ones included)
  Find-DxApi.ps1 -Search 'CheckBoxSelector'     which types have a member like this
  -Version 23.2 (default: newest installed)   -Kind Property|Event|Method|Field
#>
param([string]$Type, [string]$Member = '.', [string]$Search, [string]$Version, [string]$Kind = '', [int]$Max = 120)
$ErrorActionPreference = 'Stop'
if (!$Version) { $Version = Get-ChildItem "${env:ProgramFiles(x86)}", $env:ProgramFiles -Filter 'DevExpress *' -Directory -ErrorAction SilentlyContinue | Where-Object { (Test-Path "$($_.FullName)\Components\Bin\Framework") } | ForEach-Object { $_.Name -replace '^DevExpress ', '' } | Where-Object { $_ -match '^\d+\.\d$' } | Sort-Object { [version]$_ } -Descending | Select-Object -First 1 }
$bin = @("${env:ProgramFiles(x86)}\DevExpress $Version\Components\Bin\Framework", "$env:ProgramFiles\DevExpress $Version\Components\Bin\Framework") | Where-Object { Test-Path $_ } | Select-Object -First 1
if (!$bin) { Write-Output "DevExpress $Version is not installed here. Use the online docs, and match their version to the .csproj."; exit 2 }
$skip = '\.(Web|Xpf|ExpressApp|Mvc|AspNetCore|Blazor)|\.Xpf|ExpressApp|\.Web'
$files = Get-ChildItem $bin -Filter 'DevExpress.*.xml' | Where-Object { $_.Name -notmatch $skip }

function Clean([string]$s) {
    $s = $s -replace '<see cref="[A-Z]:[^"]*?([^."(]+)(\([^"]*)?"\s*/>', '$1' -replace '<[^>]+>', ' ' -replace '\s+', ' '
    $s = [Net.WebUtility]::HtmlDecode($s).Trim()
    if ($s.Length -gt 200) { $s.Substring(0, 200) + '...' } else { $s }
}

if ($Search) {
    $rx = [regex]"<member name=""([PEFMT]):([^""]*(?:$Search)[^""]*)"">\s*<summary>(.*?)</summary>"
    $hits = foreach ($f in $files) { foreach ($m in $rx.Matches(([IO.File]::ReadAllText($f.FullName) -replace '\r?\n', ' '))) { "$($m.Groups[1].Value) $($m.Groups[2].Value) :: $(Clean $m.Groups[3].Value)" } }
    if (!$hits) { Write-Output "No documented member matches '$Search' in $Version."; exit 1 }
    $hits | Select-Object -First $Max; if (@($hits).Count -gt $Max) { "... $(@($hits).Count) in total, narrow the search" }
    exit 0
}
if (!$Type) { Get-Help $PSCommandPath; exit 2 }

# Main assemblies first: enough for almost every WinForms question, and quick
$main = 'Data', 'Data.Desktop', 'Utils', 'XtraEditors', 'XtraGrid', 'XtraLayout', 'XtraBars', 'Printing', 'XtraPrinting', 'XtraReports', 'XtraTreeList', 'XtraCharts', 'XtraNavBar', 'XtraPivotGrid', 'PivotGrid', 'XtraVerticalGrid', 'XtraScheduler', 'XtraDialogs', 'XtraWizard', 'BonusSkins'
$dlls = Get-ChildItem $bin -Filter "DevExpress.*.v$Version*.dll" | Where-Object { $_.Name -notmatch $skip -and $_.Name -notmatch '\.Wpf\.' }
function Resolve-DxType($list) {
    foreach ($f in $list) {
        try { $all = [Reflection.Assembly]::LoadFrom($f.FullName).GetExportedTypes() } catch { continue }
        foreach ($t in $all) { if ($t.FullName -eq $Type -or $t.Name -eq $Type) { $t } }
    }
}
$isMain = { ($_.Name -replace '^DevExpress\.' -replace '\.v\d+\.\d.*$') -in $main }
$types = @(Resolve-DxType ($dlls | Where-Object $isMain) | Sort-Object FullName -Unique)
if (!$types) { $types = @(Resolve-DxType ($dlls | Where-Object { !(& $isMain) }) | Sort-Object FullName -Unique) }
if (!$types) { Write-Output "Type '$Type' does not exist in $Version. Try: -Search '$Type'"; exit 1 }

$docs = @{}
foreach ($t in $types) {
    Write-Output "== $($t.FullName)  [$($t.Assembly.GetName().Name)]  base: $($t.BaseType)"
    if ($t.IsEnum) { Write-Output ('   ' + ([Enum]::GetNames($t) -join ', ')); continue }
    $seen = @{}; $rows = @()
    foreach ($m in $t.GetMembers('Public,Instance,Static')) {
        if ($m.MemberType -eq 'Constructor' -or ($m.MemberType -eq 'Method' -and $m.IsSpecialName)) { continue }
        if ($m.Name -notmatch $Member -or ($Kind -and "$($m.MemberType)" -ne $Kind) -or $seen["$($m.MemberType)$($m.Name)"]) { continue }
        if ($m.DeclaringType.FullName -notlike 'DevExpress*' -and $Member -eq '.') { continue }
        $seen["$($m.MemberType)$($m.Name)"] = 1; $rows += $m
    }
    if (!$rows) { Write-Output "   no public member matches '$Member' in $Version"; continue }
    foreach ($m in ($rows | Sort-Object MemberType, Name | Select-Object -First $Max)) {
        $as = $m.DeclaringType.Assembly.GetName().Name
        if (!$docs.ContainsKey($as)) { $docs[$as] = if (Test-Path "$bin\$as.xml") { [IO.File]::ReadAllText("$bin\$as.xml") } else { '' } }
        $rt = switch ($m.MemberType) { 'Property' { $m.PropertyType.Name } 'Field' { $m.FieldType.Name } 'Event' { $m.EventHandlerType.Name } 'Method' { "$($m.ReturnType.Name) (" + (($m.GetParameters() | ForEach-Object { $_.ParameterType.Name }) -join ', ') + ')' } default { '' } }
        $key = '<member name="' + "$($m.MemberType)".Substring(0, 1) + ':' + $m.DeclaringType.FullName + '.' + $m.Name
        $i = $docs[$as].IndexOf($key); $d = ''
        if ($i -ge 0) { $b = $docs[$as].IndexOf('<summary>', $i); $e = $docs[$as].IndexOf('</summary>', $i); if ($b -gt 0 -and $e -gt $b) { $d = Clean $docs[$as].Substring($b, $e - $b) } }
        $old = $m.GetCustomAttributes([ObsoleteAttribute], $true) | Select-Object -First 1
        Write-Output "   $($m.MemberType) $($m.Name) : $rt$(if ($old) { "  OBSOLETE $($old.Message)" })$(if ($d) { "  -- $d" })"
    }
    if ($rows.Count -gt $Max) { Write-Output "   ... $($rows.Count) members, narrow with a regex" }
}
