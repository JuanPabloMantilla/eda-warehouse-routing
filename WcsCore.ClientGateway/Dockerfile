# Usa la imagen oficial de .NET 9 SDK para compilar
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiamos los archivos de proyecto para restaurar dependencias
COPY ["WcsCore.ClientGateway/WcsCore.ClientGateway.csproj", "WcsCore.ClientGateway/"]
COPY ["WcsCore.Messages/WcsCore.Messages.csproj", "WcsCore.Messages/"]
RUN dotnet restore "WcsCore.ClientGateway/WcsCore.ClientGateway.csproj"

# Copiamos todo el código fuente y compilamos
COPY . .
WORKDIR "/src/WcsCore.ClientGateway"
RUN dotnet publish -c Release -o /app/publish

# Usamos la imagen ligera de .NET 9 Runtime para ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WcsCore.ClientGateway.dll"]