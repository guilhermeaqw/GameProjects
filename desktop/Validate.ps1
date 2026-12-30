param([string]$Directory = 'Releases', [string]$Version = "1.0.$env:GITHUB_RUN_NUMBER")
$ErrorActionPreference = 'Stop'
$manifest = Get-Content -Raw -LiteralPath (Join-Path $Directory 'releases.win.json') | ConvertFrom-Json
$name = "GameProjects-$Version-full.nupkg"
$entries = @($manifest.Assets | Where-Object { $_.PackageId -eq 'GameProjects' -and $_.Type -eq 'Full' -and $_.FileName -eq $name -and $_.Version -eq $Version })
if ($entries.Count -ne 1) { throw 'Manifesto sem pacote completo da versão atual.' }
$pkg = Get-Item -LiteralPath (Join-Path $Directory $name)
if ($entries[0].Size -ne $pkg.Length -or $entries[0].SHA256 -ne (Get-FileHash $pkg.FullName -Algorithm SHA256).Hash) { throw 'Falha na validação do pacote.' }
if ((Get-Item -LiteralPath (Join-Path $Directory 'GameProjects-win-Setup.exe')).Length -lt $pkg.Length) { throw 'Instalador incompleto.' }
Write-Host "Versão $Version validada."
