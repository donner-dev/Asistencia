FROM node:22-alpine AS frontend-build
WORKDIR /src/frontend
COPY frontend/package*.json ./
RUN npm install --package-lock-only --ignore-scripts && npm ci
COPY frontend/ ./
ARG VITE_API_URL=""
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS publish
WORKDIR /src
COPY backend/ ./backend/
RUN dotnet publish backend/Asistencia.Api/Asistencia_PresentationLayer.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*
COPY --from=publish /app ./
COPY --from=frontend-build /src/frontend/dist /app/wwwroot
ENV ASPNETCORE_HTTP_PORTS=10000
ENTRYPOINT ["dotnet", "Asistencia_PresentationLayer.dll"]
