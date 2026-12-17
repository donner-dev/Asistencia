# Deploy único en Render + Neon

## Variables de entorno de producción
ASP.NET Core usa `__` para separar secciones; para `Cors:AllowedOrigins`, configure un origen con `__0`.
- `ConnectionStrings__Asistencia`
- `DB_PASSWORD` (solo si la contraseña no está incluida en la cadena de conexión)
- `Jwt__Key`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__HorasValidez`
- `Cors__AllowedOrigins__0`
- `Auth__CookieSameSite`
- `Database__MigrateOnStartup`

## Pasos
1. Cree una base PostgreSQL en Neon y copie su cadena de conexión.
2. En Render, cree un Web Service desde este repositorio y seleccione Docker; el Dockerfile está en la raíz.
3. Configure las variables anteriores en Render; use la cadena de Neon y agregue `sslmode=Require` si la cadena no lo incluye.
4. Configure `Database__MigrateOnStartup` como `true` para aplicar migraciones al iniciar.
5. Despliegue: el contenedor sirve la API y el build de React en el mismo origen, en el puerto `10000`.
