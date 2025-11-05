# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
# --- MODIFICACIÓN 1: Instalar netcat (nc) para el script de espera ---
# Cambiamos a 'root' temporalmente para poder instalar paquetes
USER root
RUN apt-get update && \
    apt-get install -y netcat-openbsd && \
    rm -rf /var/lib/apt/lists/*
# Volvemos al usuario 'app' (no-root) por seguridad
USER $APP_UID
# -----------------------------------------------------------------
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# --- MODIFICACIÓN 2: Variable de entorno eliminada ---
# Se elimina la siguiente línea. ¡NUNCA harcodear la conexión en la imagen!
# ENV DB_CONNECTION_STRING="Server=192.168.100.7;..."
# Esta variable se debe inyectar en tiempo de ejecución (ej. con docker-compose.yml)
# -----------------------------------------------------------------

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Loan-Backend-API/Loan-Backend-API.csproj", "Loan-Backend-API/"]
COPY ["Loan-Backend-DataAccess/Loan-Backend-DataAccess.csproj", "Loan-Backend-DataAccess/"]
COPY ["Loan-Backend-Models/Loan-Backend-Models.csproj", "Loan-Backend-Models/"]
COPY ["Loan-Backend-Services/Loan-Backend-Services.csproj", "Loan-Backend-Services/"]
COPY . .
WORKDIR "/src/Loan-Backend-API"
RUN dotnet build "Loan-Backend-API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# --- MODIFICACIÓN 3 (Limpieza): Movido al stage 'final' ---
# Ya no es necesario copiar el entrypoint aquí
# COPY entrypoint.sh /app/publish/
# RUN chmod +x /app/publish/entrypoint.sh
RUN dotnet publish "./Loan-Backend-API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER root
# --- MODIFICACIÓN 4: Copiar y dar permisos al entrypoint ---
# Asumimos que 'entrypoint.sh' está en el mismo directorio que el Dockerfile
COPY entrypoint.sh .
# Damos permisos de ejecución
RUN chmod +x entrypoint.sh
USER $APP_UID
# ------------------------------------------------------------

ENTRYPOINT ["/app/entrypoint.sh"]