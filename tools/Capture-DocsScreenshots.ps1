# 以文档截图模式启动程序（界面敏感字段已是 ***），再抓取 login/main。
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$capture = Join-Path $PSScriptRoot "Capture-Window.ps1"
if (-not (Test-Path $capture)) {
    throw "Missing Capture-Window.ps1"
}

$exeDir = Join-Path $root "src\Takt.Wpf\bin\Debug\net10.0-windows10.0.26100.0\win-x64"
$images = Join-Path $root "docs\images"
$mainTitle = "设变导入"
$exe = Join-Path $exeDir "Takt.Wpf.exe"
if (-not (Test-Path $exe)) {
    throw "Executable not found: $exe"
}

New-Item -ItemType Directory -Force -Path $images | Out-Null
Get-Process -Name "Takt.Wpf" -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 1

$env:TAKT_DOCS_SCREENSHOT = "1"
$p = Start-Process -FilePath $exe -WorkingDirectory $exeDir -PassThru -ArgumentList "--docs-screenshot"
Start-Sleep -Seconds 5

# 仅抓本进程窗口，避免同名 Takt.Wpf 串台
& powershell -NoProfile -ExecutionPolicy Bypass -File $capture `
    -ProcessName "Takt.Wpf" `
    -OutputPath (Join-Path $images "login.png") `
    -WindowTitleContains "登录 — 设变导入"

Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$proc = Get-Process -Id $p.Id -ErrorAction Stop
$deadline = (Get-Date).AddSeconds(15)
while ($proc.MainWindowHandle -eq [IntPtr]::Zero -and (Get-Date) -lt $deadline) {
    Start-Sleep -Milliseconds 400
    $proc.Refresh()
}
if ($proc.MainWindowHandle -eq [IntPtr]::Zero) {
    throw "EcnTxt main window handle not ready."
}

$rootEl = [System.Windows.Automation.AutomationElement]::FromHandle($proc.MainWindowHandle)
$btnCond = New-Object System.Windows.Automation.PropertyCondition(
    [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
    [System.Windows.Automation.ControlType]::Button)
$buttons = $rootEl.FindAll([System.Windows.Automation.TreeScope]::Descendants, $btnCond)
$content = @()
foreach ($b in $buttons) {
    if ($b.Current.ClassName -eq "Button" -and [string]::IsNullOrEmpty($b.Current.AutomationId)) {
        $r = $b.Current.BoundingRectangle
        if (-not [double]::IsInfinity($r.X) -and $r.Width -gt 50) { $content += $b }
    }
}
if ($content.Count -eq 0) {
    throw "Login button not found."
}
($content | Sort-Object { $_.Current.BoundingRectangle.X } | Select-Object -Last 1).
    GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
Start-Sleep -Seconds 5

& powershell -NoProfile -ExecutionPolicy Bypass -File $capture `
    -ProcessName "Takt.Wpf" `
    -OutputPath (Join-Path $images "main.png") `
    -WindowTitleContains $mainTitle

Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
Remove-Item Env:TAKT_DOCS_SCREENSHOT -ErrorAction SilentlyContinue
Write-Output "Done: $images"
