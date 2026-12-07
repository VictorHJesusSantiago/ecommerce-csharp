#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
secret_env_file="${K8S_SECRET_ENV_FILE:-${script_dir}/.env.k8s}"
namespace="${K8S_NAMESPACE:-ecommerce}"

if [[ ! -f "${secret_env_file}" ]]; then
  echo "Secret input file not found: ${secret_env_file}" >&2
  echo "Copy .env.k8s.example to .env.k8s and replace every placeholder." >&2
  exit 1
fi

if grep -q 'REPLACE_ME\|REPLACE_WITH_' "${secret_env_file}"; then
  echo "Replace all placeholder values in ${secret_env_file} before continuing." >&2
  exit 1
fi

for key in db-connection-string jwt-secret-key cors-allowed-origin redis-connection-string redis-password rabbitmq-user rabbitmq-password; do
  if ! grep -q "^${key}=.*[^[:space:]]" "${secret_env_file}"; then
    echo "Missing or empty secret value: ${key}" >&2
    exit 1
  fi
done

kubectl create secret generic ecommerce-secrets \
  --namespace "${namespace}" \
  --from-env-file="${secret_env_file}" \
  --dry-run=client -o yaml |
  kubectl apply -f -
