# Contrato API de asistencia

## Convención general

- Las fechas se representan como `YYYY-MM-DD`.
- Las horas se representan como `HH:mm:ss`, sin zona horaria (`TimeOnly`).
- Los estados se representan por nombre JSON (`Presente`, `Ausente`, `Tardanza`, `TardanzaJustificada`, `AusenteJustificado`, `AusenteJustificadoRetiro`), no por números.
- El token JWT se envía como `Authorization: Bearer <token>`.

## Entrada diaria

### Registrar o actualizar entrada

- Método: `POST`
- Ruta: `/api/Asistencia/entrada-diaria`
- Roles: `Preceptor`, `Admin`
- Request:

```json
{
  "alumnoId": 3,
  "fecha": "2026-12-11",
  "estado": "Tardanza",
  "horaIngreso": "13:25:00",
  "observacion": "Llegó tarde"
}
```

Estados admitidos:

- `Presente`
- `Ausente`
- `Tardanza`
- `TardanzaJustificada`
- `AusenteJustificado`

Reglas:

- `Tardanza` y `TardanzaJustificada` requieren `horaIngreso`.
- Una entrada existente puede actualizarse.
- El marcado masivo no sobrescribe una entrada existente.
- Retiro no modifica el estado diario.

Errores:

- `400`: estado inválido o falta la hora de una tardanza.
- `404`: alumno inexistente o inactivo.
- `409`: conflicto de concurrencia.

### Marcar presentes del curso

- Método: `POST`
- Ruta: `/api/Asistencia/marcar-presentes`
- Roles: `Preceptor`, `Admin`
- Request:

```json
{
  "curso": 3,
  "fecha": "2026-12-11"
}
```

Reglas:

- Solo crea `Presente` para alumnos que no tienen entrada ese día.
- No modifica estados ni horas existentes.
- Puede ejecutarse varias veces sin duplicar entradas.

### Consultar entradas del curso

- Método: `GET`
- Ruta: `/api/Asistencia/entradas-curso?curso=3&fecha=2026-12-11`
- Roles: `Preceptor`, `Docente`, `Admin`
- Un Docente solo puede consultar cursos donde tiene una asignación activa.
- Response:

```json
[
  {
	"alumnoId": 3,
	"nombreCompleto": "Joaquin Bigotosa",
	"estado": "Presente",
	"horaIngreso": null,
	"horaRetiro": null,
	"motivoRetiro": null,
	"tieneInconsistencia": true,
	"inconsistencias": [
	  "El alumno figuraba presente en la entrada y no aparece en clase."
	]
  }
]
```

Campos:

- `tieneInconsistencia`: indica si existe al menos una alerta.
- `inconsistencias`: mensajes que React puede mostrar junto a una alerta `!`.

## Retiro

- Método: `POST`
- Ruta: `/api/Asistencia/retiro`
- Roles: `Preceptor`, `Admin`
- Request:

```json
{
  "alumnoId": 3,
  "fecha": "2026-12-11",
  "horaRetiro": "15:00:00",
  "motivo": "Retiro por familiar autorizado"
}
```

Reglas:

- El alumno debe tener una entrada válida ese día.
- Solo puede retirarse si su estado diario es `Presente`, `Tardanza` o `TardanzaJustificada`.
- `motivo` es obligatorio.
- No reemplaza `Tardanza`.
- Un retiro no puede registrarse dos veces para la misma fecha.
- No hay edición ni eliminación de retiros en el scope actual.

## Asistencia de aula

### Obtener las clases del docente

- Método: `GET`
- Ruta: `/api/Asistencia/mis-clases`
- Roles: `Docente`, `Admin`
- Response:

```json
[
  {
	"asignacionMateriaId": 1,
	"curso": 3,
	"materiaId": 1,
	"materiaNombre": "Matemática"
  }
]
```

Solo devuelve asignaciones activas pertenecientes al Docente autenticado.

### Registrar una fila individual

- Método: `POST`
- Ruta: `/api/Asistencia/clase`
- Roles: `Docente`, `Admin`
- Request:

```json
{
  "alumnoId": 3,
  "asignacionMateriaId": 1,
  "fecha": "2026-12-11",
  "estado": "Presente",
  "observacion": "Presente en aula"
}
```

Estados admitidos desde el Docente:

- `Presente`
- `Ausente`

Estados heredados:

- Entrada `AusenteJustificado` -> clase `AusenteJustificado`.
- Entrada con retiro -> clase `AusenteJustificadoRetiro`.
- Entrada `Tardanza` o `TardanzaJustificada` -> clase `Presente`.

La entrada posterior a un retiro no se acepta en el scope actual.

### Obtener planilla de clase

- Método: `GET`
- Ruta: `/api/Asistencia/planilla-clase/1?fecha=2026-12-11`
- Roles: `Docente`, `Admin`
- El Docente solo puede abrir asignaciones que le pertenecen.
- Response:

```json
{
  "asignacionMateriaId": 1,
  "fecha": "2026-12-11",
  "filas": [
	{
	  "alumnoId": 3,
	  "estado": "Presente",
	  "observacion": null,
	  "inconsistencia": null
	},
	{
	  "alumnoId": 4,
	  "estado": "AusenteJustificado",
	  "observacion": "Certificado médico",
	  "inconsistencia": null
	},
	{
	  "alumnoId": 5,
	  "estado": "AusenteJustificadoRetiro",
	  "observacion": "Retiro por familiar autorizado",
	  "inconsistencia": null
	}
  ]
}
```

### Guardar planilla de clase

- Método: `PUT`
- Ruta: `/api/Asistencia/planilla-clase`
- Roles: `Docente`, `Admin`
- Request:

```json
{
  "asignacionMateriaId": 1,
  "fecha": "2026-12-11",
  "filas": [
	{
	  "alumnoId": 3,
	  "estado": "Presente",
	  "observacion": "Presente en aula",
	  "inconsistencia": null
	},
	{
	  "alumnoId": 4,
	  "estado": "Ausente",
	  "observacion": null,
	  "inconsistencia": null
	}
  ]
}
```

Reglas:

- Cada alumno debe pertenecer al curso de la asignación.
- El Docente solo puede enviar `Presente` o `Ausente`.
- `AusenteJustificado` se fuerza desde la entrada diaria y no puede sobrescribirse.
- `AusenteJustificadoRetiro` se fuerza desde el retiro y no puede sobrescribirse.
- Los registros existentes se actualizan; los registros nuevos se crean.
- Repetir el guardado no duplica registros.

Ejemplo de inconsistencia en la planilla:

```json
{
  "alumnoId": 3,
  "estado": "Presente",
  "observacion": null,
  "inconsistencia": "El alumno figuraba ausente en la entrada y apareció en clase."
}
```

Inconsistencias reconocidas:

- Ausente en entrada y presente en clase.
- Presente o tardanza en entrada y ausente en clase.
- Registro posterior a retiro: el cambio se bloquea y la fila se hereda como `AusenteJustificadoRetiro`.
