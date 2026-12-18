# Resumen del proyecto Asistencia

## Propósito
Aplicación web para gestionar asistencia escolar del Colegio La Palmira. Combina una API ASP.NET Core con una interfaz React para administración, registro de asistencia diaria y por clase, seguimiento de retiros y consulta de reportes. La solución contempla trabajo con conectividad intermitente mediante funciones PWA/offline y sincronización.

##Contexto real del Colegio La Palmira:
 98 alumnos en 6 aulas (1° a 6° año), 1 solo preceptor y 33 docentes; horario de lunes a viernes de 13:00 a 17:50 hs; 20 alumnos vienen en combi (llegan ~13:20 y se van ~17:30); internet inestable (enfoque PWA/offline-first).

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
- Accede a los paneles y reportes permitidos por el rol.

### Preceptor
- Registra la entrada diaria y puede marcar masivamente presentes a los alumnos de un curso para luego corregir excepciones.
- Gestiona los estados diarios de asistencia y consulta la lista por curso y fecha.
- Registra retiros; el motivo es obligatorio. Los endpoints de retiro son exclusivos del rol Preceptor.

### Docente
- Consulta sus clases y la planilla de asistencia de cada clase.
- Marca/actualiza la asistencia del aula, diferenciada del marcado masivo diario del Preceptor.
- No registra retiros; esa operación corresponde al Preceptor.

### Funciones compartidas
- Login y rutas protegidas por rol.
- Listado y detalle de alumnos, búsquedas/filtros y vistas adaptables a pantallas móviles.
- Reporte resumen de asistencia.
- Operaciones de sincronización para entradas diarias y planillas de clase.
- Endpoint de salud para verificar disponibilidad del API y documentación OpenAPI/Swagger.

## Requisitos del proyecto considerados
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

-Logica de  Alerta de Inconsistencias:
*Si un alumno fue registrado con Tardanza, figura como Presente en el panel de docente por cuestiones de simplicidad. 
*Si un alumno fue registrado Ausente en Entrada, y el docente lo ve presente en el Aula, lo marca Presente y se genera una Alerta en el panel de preceptor: Decide si fue una Tardanza no registrada, si se justifica o es una Ausencia directamente.
*Si un alumno fue registrado Presente en Entrada, y el docente lo ve ausente en Aula, lo marca Ausente, y se genera una Alerta en el panel de preceptor: Decide si fue un Retiro no registrado, o alguna otra situacion a resolver personalmente  (ej: posible rateo del colegio, en cuyo caso registraría una Ausencia como penalidad) .
- El retiro requiere motivo; no se presupone que editar o eliminar retiros forme parte del alcance actual.
- El registro individual de asistencia por Docente y el marcado masivo del Preceptor son operaciones distintas.
- Se considera "Baja lógica" y asignar a usuarios y entidades como "Inactivo" por el propósito de mantener un historial de asistencia integro y cohesivo. 
