# Publish the server for the Claude desktop app. Restart the app afterwards to load it.
$out = Join-Path $env:LOCALAPPDATA 'AutoApplier\server'
$dll = Join-Path $out 'AutoApplier.Server.dll'

# While the app is open, it keeps the server running, which locks these files.
# Check first, so we stop with a clear message instead of failing halfway through the copy.
$running = Get-CimInstance Win32_Process -Filter "Name = 'dotnet.exe'" |
    Where-Object { $_.CommandLine -like "*$dll*" }
if ($running) {
    $Host.UI.WriteErrorLine("The Claude app is running the server (process $($running.ProcessId -join ', ')). Quit Claude from the tray icon, then run this again.")
    exit 1
}

dotnet publish "$PSScriptRoot\..\src\AutoApplier.Server" -o $out
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
"Published to $out. Start or restart the Claude app to load it."
