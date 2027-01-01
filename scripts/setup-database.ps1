# Creates the local database and a login limited to it, then applies migrations.
# MySQL asks for your admin password directly; this script never sees it.
# Safe to run again: it keeps existing data and issues a new app password.
param([string]$AdminUser = 'root')

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '..\server\JobTracker.Api'

$bytes = New-Object byte[] 24
$random = [Security.Cryptography.RandomNumberGenerator]::Create()
$random.GetBytes($bytes)
$random.Dispose()
# The suffix satisfies MySQL's optional password-strength policy.
$password = [BitConverter]::ToString($bytes).Replace('-', '').ToLower() + 'A1!'

$sql = @"
CREATE DATABASE IF NOT EXISTS job_application_tracker CHARACTER SET utf8mb4;
CREATE USER IF NOT EXISTS 'jobtracker_app'@'localhost' IDENTIFIED BY '$password';
ALTER USER 'jobtracker_app'@'localhost' IDENTIFIED BY '$password';
GRANT ALL PRIVILEGES ON job_application_tracker.* TO 'jobtracker_app'@'localhost';
"@

$OutputEncoding = New-Object Text.ASCIIEncoding
Write-Host "Enter the MySQL password for '$AdminUser' when asked."
$sql | mysql --user=$AdminUser --password
if ($LASTEXITCODE -ne 0) { throw 'MySQL setup failed. Nothing was saved.' }

$connection = "Server=localhost;Port=3306;Database=job_application_tracker;User ID=jobtracker_app;Password=$password"
@{ 'ConnectionStrings:Default' = $connection } | ConvertTo-Json | dotnet user-secrets set --project $project
if ($LASTEXITCODE -ne 0) { throw 'Could not save the connection string.' }

Push-Location (Join-Path $PSScriptRoot '..')
try {
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Could not restore the migration tool.' }
    dotnet ef database update --project $project -- --environment Development
    if ($LASTEXITCODE -ne 0) { throw 'Could not apply the database migrations.' }
}
finally { Pop-Location }

Write-Host 'Database ready.'
