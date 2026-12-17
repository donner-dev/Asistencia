FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . ./
RUN dotnet restore Asistencia.Api/Asistencia_PresentationLayer.csproj
RUN dotnet publish Asistencia.Api/Asistencia_PresentationLayer.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "Asistencia_PresentationLayer.dll"]
