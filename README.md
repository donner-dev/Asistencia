#Asistencia Palmira

## Propósito
Aplicación web para gestionar asistencia escolar del Colegio La Palmira, Itatí , Corrientes.
 Combina una API ASP.NET Core con una interfaz React para administración, registro de asistencia diaria y por clase, seguimiento de retiros y consulta de reportes. La solución contempla trabajo con conectividad intermitente mediante funciones PWA/offline y sincronización.

## Tecnologías y arquitectura
- **Backend:** ASP.NET Core Web API sobre .NET 10, organizado en capas de API, lógica de negocio y acceso a datos.
- **Persistencia:** PostgreSQL y Entity Framework Core code-first con migraciones.
- **Frontend:** React, Vite y React Router; rutas protegidas y pantallas según rol.
- **Contratos:** DTOs para solicitudes y respuestas; servicios y repositorios registrados mediante inyección de dependencias.
- **Autenticación:** inicio/cierre de sesión con JWT, roles y autorización en API y UI.
- **Entrega:** Dockerfile en la raíz compila frontend y backend para que Render pueda servir ambos desde el mismo servicio. Para el flujo local, Vite y la API pueden iniciarse por separado.

## Roles y funciones principales

### Administrador
- Gestiona alumnos y docentes; las bajas son lógicas (se conserva el registro y se desactiva).
- Administra materias y asignaciones de materia, curso y docente según las operaciones disponibles.
- Accede a los paneles y reportes permitidos por el rol:
*Asistencia efectiva del dia  (se busca ver si hay una mayoria de alumnos atendiendo regularmente, o si hay algun alumno que presente muchas faltas o tardanzas injustificadas)
*Alertas al superarse un determinado porcentaje de Ausencias en los alumnos
*Analisis individual de datos de ausencia por cada alumno.
*Ausencias injustificadas 
*Ausencia justificada
*Retiros
*Tardanzas

### Preceptor
- Registra la entrada diaria y puede marcar masivamente presentes a los alumnos de un curso para luego corregir excepciones.
- Gestiona los estados diarios de asistencia y consulta la lista por curso y fecha.
- Registra retiros; el motivo es obligatorio. Los endpoints de retiro son exclusivos del rol Preceptor.

### Docente
- Consulta sus clases en cada curso y la planilla de asistencia de cada clase.
- Marca/actualiza la asistencia del aula, diferenciada del marcado masivo diario del Preceptor.
- No registra retiros; esa operación corresponde al Preceptor.

### Funciones compartidas
- Login y rutas protegidas por rol.
- Listado y detalle de alumnos, búsquedas/filtros y vistas adaptables a pantallas móviles.
- Reporte resumen de asistencia.
- Operaciones de sincronización para entradas diarias y planillas de clase.
- Endpoint de salud para verificar disponibilidad del API y documentación OpenAPI/Swagger.

## Requisitos considerados
- API con controllers, lógica separada en servicios y operaciones de negocio con DTOs.
- Persistencia relacional mediante EF Core, migraciones y relaciones entre entidades.
- Roles y rutas protegidas; validación en el cliente y el servidor.
- CORS explícito para permitir que la UI local o publicada consuma la API.
- Configuración sensible fuera del repositorio: User Secrets en desarrollo y variables protegidas del proveedor en producción. Las variables `VITE_*` son públicas y no deben contener secretos.
- Interfaz responsive con navegación, página de error 404, carga y estado global compartido.
- Asistencia diaria del Preceptor separada de la asistencia de clase del Docente; motivo obligatorio en retiros.
- Sincronización de operaciones offline y revisión de posibles inconsistencias de asistencia.
- Deploy público comprobable y documentación de instalación, configuración y ejecución.

## Notas de alcance
- El retiro requiere motivo; no se presupone que editar o eliminar retiros forme parte del alcance actual.
- El registro individual de asistencia por Docente y el marcado masivo del Preceptor son operaciones distintas.
- Se considera "Baja lógica" y asignar a usuarios y entidades como "Inactivo" por el propósito de mantener un historial de asistencia integro y cohesivo. 

##Fuera del MVP.
Por limitaciones de tiempo, se dejan afuera estas características, a ser implementadas en la siguiente iteración de desarrollo:
- Configuraciones especiales para alumnos que llegan en combi: tardanza justificada por combi.  Limitación conocida.
-Tardanza de entrada vs tardanza en clase: Descartado para MVP. 
-Una sola noción de tardanza: la de entrada. Si un alumno llega tarde a una clase pero ya estaba presente en la escuela, se maneja como observación o alerta, no como nuevo estado.
- Cascada del retiro
-Un motor de horarios complejo (que admita AsignacionesClase y Asistencia de la misma solo en los horarios autorizados , y que admita cascada de Retiro: que la asistencia de un alumno quede bloqueada luego de registrarse como Retirado para ese dia, para el resto de las clases siguientes.)

