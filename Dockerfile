# =====================================================
# Dockerfile para EduApoyos.Api (.NET 10)
# Multi-stage build para imagen pequeña y segura
# =====================================================

# STAGE 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias (aprovecha caché de Docker)
COPY ["src/EduApoyos.Domain/EduApoyos.Domain.csproj", "src/EduApoyos.Domain/"]
COPY ["src/EduApoyos.Application/EduApoyos.Application.csproj", "src/EduApoyos.Application/"]
COPY ["src/EduApoyos.Infrastructure/EduApoyos.Infrastructure.csproj", "src/EduApoyos.Infrastructure/"]
COPY ["src/EduApoyos.Api/EduApoyos.Api.csproj", "src/EduApoyos.Api/"]

RUN dotnet restore "src/EduApoyos.Api/EduApoyos.Api.csproj"

# Copiar el resto del código fuente
COPY . .

# Publicar la aplicación en modo Release
RUN dotnet publish "src/EduApoyos.Api/EduApoyos.Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# STAGE 2: Runtime (imagen más liviana)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Crear usuario no-root por seguridad
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

# Copiar el resultado del build
COPY --from=build /app/publish .

# Exponer puerto y definir entry point
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "EduApoyos.Api.dll"]
