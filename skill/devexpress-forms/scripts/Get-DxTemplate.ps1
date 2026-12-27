<#
Reads the DevExpress Template Gallery installed on this PC, without opening Visual Studio. Read-only on the installation.
  Get-DxTemplate.ps1                                list of the WinForms templates
  Get-DxTemplate.ps1 'Wizard Form' -Out C:\tmp\tpl  extract the matching C# templates into a new folder
#>
param([string]$Name, [string]$Out, [string]$Version, [string]$Platform = 'WinForms')
$ErrorActionPreference = 'Stop'
if (!$Version) { $Version = Get-ChildItem "${env:ProgramFiles(x86)}", $env:ProgramFiles -Filter 'DevExpress *' -Directory -ErrorAction SilentlyContinue | Where-Object { (Test-Path "$($_.FullName)\Components\Bin\Framework") } | ForEach-Object { $_.Name -replace '^DevExpress ', '' } | Where-Object { $_ -match '^\d+\.\d$' } | Sort-Object { [version]$_ } -Descending | Select-Object -First 1 }
$dll = "${env:ProgramFiles(x86)}\DevExpress $Version\Components\System\Components\DevExpress.Projects.v$Version.Installers.dll"
if (!(Test-Path $dll)) { Write-Output "Template Gallery $Version not found: $dll"; exit 2 }
$s = [Reflection.Assembly]::ReflectionOnlyLoadFrom($dll).GetManifestResourceStream('DevExpress.Projects.Installers.DXTemplateGallery.Templates.templates.auto')
$x = New-Object Xml.XmlDocument; $x.Load($s); $s.Close()
Add-Type -AssemblyName System.IO.Compression
$n = 0
foreach ($c in $x.SelectNodes("/*/Platform[@Name='$Platform']/Category")) {
    foreach ($t in $c.SelectNodes('*/TemplateInfo')) {
        $title = $t.SelectSingleNode('Name').InnerText
        $kind = $t.ParentNode.LocalName
        if ($Name -and $title -ne $Name) { continue }
        $n++
        if (!$Out) { $d = $t.SelectSingleNode('Description'); "{0,-28} {1,-8} {2} -- {3}" -f $c.Name, $kind, $title, $(if ($d) { ($d.InnerText -replace '\s+', ' ') }); continue }
        $data = $t.SelectSingleNode('CsData/Data'); if (!$data) { continue }
        $dir = Join-Path $Out (("{0} {1} {2} {3}" -f $c.Name, $kind, $title, $n) -replace '[^\w .-]', '_')
        if (Test-Path $dir) { Write-Output "Already there, not overwritten: $dir"; continue }
        [void](New-Item -ItemType Directory $dir)
        $root = [IO.Path]::GetFullPath($dir) + '\'
        $z = New-Object IO.Compression.ZipArchive((New-Object IO.MemoryStream(, [Convert]::FromBase64String($data.InnerText))))
        foreach ($e in $z.Entries) {
            if (!$e.Name) { continue }
            $f = [IO.Path]::GetFullPath((Join-Path $dir $e.FullName)); if (!$f.StartsWith($root)) { continue }
            [void](New-Item -ItemType Directory -Force (Split-Path $f)); $i = $e.Open(); $o = [IO.File]::Create($f); $i.CopyTo($o); $o.Close(); $i.Close()
        }
        Write-Output "$dir ($($z.Entries.Count) files)"
    }
}
if (!$n) { Write-Output "No template named '$Name'. Run without arguments for the list."; exit 1 }
