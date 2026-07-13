# Usa la imagen oficial de .NET 9 SDK para compilar
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiamos los archivos de proyecto para restaurar dependencias
COPY ["WcsCore.TelemetryWorker/WcsCore.TelemetryWorker.csproj", "WcsCore.TelemetryWorker/"]
COPY ["WcsCore.Messages/WcsCore.Messages.csproj", "WcsCore.Messages/"]
RUN dotnet restore "WcsCore.TelemetryWorker/WcsCore.TelemetryWorker.csproj"

# Copiamos todo el código fuente y compilamos
COPY . .
WORKDIR "/src/WcsCore.TelemetryWorker"
RUN dotnet publish -c Release -o /app/publish

# Usamos la imagen ligera de .NET 9 Runtime para ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WcsCore.TelemetryWorker.dll"]