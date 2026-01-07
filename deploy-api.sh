#!/bin/bash

# Script para desplegar la API con versionamiento semantico
# Uso: ./deploy-api.sh <version>
# Ejemplo: ./deploy-api.sh 1.0.0

VERSION=$1

if [ -z "$VERSION" ]; then
    echo "Error: Debes especificar una version"
    echo "Uso: ./deploy-api.sh <version>"
    echo "Ejemplo: ./deploy-api.sh 1.0.0"
    exit 1
fi

echo "Desplegando API version: $VERSION"

# Detener contenedor actual si existe
docker-compose -f docker-compose.api.yml down 2>/dev/null

# Construir y levantar con la nueva version
VERSION=$VERSION docker-compose -f docker-compose.api.yml up -d --build

if [ $? -eq 0 ]; then
    echo ""
    echo "API desplegada exitosamente!"
    echo "Version: $VERSION"
    echo "URL: http://localhost:5000/"
else
    echo "Error al desplegar la API"
    exit 1
fi
