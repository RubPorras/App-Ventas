FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /Backend/src
COPY . .
RUN dotnet publish Backend/src/Api/GestionNegocio.Api.csproj -c Release -o /Backend/app/publish
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /Backend/app
RUN mkdir -p /Backend/app/data /Backend/app/logs
COPY --from=build /Backend/app/publish .
ENTRYPOINT ["dotnet", "GestionNegocio.Api.dll"]
