<#
Checks DevExpress forms for the mistakes that compile but break the designer or the screen. Read-only.
  Test-DxForm.ps1 -Project C:\app\app.csproj -Form OrdersForm
  Test-DxForm.ps1 -Project C:\app\app.csproj            every form
ERROR = fix it. WARN = look at it: old forms carry some on purpose, new code should not add any.
Exit code: 1 when there is an ERROR.
#>
param([Parameter(Mandatory)][string]$Project, [string[]]$Form)
$ErrorActionPreference = 'Stop'
$Project = (Resolve-Path $Project).Path; $dir = Split-Path $Project
[xml]$proj = [IO.File]::ReadAllText($Project)
$items = @{}; foreach ($n in $proj.SelectNodes("//*[local-name()='Compile' or local-name()='EmbeddedResource']")) { $items[[uri]::UnescapeDataString($n.Include)] = $n }
$sdk = [bool]$proj.DocumentElement.Sdk
if (!$Form) {
    $all = @($items.Keys | Where-Object { $_ -like '*.Designer.cs' -and $_ -notlike '*`**' }) + @(Get-ChildItem $dir -Filter *.Designer.cs | ForEach-Object Name) | Sort-Object -Unique
    $Form = @($all | Where-Object { $_ -notmatch 'DataSet' -and (Test-Path -LiteralPath "$dir\$_") -and [IO.File]::ReadAllText("$dir\$_") -match 'InitializeComponent' -and [IO.File]::ReadAllText("$dir\$_") -notmatch 'XtraReports\.UI\.(Detail|TopMargin)Band' } | ForEach-Object { $_ -replace '\.Designer\.cs$', '' })
    if (!$Form) { Write-Output "NOTHING CHECKED: no form with a Designer.cs found on disk for $Project"; exit 2 }
}
$script:errors = 0
function Say($lvl, $f, $msg) { if ($lvl -eq 'ERROR') { $script:errors++ }; Write-Output ("{0,-5} {1}: {2}" -f $lvl, $f, $msg) }
function Uniq($t, $p) { @([regex]::Matches($t, $p) | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique) }

