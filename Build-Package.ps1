<# Packs skill\devexpress-forms into dist\devexpress-forms.skill, the file to attach to a release. #>
$ErrorActionPreference = 'Stop'
$skill = "$PSScriptRoot\skill\devexpress-forms"; $out = "$PSScriptRoot\dist\devexpress-forms.skill"
New-Item -ItemType Directory "$PSScriptRoot\dist" -Force | Out-Null
Add-Type -AssemblyName System.IO.Compression
$file = [IO.File]::Create($out); $zip = New-Object IO.Compression.ZipArchive($file, [IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($f in Get-ChildItem $skill -Recurse -File | Sort-Object FullName) {
        $entry = $zip.CreateEntry('devexpress-forms/' + $f.FullName.Substring($skill.Length + 1).Replace('\', '/'))      # forward slashes: other systems need them
        $to = $entry.Open(); $bytes = [IO.File]::ReadAllBytes($f.FullName); $to.Write($bytes, 0, $bytes.Length); $to.Close()
    }
} finally { $zip.Dispose(); $file.Dispose() }
Write-Output "$out  $((Get-Item $out).Length) bytes"
