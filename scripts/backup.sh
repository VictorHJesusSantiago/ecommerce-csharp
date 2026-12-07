#!/usr/bin/env bash
set -euo pipefail

container="${SQLSERVER_CONTAINER:-ecommerce-sqlserver}"
database="${SQLSERVER_DATABASE:-EcommerceDb}"
backup_dir="${BACKUP_DIR:-./backups}"
timestamp="$(date +%Y%m%d_%H%M%S)"
backup_name="ecommerce_backup_${timestamp}.bak"
container_path="/var/opt/mssql/${backup_name}"

if [[ ! "${database}" =~ ^[A-Za-z0-9_-]+$ ]]; then
  echo "SQLSERVER_DATABASE must contain only letters, digits, hyphens, or underscores." >&2
  exit 1
fi

mkdir -p -- "${backup_dir}"
sql_command="BACKUP DATABASE [${database}] TO DISK = N'${container_path}' WITH COPY_ONLY, COMPRESSION, INIT;"

docker exec "${container}" /bin/bash -c \
  'export SQLCMDPASSWORD="$MSSQL_SA_PASSWORD"; exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -Q "$1"' \
  _ "${sql_command}"

docker cp "${container}:${container_path}" "${backup_dir}/${backup_name}"
docker exec "${container}" rm -f -- "${container_path}"
echo "Backup completed: ${backup_dir}/${backup_name}"
