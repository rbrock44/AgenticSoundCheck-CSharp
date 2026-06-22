# Setup script for Windows - installs tools that agents struggle to install.
# Run this BEFORE starting Sound Check. Your agent handles everything else.
#
# Usage: right-click this file > "Run with PowerShell"
#    or: powershell -ExecutionPolicy Bypass -File setup-windows.ps1

Write-Host ""
Write-Host "=== Sound Check: Windows Setup ===" -ForegroundColor Cyan
Write-Host ""

# Step 1: Install uv (Python package manager with bundled Python)
if (Get-Command uv -ErrorAction SilentlyContinue) {
    Write-Host "[ok] uv is already installed" -ForegroundColor Green
} else {
    Write-Host "Installing uv..." -ForegroundColor Yellow
    irm https://astral.sh/uv/install.ps1 | iex
    $env:Path = "$env:USERPROFILE\.local\bin;$env:Path"
}

# Step 2: Install semgrep via uv
if (Get-Command semgrep -ErrorAction SilentlyContinue) {
    Write-Host "[ok] semgrep is already installed" -ForegroundColor Green
} else {
    Write-Host "Installing semgrep..." -ForegroundColor Yellow
    uv tool install semgrep
}

# Verify
Write-Host ""
Write-Host "=== Verifying ===" -ForegroundColor Cyan

$ok = $true
foreach ($tool in @("uv", "semgrep")) {
    if (Get-Command $tool -ErrorAction SilentlyContinue) {
        $version = & $tool --version 2>&1 | Select-Object -First 1
        Write-Host "[ok] $tool - $version" -ForegroundColor Green
    } else {
        Write-Host "[FAIL] $tool not found" -ForegroundColor Red
        $ok = $false
    }
}

Write-Host ""
if ($ok) {
    Write-Host "Done. You can now start Sound Check with your agent." -ForegroundColor Green
} else {
    Write-Host "Some tools failed to install. Try closing and reopening PowerShell, then run this script again." -ForegroundColor Red
}
