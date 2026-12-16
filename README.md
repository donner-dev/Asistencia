# Asistencia

## Local development setup

Keep secrets out of source control. For the ASP.NET Core backend, prefer .NET User Secrets during development.

1. Initialize User Secrets for the backend project:

   ```bash
   cd backend
   dotnet user-secrets init
   ```

2. Set the required values locally:

   ```bash
   dotnet user-secrets set "DB_PASSWORD" "your_local_db_password"
   dotnet user-secrets set "JWT_KEY" "your_long_local_jwt_key"
   dotnet user-secrets set "JWT_ISSUER" "Asistencia"
   dotnet user-secrets set "JWT_AUDIENCE" "AsistenciaPWA"
   dotnet user-secrets set "JWT_HORAS_VALIDEZ" "12"
   dotnet user-secrets set "SEED_ADMIN_EMAIL" "admin@palmira.edu.ar"
   dotnet user-secrets set "SEED_ADMIN_PASSWORD" "your_admin_password"
   dotnet user-secrets set "SEED_PRECEPTOR_EMAIL" "preceptor@palmira.edu.ar"
   dotnet user-secrets set "SEED_PRECEPTOR_PASSWORD" "your_preceptor_password"
   ```

3. For the frontend, create a local `.env.local` file that is not committed:

   ```env
   VITE_API_URL=http://localhost:5000
   ```

   The repository includes `backend/.env.example` and `frontend/.env.example` as templates only; do not commit real secret values.

## Deployment environment variables

Set the same variables in your deployment platform (Azure App Service, Docker, Kubernetes, IIS, or another host) instead of storing secrets in the repo.

Backend variables:

- `DB_PASSWORD`
- `JWT_KEY`
- `JWT_ISSUER`
- `JWT_AUDIENCE`
- `JWT_HORAS_VALIDEZ`
- `SEED_ADMIN_EMAIL`
- `SEED_ADMIN_PASSWORD`
- `SEED_PRECEPTOR_EMAIL`
- `SEED_PRECEPTOR_PASSWORD`

Frontend variable:

- `VITE_API_URL`

Do not commit `.env`, `.env.local`, or any file containing credentials. Use environment variables managed by the deployment platform or the local machine environment.
