# Ejecutar en PowerShell como Administrador.
# Recupera el acceso a la instancia PostgreSQL original sin borrar bases ni volúmenes.

$ErrorActionPreference = 'Stop'
$data = 'D:\Program Files\PostgreSQL\18\data'
$hba = Join-Path $data 'pg_hba.conf'
$backup = Join-Path $data 'pg_hba.conf.copilot-backup'
$psql = 'D:\Program Files\PostgreSQL\18\bin\psql.exe'
$service = 'postgresql-x64-18'

if (-not (Test-Path $hba)) { throw "No se encontró $hba" }
if (-not (Test-Path $psql)) { throw "No se encontró $psql" }

$newPassword = Read-Host 'Nueva contraseña local para postgres' -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($newPassword)
try {
	$plainPassword = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)
}
finally {
	[Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
}

Copy-Item $hba $backup -Force
try {
	$lines = Get-Content $hba
	$temporary = foreach ($line in $lines) {
		if ($line -match '^\s*(local|host)\s+all\s+all\s+') {
			$line -replace 'scram-sha-256\s*$', 'trust'
		}
		else {
			$line
		}
	}

	Set-Content -Path $hba -Value $temporary -Encoding ascii
	Restart-Service $service -Force
	Start-Sleep -Seconds 4

	& $psql -U postgres -h 127.0.0.1 -p 5432 -d postgres -v ON_ERROR_STOP=1 -c "ALTER ROLE postgres PASSWORD '$plainPassword';"
	if ($LASTEXITCODE -ne 0) { throw 'No se pudo actualizar la contraseña de postgres.' }

	Write-Host ''
	Write-Host 'Bases encontradas en la instancia PostgreSQL original:' -ForegroundColor Cyan
	& $psql -U postgres -h 127.0.0.1 -p 5432 -d postgres -c '\l'
}
finally {
	Copy-Item $backup $hba -Force
	Restart-Service $service -Force
	Remove-Item $backup -Force -ErrorAction SilentlyContinue
	$plainPassword = $null
}

Write-Host ''
Write-Host 'Recuperación terminada. La configuración original de pg_hba.conf fue restaurada.' -ForegroundColor Green
Write-Host 'Usá la contraseña nueva para conectarte a PostgreSQL 18 en localhost:5432.'
Write-Host 'La base esperada para la API es AsistenciaDb.'
