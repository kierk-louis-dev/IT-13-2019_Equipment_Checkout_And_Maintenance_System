# Keep the backup outside the repository because it contains personal records and password hashes.
$ErrorActionPreference = 'Stop'
$folder = Join-Path $env:LOCALAPPDATA 'EquipTrack\Backups'
New-Item -ItemType Directory -Path $folder -Force | Out-Null
$file = Join-Path $folder ("EquipTrack-{0:yyyyMMdd-HHmmss}-{1}.bak" -f (Get-Date), [guid]::NewGuid().ToString("N"))
$path = $file.Replace("'","''")
$query = "BACKUP DATABASE [EquipTrack] TO DISK=N'$path' WITH COPY_ONLY, CHECKSUM; RESTORE VERIFYONLY FROM DISK=N'$path' WITH CHECKSUM;"
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -d master -Q $query
if ($LASTEXITCODE -ne 0) { throw "Backup or verification failed." }
Get-Item -LiteralPath $file | Select-Object FullName,Length | Format-List
