<# Breaks a correct form in one way at a time and verifies that Test-DxForm.ps1 notices. Run by Run-Tests.ps1. #>
param([string]$Skill, [string]$Project, [string]$Work)
$check = "$Skill\scripts\Test-DxForm.ps1"
New-Item -ItemType Directory $Work -Force | Out-Null
function Try-Break($name, $file, $from, $to, $expect) {
    Get-ChildItem $Project -File | Where-Object { $_.Name -match '\.(cs|resx|csproj)$' } | Copy-Item -Destination $Work -Force
    if ($file) {
        $t = [IO.File]::ReadAllText("$Work\$file"); $u = ([regex]$from).Replace($t, $to, 1)
        if ($u -eq $t) { Write-Output "FAIL $name | the test changed nothing"; return }
        [IO.File]::WriteAllText("$Work\$file", $u, (New-Object Text.UTF8Encoding $true))
    }
    $o = (& $check -Project "$Work\Demo.csproj" -Form InvoiceForm) -join ' / '
    Write-Output "$(if ($o -match $expect) { 'PASS' } else { 'FAIL' }) $name | $o"
}
$init = '(?=            this\.SuspendLayout\(\);)'
Try-Break 'correct form is accepted' $null $null $null '^OK\s+InvoiceForm$'
Try-Break 'form missing from the project' 'Demo.csproj' '\s*<Compile Include="InvoiceForm\.cs">.*?</Compile>' '' 'ERROR.*not registered'
Try-Break 'translation missing from the project' 'Demo.csproj' '\s*<EmbeddedResource Include="InvoiceForm\.fr\.resx">.*?</EmbeddedResource>' '' 'ERROR.*fr\.resx.*not registered'
Try-Break 'lambda in InitializeComponent' 'InvoiceForm.Designer.cs' $init "            this.btnSave.Click += (s, e) => Close();`r`n" 'ERROR.*=>'
Try-Break 'condition in InitializeComponent' 'InvoiceForm.Designer.cs' $init "            if (true) { }`r`n" 'ERROR.*if'
Try-Break 'EndInit forgotten' 'InvoiceForm.Designer.cs' '\s*\(\(System\.ComponentModel\.ISupportInitialize\)\(this\.gridView1\)\)\.EndInit\(\);' '' 'ERROR.*gridView1'
Try-Break 'control not declared' 'InvoiceForm.Designer.cs' '\s*private DevExpress\.XtraEditors\.SimpleButton btnSave;' '' 'ERROR.*btnSave is created but not declared'
Try-Break 'event handler missing' 'InvoiceForm.cs' 'btnSave_Click\(' 'btnSaved_Click(' 'ERROR.*btnSave_Click'
Try-Break 'control outside the layout' 'InvoiceForm.Designer.cs' 'this\.\w+\.Control = this\.btnSave;' '' 'ERROR.*btnSave.*without a LayoutControlItem'
Try-Break 'designer switched off' 'InvoiceForm.cs' '(?=\s*public partial class)' "`r`n    [System.ComponentModel.DesignerCategory(`"Code`")]" 'ERROR.*DesignerCategory'
Try-Break 'invalid resource file' 'InvoiceForm.fr.resx' '</root>' '' 'ERROR.*invalid XML'
Try-Break 'text not translated' 'InvoiceForm.fr.resx' '(?s)\s*<data name="btnSave\.Text".*?</data>' '' 'WARN.*btnSave\.Text'
Try-Break 'standard message box' 'InvoiceForm.cs' 'XtraMessageBox\.Show' 'MessageBox.Show' 'WARN.*MessageBox'
