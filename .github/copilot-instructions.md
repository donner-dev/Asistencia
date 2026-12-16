# Copilot Instructions

## Directrices del proyecto
- Reglas funcionales confirmadas: los endpoints de retiro son exclusivos del rol Preceptor; no es necesario implementar edición ni eliminación de retiros para el scope; el motivo de retiro es obligatorio y solo podría ampliarse retroactivamente como mejora opcional. Debe distinguirse claramente el marcado masivo del Preceptor del marcado de asistencia del Docente, y no asumir que "Marcar presentes" es una única función.


# Project
ASP.NET Core API (backend/) + React PWA with Vite (frontend/). Database: PostgreSQL via EF Core code-first.

- Backend: .NET 10, API ASP.NET Core y PostgreSQL.
- Frontend: React + Vite.
- Ejecución habitual de la API: Docker.
- PostgreSQL: base local externa al contenedor Docker, escuchando en el puerto 5432.
- API Docker publicada en el host: http://localhost:5000.
- API ejecutada directamente con dotnet: http://localhost:5213.
- Frontend Vite en desarrollo: http://localhost:5173.
- Swagger Docker: http://localhost:5000/swagger.
- Swagger directo: http://localhost:5213/swagger.
- Health Docker: http://localhost:5000/health.
- Health directo: http://localhost:5213/health.

# Commands
Terminal 1 - backend/API Docker:

  cd C:\Users\Daniel\Desktop\backend\Asistencia\backend
  docker compose up -d --build
  docker compose ps
  Invoke-WebRequest http://localhost:5000/health

Terminal 2 - frontend Vite:

  cd C:\Users\Daniel\Desktop\backend\Asistencia\frontend
  npm run dev -- --host 0.0.0.0


# Conventions
- Controllers use [ApiController]; business logic lives in services, not controllers.
- DTOs for all input/output; never expose entities directly.
- Soft delete: set Activo=false, never remove rows.
- Auth: JWT Bearer, passwords hashed with BCrypt, role goes in the token.
- Error codes: 400 validation, 404 not found, 409 business conflict.

## Modo autopilot
- Tocá SOLO los archivos de PERMITIDOS del prompt. No explores carpetas; si falta un archivo, buscalo por nombre.
- Prohibido: refactorizar, pulir estilos, agregar tests, tocar lo de PROHIBIDO.
- No hagas preguntas: hacé lo mínimo razonable y anotalo en el reporte.
- Frontend: archivos nuevos en .ts/.tsx, Tailwind mobile-first (base = móvil, después md:/lg:). Los .jsx existentes se editan en el lugar, sin renombrar. No reescribas el CSS existente.
- Al terminar corré el build UNA vez (frontend: npm run build en /frontend; backend: dotnet build backend/Asistencia.slnx) y arreglá solo errores que causaste vos.
- REPORTE final, máx 10 líneas: archivos tocados / hecho / pendiente / cómo probar.

# Rules
- Any entity change needs a new EF migration; never edit old migrations.
- Never put secrets in the repo or in VITE_* variables.
- Don't refactor code unrelated to the task.
- Spanish for domain names (Alumno, Docente)