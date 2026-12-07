[CmdletBinding()]
param([int]$Port = 55432)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$dataDirectory = Join-Path $repoRoot 'AILogAnalyzerResearch\App_Data\postgresql-17-data'
$logPath = Join-Path $repoRoot 'AILogAnalyzerResearch\App_Data\postgresql-17.log'
$pgCtl = 'C:\Program Files\PostgreSQL\17\bin\pg_ctl.exe'

if (-not (Test-Path (Join-Path $dataDirectory 'PG_VERSION'))) {
    throw 'The project PostgreSQL cluster is not initialized. Run Initialize-LocalPostgres.ps1 first.'
}

& $pgCtl --pgdata=$dataDirectory status *> $null
if ($LASTEXITCODE -eq 0) {
    Write-Host 'Project PostgreSQL is already running.'
    exit 0
}

$serverOptions = "-p $Port -c listen_addresses=127.0.0.1"
& $pgCtl --pgdata=$dataDirectory --log=$logPath --options=$serverOptions --wait start
if ($LASTEXITCODE -ne 0) { throw 'PostgreSQL did not start.' }

Write-Host "Project PostgreSQL started on 127.0.0.1:$Port."
