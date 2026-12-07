[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$dataDirectory = Join-Path $repoRoot 'AILogAnalyzerResearch\App_Data\postgresql-17-data'
$pgCtl = 'C:\Program Files\PostgreSQL\17\bin\pg_ctl.exe'

if (-not (Test-Path (Join-Path $dataDirectory 'PG_VERSION'))) {
    Write-Host 'Project PostgreSQL is not initialized.'
    exit 0
}

& $pgCtl --pgdata=$dataDirectory status *> $null
if ($LASTEXITCODE -ne 0) {
    Write-Host 'Project PostgreSQL is already stopped.'
    exit 0
}

& $pgCtl --pgdata=$dataDirectory --wait --mode=fast stop
if ($LASTEXITCODE -ne 0) { throw 'PostgreSQL did not stop cleanly.' }

Write-Host 'Project PostgreSQL stopped.'
