# 1. Close any running STRAFTAT instances so the .dll isn't locked
Stop-Process -Name "STRAFTAT" -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1

# 2. Build the mod (and run your PostBuild copy)
Write-Host "Building StraftatRM..." -ForegroundColor Cyan
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed! Aborting launch." -ForegroundColor Red
    exit $LASTEXITCODE
}

# 3. Launch STRAFTAT on your normal Steam client (AppID: 2386720)
Write-Host "Launching main Steam instance..." -ForegroundColor Green
Start-Process "C:\Program Files (x86)\Steam\steam.exe" -ArgumentList "-applaunch 2386720"

# Small delay so both clients don't fight over disk/CPU at the exact same millisecond
Start-Sleep -Seconds 3

# 4. Launch STRAFTAT on your sandboxed Steam client
Write-Host "Launching sandboxed Steam instance (SteamTest)..." -ForegroundColor Green
Start-Process "C:\Program Files\Sandboxie-Plus\Start.exe" -ArgumentList '/box:SteamTest "C:\Dev\SteamAlt\steam.exe" -applaunch 2386720'
