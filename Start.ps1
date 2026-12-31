$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if (!(Test-Path API/wwwroot/index.html)){
 Push-Location frontend
 npm.cmd ci
 npm.cmd run build
 Pop-Location
}
$env:ASPNETCORE_ENVIRONMENT='Development'
if (!$env:AdminPassword){
 $secret=Read-Host "Initial admin password (10+ characters, uppercase, lowercase, number and symbol, blank if already initialized)" -AsSecureString
 if ($secret.Length -gt 0) { $env:AdminPassword=[System.Net.NetworkCredential]::new("",$secret).Password }
}
try {dotnet run --project API --urls https://localhost:7292}
finally {Remove-Item Env:AdminPassword -ErrorAction SilentlyContinue}


