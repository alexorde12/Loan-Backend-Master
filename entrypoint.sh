#!/bin/bash

set -e

DB_HOST=${DB_HOST:-"mysql_db"}
DB_PORT=${DB_PORT:-"3306"}
TIMEOUT=${TIMEOUT:-60}

echo "$(date) - [Entrypoint] verifying database ($DB_HOST:$DB_PORT) is ready..."

i=0
while ! nc -z $DB_HOST $DB_PORT; do
  i=$((i+1))
  if [ $i -ge $TIMEOUT ]; then
    echo "$(date) - [Entrypoint] ERROR: The database is not available after $TIMEOUT seconds. Aborting."
    exit 1
  fi
  echo "$(date) - [Entrypoint] Waiting connection... ($i/$TIMEOUT)"
  sleep 1
done

echo "$(date) - [Entrypoint] Connection success to database."

echo "$(date) - [Entrypoint] Starting application... (Migrations will be applied from C# code)"

exec dotnet "Loan-Backend-API.dll"