foreach ($f in $Form) {
    $before = $script:errors
    $cs = "$dir\$f.cs"; $de = "$dir\$f.Designer.cs"
    if (!(Test-Path $cs) -or !(Test-Path $de)) { Say ERROR $f 'needs both .cs and .Designer.cs, otherwise the designer cannot open it'; continue }
    $code = [IO.File]::ReadAllText($cs); $des = [IO.File]::ReadAllText($de)
    $plain = $code -replace '(?s)/\*.*?\*/', '' -replace '(?m)^\s*//.*$', ''
    $sub = Split-Path $f; $leaf = Split-Path $f -Leaf
    $res = @(Get-ChildItem (Join-Path $dir $sub) -Filter "$leaf*.resx" | Where-Object { $_.Name -match "^$([regex]::Escape($leaf))(\.[A-Za-z]{2}(-[A-Za-z]+)?)?\.resx$" })

    if (!$sdk -and !$items.ContainsKey("$f.cs")) { Say ERROR "$f.cs" 'not registered in the .csproj: the build ignores this form (new form: register it; old one: dead file)'; continue }

    # 1. files and registration
    foreach ($n in @("$f.cs", "$f.Designer.cs") + @($res | ForEach-Object { if ($sub) { "$sub\$($_.Name)" } else { $_.Name } })) {
        if (!$sdk -and !$items.ContainsKey($n)) { Say ERROR $n 'not registered in the .csproj' }
        elseif (!$sdk -and $n -ne "$f.cs") { $d = $items[$n].SelectSingleNode("*[local-name()='DependentUpon']"); if (!$d) { Say WARN $n "no <DependentUpon>$f.cs</DependentUpon>" } }
        $b = [IO.File]::ReadAllBytes("$dir\$n")
        if ($n -like '*.cs' -and ($b | Where-Object { $_ -gt 127 } | Select-Object -First 1) -and !($b[0] -eq 0xEF -and $b[1] -eq 0xBB)) { Say WARN $n 'accents or Arabic without a UTF-8 BOM: the text may be corrupted' }
    }
    if (!$sdk -and $items.ContainsKey("$f.cs")) { $st = $items["$f.cs"].SelectSingleNode("*[local-name()='SubType']"); if (!$st -or $st.InnerText -notin 'Form', 'UserControl', 'Component') { Say WARN "$f.cs" 'no <SubType>Form</SubType>: Visual Studio opens the code instead of the designer' } }

    # 2. resources
    $keys = @{}
    foreach ($r in $res) { try { [xml]$x = [IO.File]::ReadAllText($r.FullName); $h = @{}; foreach ($d in $x.root.data) { if ($h.ContainsKey($d.name)) { Say ERROR $r.Name "duplicate key $($d.name)" }; $h[$d.name] = "$($d.value)" }; $keys[$r.Name] = $h } catch { Say ERROR $r.Name "invalid XML: $($_.Exception.Message)" } }
    $localized = $des -match 'resources\.ApplyResources\(this, "\$this"\)'
    if ($localized) {
        if (!$keys["$leaf.resx"]) { Say ERROR $f 'ApplyResources is used but the neutral .resx is missing' }
        else {
            $text = '\.(Text|Caption|NullText|ToolTip|HeaderText)$'
            foreach ($r in $res | Where-Object { $_.Name -ne "$leaf.resx" -and $keys[$_.Name] }) {
                $miss = @($keys["$leaf.resx"].Keys | Where-Object { $_ -match $text -and $_ -notmatch '^>>' -and $keys["$leaf.resx"][$_] -match '\p{L}{2}' -and $keys["$leaf.resx"][$_] -cnotmatch '^(layoutControl|dataLayoutControl|simpleButton|gridView|barManager|bar|Root)\w*$' -and !$keys[$r.Name].ContainsKey($_) } | Sort-Object)
                if ($miss) { Say WARN $r.Name "$($miss.Count) text(s) not translated: $(($miss | Select-Object -First 6) -join ', ')" }
            }
        }
        $hard = Uniq $des '(?m)\b(this\.(?:\w+\.)*(?:Text|Caption)) = "[^"]*\p{L}{2}'
        if ($hard) { Say WARN "$f.Designer.cs" "text written in code, so never translated: $($hard -join ', ')" }
    } elseif ($res.Count -gt 1) { Say WARN $f 'has a culture .resx but the form is not Localizable' }

    # 3. InitializeComponent: the designer only understands simple statements
    $i = $des.IndexOf('void InitializeComponent'); $body = if ($i -ge 0) { $e = $des.IndexOf('#endregion', $i); if ($e -lt 0) { $e = $des.Length }; $des.Substring($i, $e - $i) } else { '' }
    if (!$body) { Say ERROR $de 'no InitializeComponent' }
    $flat = $body -replace '"(\\.|[^"\\])*"', '""' -replace '(?m)//.*$', ''
    foreach ($k in '=>', '\bif\s*\(', '\bfor(each)?\s*\(', '\bwhile\s*\(', '\bvar\s', '\bdelegate\b', '\?\?|\?\.', '\btry\b', '\$"') { if ($flat -match $k) { Say ERROR "$f.Designer.cs" "InitializeComponent contains '$($Matches[0].Trim())': the designer cannot load it" } }
    $b = Uniq $flat 'ISupportInitialize\)\(this\.([\w.]+)\)\)\.BeginInit'; $n = Uniq $flat 'ISupportInitialize\)\(this\.([\w.]+)\)\)\.EndInit'
    if ($b -or $n) { foreach ($d in (Compare-Object @($b) @($n) -ErrorAction SilentlyContinue)) { Say ERROR "$f.Designer.cs" "BeginInit/EndInit do not match for $($d.InputObject)" } }
    $made = Uniq $flat 'this\.(\w+) = new '; $decl = Uniq $des '(?m)^\s*(?:private|internal|public|protected)\s+[\w.<>\[\]]+\s+(\w+);'
    foreach ($m in $made) { if ($m -cnotin $decl -and $m -cne 'components' -and $m -cnotin 'ClientSize', 'AutoScaleDimensions', 'Margin', 'Padding', 'MinimumSize', 'MaximumSize', 'Font', 'Location', 'Size') { Say ERROR "$f.Designer.cs" "$m is created but not declared" } }
    foreach ($h in Uniq $flat '\+= new [\w.<>]+\(this\.(\w+)\)') { if ("$plain $des" -notmatch "\b$h\s*\([^)]*\)\s*(\{|=>)") { Say ERROR $f "handler $h is wired but does not exist" } }

    # 4. DevExpress controls, inside the layout
    $std = Uniq $flat 'new (System\.Windows\.Forms\.(?:Button|TextBox|ComboBox|DataGridView|DateTimePicker|CheckBox|RadioButton|NumericUpDown|ListBox|MenuStrip|ToolStrip|StatusStrip|TabControl|GroupBox|Label|MaskedTextBox|RichTextBox|ListView|TreeView|ProgressBar))\('
    if ($std) { Say WARN "$f.Designer.cs" "standard controls ignore the skin, prefer DevExpress: $(($std -replace '.*\.','') -join ', ')" }
    $lcs = Uniq $flat 'this\.(\w+) = new DevExpress\.Xtra(?:Data)?Layout\.(?:Data)?LayoutControl\('
    if ($lcs) {
        $placed = Uniq $flat '\.Control = this\.(\w+);'
        foreach ($lc in $lcs) { foreach ($c in Uniq $flat "this\.$lc\.Controls\.Add\(this\.(\w+)\)") { if ($c -cnotin $placed) { Say ERROR "$f.Designer.cs" "$c is in $lc without a LayoutControlItem" } } }
        $loose = @(Uniq $flat '(?m)^\s*this\.Controls\.Add\(this\.(\w+)\)' | Where-Object { $_ -cnotin $lcs -and $_ -notmatch 'barDock|ribbon|status|Navigator|^bar' })
        if ($loose) { Say WARN "$f.Designer.cs" "placed on the form, outside the LayoutControl: $($loose -join ', ')" }
        $noitem = @(Uniq $flat 'this\.(\w+) = new DevExpress\.XtraLayout\.LayoutControlItem\(' | Where-Object { $flat -notmatch "Items\.AddRange\([^;]*this\.$_\b" })
        foreach ($o in $noitem) { Say ERROR "$f.Designer.cs" "$o is not in any group" }
    } elseif ($des -match 'XtraEditors|XtraGrid') { Say WARN $f 'no LayoutControl: positions are fixed and will not follow the font, size or language' }

    # 5. code-behind
    if ($code -match 'DesignerCategory\("Code"\)') { Say ERROR "$f.cs" 'DesignerCategory("Code") blocks the visual designer' }
    if ($plain -match 'new\s+(DevExpress\.XtraLayout\.)?LayoutControl\s*\(') { Say ERROR "$f.cs" 'the interface is built in code: move it to InitializeComponent' }
    $mb = [regex]::Matches($plain, '(?<![\w])MessageBox\.Show').Count; if ($mb) { Say WARN "$f.cs" "$mb MessageBox.Show: XtraMessageBox follows the skin and mirrors in right-to-left" }
    if ($script:errors -eq $before) { Write-Output "OK    $f" }
}
if ($script:errors) { exit 1 }
