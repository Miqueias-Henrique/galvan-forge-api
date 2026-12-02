FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY GalvanForge.Api/GalvanForge.Api.csproj GalvanForge.Api/
RUN dotnet restore GalvanForge.Api/GalvanForge.Api.csproj
COPY . .
RUN dotnet publish GalvanForge.Api/GalvanForge.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GalvanForge.Api.dll"]
