[CmdletBinding()]
param(
    [int]$Port = 55432,
    [string]$Database = 'ai_log_analyzer',
    [string]$AdminUser = 'ailog_admin',
    [switch]$GeneratePassword
)

$ErrorActionPreference = 'Stop'

if ($Database -notmatch '^[a-zA-Z][a-zA-Z0-9_]*$') {
    throw 'Database must contain only letters, numbers, and underscores, and must start with a letter.'
}

if ($AdminUser -notmatch '^[a-zA-Z][a-zA-Z0-9_]*$') {
    throw 'AdminUser must contain only letters, numbers, and underscores, and must start with a letter.'
}

$repoRoot = Split-Path $PSScriptRoot -Parent
$projectPath = Join-Path $repoRoot 'AILogAnalyzerResearch\AILogAnalyzerResearch.csproj'
$dataDirectory = Join-Path $repoRoot 'AILogAnalyzerResearch\App_Data\postgresql-17-data'
$logPath = Join-Path $repoRoot 'AILogAnalyzerResearch\App_Data\postgresql-17.log'
$postgresBin = 'C:\Program Files\PostgreSQL\17\bin'
$initDb = Join-Path $postgresBin 'initdb.exe'
$pgCtl = Join-Path $postgresBin 'pg_ctl.exe'
$psql = Join-Path $postgresBin 'psql.exe'
$createDb = Join-Path $postgresBin 'createdb.exe'

foreach ($executable in @($initDb, $pgCtl, $psql, $createDb)) {
    if (-not (Test-Path $executable)) {
        throw "PostgreSQL 17 executable was not found: $executable"
    }
}

if (Test-Path (Join-Path $dataDirectory 'PG_VERSION')) {
    throw "The project PostgreSQL cluster already exists at '$dataDirectory'. Use Start-LocalPostgres.ps1 instead."
}

if ($GeneratePassword) {
    $passwordBytes = [System.Security.Cryptography.RandomNumberGenerator]::GetBytes(24)
    $databasePassword = [Convert]::ToBase64String($passwordBytes).Replace('+', '-').Replace('/', '_').TrimEnd('=')
}
else {
    $securePassword = Read-Host 'Choose a password for the project PostgreSQL admin user' -AsSecureString
    $databasePassword = [System.Net.NetworkCredential]::new('', $securePassword).Password
    if ([string]::IsNullOrWhiteSpace($databasePassword)) {
        throw 'Password cannot be empty.'
    }
}

New-Item -ItemType Directory -Path (Split-Path $dataDirectory -Parent) -Force | Out-Null
$passwordFile = New-TemporaryFile

try {
    [IO.File]::WriteAllText($passwordFile.FullName, $databasePassword, [Text.UTF8Encoding]::new($false))
    & $initDb `
        --pgdata=$dataDirectory `
        --username=$AdminUser `
        --encoding=UTF8 `
        --locale=C `
        --auth-host=scram-sha-256 `
        --auth-local=scram-sha-256 `
        --pwfile=$($passwordFile.FullName)
    if ($LASTEXITCODE -ne 0) { throw 'initdb failed.' }
}
finally {
    Remove-Item -LiteralPath $passwordFile.FullName -Force -ErrorAction SilentlyContinue
}

$serverOptions = "-p $Port -c listen_addresses=127.0.0.1"
& $pgCtl --pgdata=$dataDirectory --log=$logPath --options=$serverOptions --wait start
if ($LASTEXITCODE -ne 0) { throw 'PostgreSQL did not start.' }

$previousPassword = $env:PGPASSWORD
$env:PGPASSWORD = $databasePassword
try {
    $databaseExists = & $psql -h 127.0.0.1 -p $Port -U $AdminUser -d postgres -X -tAc "SELECT 1 FROM pg_database WHERE datname = '$Database';"
    if ($LASTEXITCODE -ne 0) { throw 'Could not query the project PostgreSQL server.' }

    if (($databaseExists -join '').Trim() -ne '1') {
        & $createDb -h 127.0.0.1 -p $Port -U $AdminUser --encoding=UTF8 $Database
        if ($LASTEXITCODE -ne 0) { throw "Could not create database '$Database'." }
    }

    $connectionString = "Host=127.0.0.1;Port=$Port;Database=$Database;Username=$AdminUser;Password=$databasePassword;Include Error Detail=true"
    $dotnetHome = Join-Path $repoRoot '.dotnet_cli'
    New-Item -ItemType Directory -Path $dotnetHome -Force | Out-Null
    $env:DOTNET_CLI_HOME = $dotnetHome
    $env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
    $env:DOTNET_NOLOGO = '1'

    & dotnet user-secrets set 'ConnectionStrings:ResearchDb' $connectionString --project $projectPath
    if ($LASTEXITCODE -ne 0) { throw 'Could not store the connection string in .NET User Secrets.' }

    & dotnet ef database update --project $projectPath --startup-project $projectPath --connection $connectionString
    if ($LASTEXITCODE -ne 0) { throw 'EF Core migration failed.' }
}
finally {
    $env:PGPASSWORD = $previousPassword
    $databasePassword = $null
}

Write-Host "Project PostgreSQL is ready on 127.0.0.1:$Port."
Write-Host "Database: $Database | User: $AdminUser"
Write-Host 'The password is stored only in .NET User Secrets and was not written to the repository.'
