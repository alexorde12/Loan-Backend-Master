# Docker - Instrucciones de Despliegue

Este proyecto usa dos archivos docker-compose separados para permitir actualizar la API sin afectar la base de datos.

## Archivos

| Archivo | Descripcion |
|---------|-------------|
| `docker-compose.db.yml` | Base de datos MySQL |
| `docker-compose.api.yml` | API .NET (con versionamiento semantico) |
| `deploy-api.sh` | Script para desplegar nuevas versiones |
| `rollback-api.sh` | Script para rollback a versiones anteriores |

## Requisitos Previos

Asegurate de tener un archivo `.env` en la raiz del proyecto con las siguientes variables:

```env
MYSQL_ROOT_PASSWORD=root
MYSQL_DATABASE=loansdb
JWT_SECRET_KEY=12345678901234567890123456789012
```

---

## Versionamiento Semantico

La API soporta versionamiento semantico (SemVer). Usa el formato `MAJOR.MINOR.PATCH`:

- **MAJOR**: Cambios incompatibles con versiones anteriores
- **MINOR**: Nueva funcionalidad compatible hacia atras
- **PATCH**: Correcciones de bugs

---

## Scripts (Forma Rapida)

```bash
# Desplegar nueva version
./deploy-api.sh 1.0.0

# Actualizar a nueva version
./deploy-api.sh 1.1.0

# Rollback a version anterior
./rollback-api.sh 1.0.0
```

---

## Comandos Manuales

### 1. Levantar la Base de Datos (solo la primera vez)

```bash
docker-compose -f docker-compose.db.yml up -d
```

### 2. Levantar la API con Version

```bash
# Con version especifica
VERSION=1.0.0 docker-compose -f docker-compose.api.yml up -d --build

# Sin version (usa 'latest')
docker-compose -f docker-compose.api.yml up -d --build
```

### 3. Actualizar a Nueva Version

```bash
# Detener version actual
docker-compose -f docker-compose.api.yml down

# Levantar nueva version
VERSION=1.1.0 docker-compose -f docker-compose.api.yml up -d --build
```

### 4. Rollback a Version Anterior

```bash
# Detener version actual
docker-compose -f docker-compose.api.yml down

# Levantar version anterior (si la imagen existe localmente)
VERSION=1.0.0 docker-compose -f docker-compose.api.yml up -d
```

### 5. Ver Imagenes Disponibles

```bash
docker images | grep loan-backend-api
```

Ejemplo de salida:
```
loan-backend-api   1.0.0    abc123def456   2 hours ago   250MB
loan-backend-api   1.1.0    def456ghi789   1 hour ago    250MB
loan-backend-api   latest   def456ghi789   1 hour ago    250MB
```

### 6. Ver Logs

```bash
# Logs de la base de datos
docker-compose -f docker-compose.db.yml logs -f

# Logs de la API
docker-compose -f docker-compose.api.yml logs -f
```

### 7. Ver Version Actual de la API

```bash
docker exec loan-backend-api printenv API_VERSION
```

### 8. Detener Servicios

```bash
# Detener solo la API
docker-compose -f docker-compose.api.yml down

# Detener solo la base de datos
docker-compose -f docker-compose.db.yml down

# Detener base de datos Y eliminar datos (CUIDADO)
docker-compose -f docker-compose.db.yml down -v
```

### 9. Limpiar Imagenes Antiguas

```bash
# Eliminar una version especifica
docker rmi loan-backend-api:1.0.0

# Eliminar todas las imagenes sin usar
docker image prune -a
```

---

## Puertos

| Servicio | Puerto Local | Puerto Contenedor |
|----------|--------------|-------------------|
| MySQL | 3306 | 3306 |
| API | 5000 | 8080 |

## URLs

- **API / Swagger UI:** http://localhost:5000/
- **Health Check:** http://localhost:5000/hc

---

## Flujo de Trabajo Recomendado

```
1. Desarrollar cambios en el codigo
2. Decidir tipo de version (major/minor/patch)
3. Construir y desplegar:

   VERSION=1.2.0 docker-compose -f docker-compose.api.yml up -d --build

4. Verificar funcionamiento en Swagger
5. Si hay problemas, hacer rollback:

   docker-compose -f docker-compose.api.yml down
   VERSION=1.1.0 docker-compose -f docker-compose.api.yml up -d
```

---

## Notas Importantes

1. **Siempre levanta la DB primero** - La API depende de que la red `loan-network` exista.
2. **Los datos persisten** - El volumen `mysql-data` mantiene los datos aunque detengas el contenedor.
3. **Las imagenes persisten** - Cada version queda guardada localmente para rollbacks.
4. **Usa `--build`** - Solo cuando hay cambios en el codigo. Para rollbacks no es necesario.
