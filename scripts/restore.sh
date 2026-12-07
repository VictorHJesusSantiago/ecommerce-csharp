#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 1 || ! -f "$1" ]]; then
  echo "Usage: $0 <SQL-Server .bak file>" >&2
  exit 1
fi

backup_file="$1"
backup_name="$(basename -- "${backup_file}")"
if [[ ! "${backup_name}" =~ ^[A-Za-z0-9._-]+\.bak$ ]]; then
  echo "The backup filename must contain only letters, digits, dots, underscores, or hyphens and end in .bak." >&2
  exit 1
fi

container="${SQLSERVER_CONTAINER:-ecommerce-sqlserver}"
database="${SQLSERVER_DATABASE:-EcommerceDb}"
if [[ ! "${database}" =~ ^[A-Za-z0-9_-]+$ ]]; then
  echo "SQLSERVER_DATABASE must contain only letters, digits, hyphens, or underscores." >&2
  exit 1
fi

read -r -p "This will replace database '${database}' in '${container}'. Continue? [y/N] " confirmation
if [[ "${confirmation}" != "y" && "${confirmation}" != "Y" ]]; then
  echo "Restore cancelled."
  exit 0
fi

container_path="/var/opt/mssql/${backup_name}"
docker cp "${backup_file}" "${container}:${container_path}"
docker exec "${container}" chown mssql:mssql "${container_path}"

sql_command="ALTER DATABASE [${database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE [${database}] FROM DISK = N'${container_path}' WITH REPLACE, RECOVERY; ALTER DATABASE [${database}] SET MULTI_USER;"
docker exec "${container}" /bin/bash -c \
  'export SQLCMDPASSWORD="$MSSQL_SA_PASSWORD"; exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -Q "$1"' \
  _ "${sql_command}"

docker exec "${container}" rm -f -- "${container_path}"
echo "Database restore completed."
