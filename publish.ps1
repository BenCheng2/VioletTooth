# Framework-dependent publish (no runtime pack download).
# Requires .NET 10 Desktop Runtime on the machine.
$ErrorActionPreference = "Stop"
$out = Join-Path $PSScriptRoot "publish"

dotnet publish "$PSScriptRoot\VioletTooth.csproj" `
  -c Release `
  --no-restore `
  -o $out

if ($LASTEXITCODE -ne 0) {
  Write-Host "Publish with --no-restore failed, retrying with restore..."
  dotnet publish "$PSScriptRoot\VioletTooth.csproj" -c Release -o $out
}

Write-Host ""
Write-Host "Published: $out\VioletTooth.exe"
Get-ChildItem $out | Select-Object Name, Length | Format-Table -AutoSize
