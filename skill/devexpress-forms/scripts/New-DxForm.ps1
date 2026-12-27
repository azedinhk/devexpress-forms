<#
Creates a browse screen (filters, read-only grid, Refresh / Excel / Print) from assets\FormTemplate and registers it in an old-style .csproj.
The form has no data access: it raises DataRequested and shows its DataSource. Never overwrites an existing form.
  New-DxForm.ps1 -Project C:\app\app.csproj -Name OrdersForm -Title 'Orders'
  New-DxForm.ps1 -Project C:\app\app.csproj -Name OrdersForm -Title 'Commandes' -Neutral fr -Cultures ar-DZ
-Neutral   language of the main .resx: en or fr
-Cultures  extra languages, one .resx each. en, fr and ar come translated; any other starts in English, to translate.
The .csproj is copied to <name>.csproj.bak first.
#>
param([Parameter(Mandatory)][string]$Project, [Parameter(Mandatory)][ValidatePattern('^[A-Za-z_]\w*$')][string]$Name,
    [Parameter(Mandatory)][string]$Title, [ValidateSet('en', 'fr')][string]$Neutral = 'en', [string[]]$Cultures = @())
$ErrorActionPreference = 'Stop'
$Cultures = @($Cultures | ForEach-Object { $_ -split ',' } | Where-Object { $_ } | ForEach-Object { [Globalization.CultureInfo]::GetCultureInfo($_.Trim()).Name })
$Project = (Resolve-Path $Project).Path; $dir = Split-Path $Project; $src = Join-Path (Split-Path $PSScriptRoot) 'assets\FormTemplate'
$bytes = [IO.File]::ReadAllBytes($Project); $bom = $bytes[0] -eq 0xEF; $text = [IO.File]::ReadAllText($Project); [xml]$x = $text
if ($x.DocumentElement.Sdk) { Write-Output 'ERROR SDK-style project: it includes files by itself. Copy assets\FormTemplate by hand.'; exit 1 }
$ns = $x.SelectSingleNode("//*[local-name()='RootNamespace']").InnerText
$parts = @('.cs', '.Designer.cs', '.resx') + @($Cultures | ForEach-Object { ".$_.resx" })
foreach ($p in $parts) { if ((Test-Path "$dir\$Name$p") -or $text.Contains("""$Name$p""")) { Write-Output "ERROR $Name$p already exists, nothing written"; exit 1 } }
$at = [regex]::Match($text, '(?m)^[ \t]*<Compile Include='); if (!$at.Success) { Write-Output 'ERROR no <Compile Include=...> found in the .csproj'; exit 1 }
$utf8 = New-Object Text.UTF8Encoding $true; $safe = [Security.SecurityElement]::Escape($Title)
function Put($from, $to) { [IO.File]::WriteAllText("$dir\$Name$to", [IO.File]::ReadAllText("$src\FormTemplate$from").Replace('FormTemplate', $Name).Replace('__NAMESPACE__', $ns).Replace('__TITLE__', $safe), $utf8) }
Put '.cs' '.cs'; Put '.Designer.cs' '.Designer.cs'; Put '.resx' '.resx'
if ($Neutral -eq 'fr') {
    $n = New-Object Xml.XmlDocument; $n.PreserveWhitespace = $true; $n.Load("$dir\$Name.resx"); $f = New-Object Xml.XmlDocument; $f.Load("$src\FormTemplate.fr.resx")
    foreach ($d in $f.root.data) { if ($d.name -ne '$this.Text') { $n.SelectSingleNode("/root/data[@name='$($d.name)']/value").InnerText = $d.value } }
    $n.Save("$dir\$Name.resx")
}
$todo = @()
foreach ($c in $Cultures) {
    $two = $c.Split('-')[0]
    if ($two -in 'fr', 'ar') { Put ".$two.resx" ".$c.resx" } else { if ($two -ne 'en') { $todo += $c }
        $n = New-Object Xml.XmlDocument; $n.Load("$src\FormTemplate.fr.resx"); $e = New-Object Xml.XmlDocument; $e.Load("$src\FormTemplate.resx")
        foreach ($d in $n.root.data) { $d.value = if ($d.name -eq '$this.Text') { $Title } else { $e.SelectSingleNode("/root/data[@name='$($d.name)']/value").InnerText } }
        if ([Globalization.CultureInfo]::GetCultureInfo($c).TextInfo.IsRightToLeft) { $a = New-Object Xml.XmlDocument; $a.Load("$src\FormTemplate.ar.resx"); foreach ($k in $a.SelectNodes("/root/assembly|/root/data[starts-with(@name,'`$this.RightToLeft')]")) { [void]$n.root.AppendChild($n.ImportNode($k, $true)) } }
        $n.Save("$dir\$Name.$c.resx") }
}
$dep = "`r`n      <DependentUpon>$Name.cs</DependentUpon>`r`n"
$add = "    <Compile Include=""$Name.cs"">`r`n      <SubType>Form</SubType>`r`n    </Compile>`r`n    <Compile Include=""$Name.Designer.cs"">$dep    </Compile>`r`n"
foreach ($p in $parts | Where-Object { $_ -like '*.resx' }) { $add += "    <EmbeddedResource Include=""$Name$p"">$dep    </EmbeddedResource>`r`n" }
[IO.File]::WriteAllBytes("$Project.bak", $bytes)
[IO.File]::WriteAllText($Project, $text.Insert($at.Index, $add), (New-Object Text.UTF8Encoding $bom))
Write-Output "Created and registered: $(($parts | ForEach-Object { "$Name$_" }) -join ', ')"
if ($Cultures) { Write-Output "Translate the title (`$this.Text) in: $($Cultures -join ', ')" }
if ($todo) { Write-Output "Still in English, translate every text: $($todo -join ', ')" }
