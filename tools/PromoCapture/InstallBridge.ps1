param([string]$Context = 'MAIN', [switch]$Restart)
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$runtime = Join-Path $repo '.capture/runtime'
$root = Join-Path $repo ".capture/environments/$Context"
$tool = Join-Path $PSScriptRoot 'PromoCapture.csproj'
& dotnet build (Join-Path $PSScriptRoot 'Bridge/PromoBridge.csproj') --nologo
if ($LASTEXITCODE -ne 0) { throw 'Bridge build failed' }
$infoPath = Join-Path $root 'bridge.json'
if (Test-Path -LiteralPath $infoPath) {
    $info = Get-Content -LiteralPath $infoPath -Raw | ConvertFrom-Json
    $running = Get-Process -Id $info.pid -ErrorAction SilentlyContinue
    if ($running) {
        if ($running.Path -ne (Join-Path $runtime 'neo-bpsys-wpf.exe')) { throw 'Stale bridge PID belongs to another program' }
        & dotnet run --project $tool --no-build -- bridge $root shutdown
        if ($LASTEXITCODE -ne 0) { throw 'Bridge could not request shutdown' }
        if (!$running.WaitForExit(15000)) { throw 'Capture application is still running; inspect before retrying' }
    }
}
$destination = Join-Path $runtime 'Plugins/promo.capture.bridge'
New-Item -ItemType Directory -Force -Path $destination | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Bridge/bin/Debug/net10.0-windows/PromoBridge.dll'),(Join-Path $PSScriptRoot 'Bridge/manifest.yml') -Destination $destination
if ($Restart) {
    & dotnet run --project $tool --no-build -- launch (Join-Path $runtime 'neo-bpsys-wpf.exe') $root
    if ($LASTEXITCODE -ne 0) { throw 'Capture launch failed' }
}
