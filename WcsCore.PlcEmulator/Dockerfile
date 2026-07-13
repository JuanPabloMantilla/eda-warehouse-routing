# Usa la imagen oficial de .NET 9 SDK para compilar
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiamos los archivos de proyecto para restaurar dependencias
COPY ["WcsCore.PlcEmulator/WcsCore.PlcEmulator.csproj", "WcsCore.PlcEmulator/"]
COPY ["WcsCore.Messages/WcsCore.Messages.csproj", "WcsCore.Messages/"]
RUN dotnet restore "WcsCore.PlcEmulator/WcsCore.PlcEmulator.csproj"

# Copiamos todo el código fuente y compilamos
COPY . .
WORKDIR "/src/WcsCore.PlcEmulator"
RUN dotnet publish -c Release -o /app/publish

# Usamos la imagen ligera de .NET 9 Runtime para ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WcsCore.PlcEmulator.dll"]