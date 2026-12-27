<#
Draws a compiled form or report to PNG files, one per language, so you can look at it without opening the designer.
Form: runs the constructor only. It is never shown and the program's configuration is not read, so no data is loaded and grids are empty.
Report (rptX): filled with sample rows; also lists the fields it reads, to compare with the data source.
  Show-DxForm.ps1 -Exe C:\app\bin\Release\app.exe -Form OrdersForm -Out C:\tmp\shots -Culture fr-FR,ar-DZ
  Show-DxForm.ps1 -Exe C:\app\bin\Release\app.exe -Form InvoiceReport -Out C:\tmp\shots [-Repx C:\app\Invoice.repx]
The exe's folder must hold its DLLs. x86 programs need the 32-bit PowerShell; the script switches by itself.
#>
param([Parameter(Mandatory)][string]$Exe, [Parameter(Mandatory)][string]$Form, [Parameter(Mandatory)][string]$Out,
    [string[]]$Culture = @('en-US'), [int]$Width, [int]$Height, [string]$Skin, [string]$Repx, [int]$Rows = 5)
$ErrorActionPreference = 'Stop'
$Exe = (Resolve-Path $Exe).Path
$ps32 = "$env:WINDIR\SysWOW64\WindowsPowerShell\v1.0\powershell.exe"
$one = $Culture[0] -split ','; if ($one.Count -gt 1) { $Culture = $one }
$kind = [Reflection.AssemblyName]::GetAssemblyName($Exe).ProcessorArchitecture
# One process per language: resources and DevExpress defaults are cached for the life of a process
if ($Culture.Count -gt 1 -or ($kind -eq 'X86' -and [Environment]::Is64BitProcess)) {
    $host2 = if ($kind -eq 'X86') { $ps32 } else { "$PSHOME\powershell.exe" }; $bad = 0
    foreach ($c in $Culture) {
        $a = @('-NoProfile', '-STA', '-ExecutionPolicy', 'Bypass', '-File', $PSCommandPath, '-Exe', $Exe, '-Form', $Form, '-Out', $Out, '-Culture', $c)
        if ($Width) { $a += '-Width', $Width }; if ($Height) { $a += '-Height', $Height }; if ($Skin) { $a += '-Skin', $Skin }; if ($Repx) { $a += '-Repx', $Repx }; $a += '-Rows', $Rows
        & $host2 @a; if ($LASTEXITCODE) { $bad = 1 }
    }
    exit $bad
}
try {
    [void](New-Item -ItemType Directory -Force $Out); $Out = (Resolve-Path $Out).Path
    Add-Type -AssemblyName System.Windows.Forms, System.Drawing
    $ci = [Globalization.CultureInfo]::new($Culture[0])
    $asm = [Reflection.Assembly]::LoadFrom($Exe)
    $t = $asm.GetTypes() | Where-Object { $_.Name -eq $Form -or $_.FullName -eq $Form } | Select-Object -First 1
    if (!$t) { Write-Output "ERROR form or report $Form not found in $Exe"; exit 1 }
    [Threading.Thread]::CurrentThread.CurrentCulture = $ci; [Threading.Thread]::CurrentThread.CurrentUICulture = $ci
    if ($Skin) { $u = [Reflection.Assembly]::LoadFrom((Get-ChildItem (Split-Path $Exe) -Filter 'DevExpress.Utils.v*.dll' | Where-Object Name -match 'Utils\.v[\d.]+\.dll$' | Select-Object -First 1).FullName); $u.GetType('DevExpress.LookAndFeel.UserLookAndFeel')::Default.SkinName = $Skin }
    $ctor = $t.GetConstructors() | Sort-Object { $_.GetParameters().Count } | Select-Object -First 1
    $values = @(foreach ($p in $ctor.GetParameters()) { if ($p.HasDefaultValue) { $p.DefaultValue } elseif ($p.ParameterType.IsValueType) { [Activator]::CreateInstance($p.ParameterType) } else { $null } })
    $f = $ctor.Invoke([object[]]$values)
    if ($f.GetType().GetMethod('CreateDocument', [Type[]]@())) {
        if ($Repx) { $f.LoadLayoutFromXml((Resolve-Path $Repx).Path) }
        $script:names = @{}; $calc = @($f.CalculatedFields | ForEach-Object Name)
        function Read-Fields($c) {
            foreach ($b in @($c.ExpressionBindings)) { foreach ($m in [regex]::Matches("$($b.Expression)", '\[([^\[\]]+)\]')) { $script:names[($m.Groups[1].Value -replace '^.*\.', '')] = 1 } }
            foreach ($b in @($c.DataBindings)) { if ($b.DataMember) { $script:names[($b.DataMember -replace '^.*\.', '')] = 1 } }
            foreach ($g in @($c.GroupFields)) { if ($g.FieldName) { $script:names[$g.FieldName] = 1 } }
            $kids = $c.Controls; if ($null -ne $kids) { for ($n = 0; $n -lt $kids.Count; $n++) { Read-Fields $kids[$n] } }
        }
        Read-Fields $f
        foreach ($x in @($f.CalculatedFields)) { foreach ($m in [regex]::Matches("$($x.Expression)", '\[([^\[\]]+)\]')) { $script:names[$m.Groups[1].Value] = 1 } }
        $fields = @($script:names.Keys | Where-Object { $_ -notin $calc -and $_ -notmatch '^(\^|Parameters|DataSource)' -and $_ } | Sort-Object)
        $table = [Data.DataTable]::new('Donnees')
        foreach ($n in $fields) { [void]$table.Columns.Add($n, $(if ($n -match 'date|^dat') { [datetime] } elseif ($n -match 'price|amount|total|prix|montant|valeur') { [decimal] } elseif ($n -match 'qty|quantity|qte|quantite|stock') { [double] } else { [string] })) }
        for ($i = 1; $i -le $Rows; $i++) { $r = $table.NewRow(); foreach ($c in $table.Columns) { $r[$c] = switch ($c.DataType.Name) { DateTime { [datetime]::new(2026, 1, $i) } Decimal { [decimal](1234.5 * $i) } Double { 1.25 * $i } default { if ($c.ColumnName -match '^code') { "00000$i" } else { "$($c.ColumnName) $i" } } } }; $table.Rows.Add($r) }
        $f.DataMember = ''; $f.DataSource = $table; $f.RequestParameters = $false; $f.CreateDocument()
        $png = Join-Path $Out "$Form.$($Culture[0]).png"; $tmp = "$png.tmp"
        $o = New-Object ($f.ExportOptions.Image.GetType().FullName); $o.Resolution = 110; $o.ExportMode = 'SingleFilePageByPage'; $o.PageRange = '1'
        $f.ExportToImage($tmp, $o); $i1 = [Drawing.Image]::FromFile($tmp); $bmp = [Drawing.Bitmap]::new($i1.Width, $i1.Height)
        $gr = [Drawing.Graphics]::FromImage($bmp); $gr.Clear([Drawing.Color]::White); $gr.DrawImage($i1, 0, 0, $i1.Width, $i1.Height); $gr.Dispose(); $i1.Dispose(); $bmp.Save($png, [Drawing.Imaging.ImageFormat]::Png); [IO.File]::Delete($tmp)
        Write-Output "$png  pages=$($f.Pages.Count)  RightToLeft=$($f.RightToLeft) Layout=$($f.RightToLeftLayout)"
        Write-Output "   fields read: $($fields -join ', ')"
        [Environment]::Exit(0)
    }
    if ($Width -or $Height) { $f.ClientSize = [Drawing.Size]::new($(if ($Width) { $Width } else { $f.ClientSize.Width }), $(if ($Height) { $Height } else { $f.ClientSize.Height })) }
    function Make-Handles($c) { [void]$c.Handle; foreach ($k in $c.Controls) { Make-Handles $k } }
    Make-Handles $f; $f.PerformLayout(); [Windows.Forms.Application]::DoEvents()
    $bmp = [Drawing.Bitmap]::new($f.Width, $f.Height)
    $f.DrawToBitmap($bmp, [Drawing.Rectangle]::new(0, 0, $f.Width, $f.Height))
    $png = Join-Path $Out "$Form.$($Culture[0]).png"; $bmp.Save($png, [Drawing.Imaging.ImageFormat]::Png)
    Write-Output "$png  $($f.Width)x$($f.Height)  RightToLeft=$($f.RightToLeft) Layout=$($f.RightToLeftLayout)"
    [Environment]::Exit(0)
} catch { $e = $_.Exception; while ($e.InnerException) { $e = $e.InnerException }; Write-Output "ERROR $Form ($($Culture[0])): $($e.GetType().Name) $($e.Message)"; exit 1 }
