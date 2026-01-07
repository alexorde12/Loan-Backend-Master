#!/bin/bash

# Script para hacer rollback a una version anterior
# Uso: ./rollback-api.sh <version>
# Ejemplo: ./rollback-api.sh 1.0.0

VERSION=$1

if [ -z "$VERSION" ]; then
    echo "Error: Debes especificar una version"
    echo "Uso: ./rollback-api.sh <version>"
    echo ""
    echo "Versiones disponibles:"
    docker images loan-backend-api --format "  {{.Tag}}" | sort -V
    exit 1
fi

# Verificar si la imagen existe
if ! docker image inspect loan-backend-api:$VERSION > /dev/null 2>&1; then
    echo "Error: La version $VERSION no existe localmente"
    echo ""
    echo "Versiones disponibles:"
    docker images loan-backend-api --format "  {{.Tag}}" | sort -V
    exit 1
fi

echo "Haciendo rollback a version: $VERSION"

# Detener contenedor actual
docker-compose -f docker-compose.api.yml down 2>/dev/null

# Levantar version anterior (sin --build)
VERSION=$VERSION docker-compose -f docker-compose.api.yml up -d

if [ $? -eq 0 ]; then
    echo ""
    echo "Rollback exitoso!"
    echo "Version: $VERSION"
    echo "URL: http://localhost:5000/"
else
    echo "Error al hacer rollback"
    exit 1
fi
