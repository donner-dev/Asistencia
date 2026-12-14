[CmdletBinding()]
param(
	[Parameter(Mandatory = $true)] [string] $AdminEmail,
	[Parameter(Mandatory = $true)] [string] $AdminPassword,
	[string] $ApiUrl = 'http://localhost:5000',
	[string] $AlumnosCsv = '.\alumnos.csv',
	[string] $DocentesCsv = '.\docentes.csv',
	[string] $AsignacionesCsv = '.\asignaciones.csv',
	[string] $AsistenciasDiariasCsv = ''
)

$ErrorActionPreference = 'Stop'
$headers = @{'Content-Type' = 'application/json'}

function Invoke-Api {
	param([string] $Method, [string] $Path, [object] $Body)
	$json = if ($null -eq $Body) { $null } else { $Body | ConvertTo-Json -Depth 10 }
	Invoke-RestMethod -Method $Method -Uri "$ApiUrl$Path" -Headers $headers -Body $json
}

function Import-CsvRows {
	param([string] $Path, [scriptblock] $Action)
	if (-not (Test-Path $Path)) { Write-Host "Omitido: no existe $Path" -ForegroundColor Yellow; return }
	$rows = Import-Csv -Path $Path
	$total = $rows.Count
	$index = 0
	foreach ($row in $rows) {
		$index++
		try { & $Action $row; Write-Host "[$index/$total] OK" -ForegroundColor Green }
	catch { Write-Host "[$index/$total] ERROR: $($_.Exception.Message)" -ForegroundColor Red }
}
}

$login = Invoke-Api 'POST' '/api/auth/login' @{ email = $AdminEmail; password = $AdminPassword }
$headers.Authorization = "Bearer $($login.token)"

Import-CsvRows $AlumnosCsv {
	param($row)
	Invoke-Api 'POST' '/api/alumnos' @{
		dni = [int]$row.dni; nombre = $row.nombre; apellido = $row.apellido
		fechaNacimiento = $row.fechaNacimiento; curso = [int]$row.curso
	} | Out-Null
}
$alumnos = Invoke-Api 'GET' '/api/alumnos' $null

Import-CsvRows $DocentesCsv {
	param($row)
	Invoke-Api 'POST' '/api/docentes' @{
		nombre = $row.nombre; apellido = $row.apellido; email = $row.email; password = $row.password
	} | Out-Null
}
$docentes = Invoke-Api 'GET' '/api/docentes' $null

Import-CsvRows $AsignacionesCsv {
	param($row)
	$docenteId = if ($row.docenteId) { [int]$row.docenteId } else {
		$docente = $docentes | Where-Object { $_.email -eq $row.docenteEmail } | Select-Object -First 1
		if (-not $docente) { throw "No se encontró docente con email $($row.docenteEmail)" }
		[int]$docente.id
	}
	Invoke-Api 'POST' '/api/asignaciones' @{
		curso = [int]$row.curso; materiaId = [int]$row.materiaId; docenteId = $docenteId
	} | Out-Null
}

if ($AsistenciasDiariasCsv) {
	Import-CsvRows $AsistenciasDiariasCsv {
		param($row)
		$alumnoId = if ($row.alumnoId) { [int]$row.alumnoId } else {
			$alumno = $alumnos | Where-Object { [string]$_.dni -eq [string]$row.alumnoDni } | Select-Object -First 1
			if (-not $alumno) { throw "No se encontró alumno con DNI $($row.alumnoDni)" }
			[int]$alumno.alumnoId
		}
		$body = @{
			alumnoId = $alumnoId; fecha = $row.fecha; estado = $row.estado
			horaIngreso = if ($row.horaIngreso) { $row.horaIngreso } else { $null }
			observacion = if ($row.observacion) { $row.observacion } else { $null }
		}
		Invoke-Api 'POST' '/api/asistencia/entrada-diaria' $body | Out-Null
	}
}

Write-Host 'Importación finalizada. Verificar cantidades en Swagger y en el panel Admin.' -ForegroundColor Cyan
Write-Host 'Encabezados: alumnos(dni,nombre,apellido,fechaNacimiento,curso); docentes(nombre,apellido,email,password); asignaciones(curso,materiaId,docenteId o docenteEmail); asistencias(alumnoId o alumnoDni,fecha,estado,horaIngreso,observacion).'
