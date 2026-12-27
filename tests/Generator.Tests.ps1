<# Uses the skill in a brand-new project, in a folder with a space and an accent. Run by Run-Tests.ps1. #>
param([string]$Skill, [string]$Project, [string]$Work, [string]$MSBuild)
function Say($ok, $name, $detail) { Write-Output "$(if ($ok) { 'PASS' } else { 'FAIL' }) $name | $(("$detail" -replace '\s+', ' '))" }
$dir = "$Work\Mon dossier " + [char]233; New-Item -ItemType Directory $dir -Force | Out-Null
$x = [IO.File]::ReadAllText("$Project\Demo.csproj") -replace '(?m)^\s*<(Compile|EmbeddedResource|Content) Include=.*\r?\n', '' -replace '(<ItemGroup>)(\s*</ItemGroup>)', "`$1`r`n    <Compile Include=`"Program.cs`" />`$2"
[IO.File]::WriteAllText("$dir\Demo.csproj", $x, (New-Object Text.UTF8Encoding $true))
[IO.File]::WriteAllText("$dir\Program.cs", 'static class Program { [System.STAThread] static void Main() { System.Windows.Forms.Application.Run(new Demo.OrdersForm()); } }')
$new = "$Skill\scripts\New-DxForm.ps1"
$o = & $new -Project "$dir\Demo.csproj" -Name OrdersForm -Title 'Orders' -Cultures fr, ar, de
Say ((Test-Path "$dir\OrdersForm.Designer.cs") -and (Test-Path "$dir\OrdersForm.de.resx")) 'New-DxForm creates the form and its languages' ($o -join ' ')
$b = & $MSBuild "$dir\Demo.csproj" -nologo -v:q
Say ($LASTEXITCODE -eq 0) 'the new form compiles' ($b -join ' ')
$c = & "$Skill\scripts\Test-DxForm.ps1" -Project "$dir\Demo.csproj"
Say ($c -match '^OK\s+OrdersForm' -and !($c -match '^ERROR')) 'the new form passes the checker' ($c -join ' ')
$s = powershell -NoProfile -ExecutionPolicy Bypass -File "$Skill\scripts\Show-DxForm.ps1" -Exe "$dir\bin\Demo.exe" -Form OrdersForm -Out "$dir\shots" -Culture en-US,ar-DZ
Say (@(Get-ChildItem "$dir\shots" -Filter *.png -ErrorAction SilentlyContinue).Count -eq 2) 'the new form is drawn, English and Arabic' ($s -join ' ')
$before = (Get-FileHash "$dir\OrdersForm.cs").Hash; $h = (Get-FileHash "$dir\Demo.csproj").Hash
try { $o = & $new -Project "$dir\Demo.csproj" -Name OrdersForm -Title 'Again' } catch { $o = $_ }
Say ($before -eq (Get-FileHash "$dir\OrdersForm.cs").Hash -and $h -eq (Get-FileHash "$dir\Demo.csproj").Hash) 'an existing form is never overwritten' $o
