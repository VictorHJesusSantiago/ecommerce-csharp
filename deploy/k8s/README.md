# Kubernetes deployment prerequisites

The application uses SQL Server. The old PostgreSQL StatefulSet was removed because it could not satisfy the configured EF Core SQL Server provider. Provision SQL Server, Redis, and RabbitMQ before applying the workloads.

Create `.env.k8s` from `.env.k8s.example`. Use a least-privilege SQL Server connection string with `Encrypt=True;TrustServerCertificate=False`; the SQL Server certificate must be issued by a CA trusted by the API container and match the hostname in the connection string. Set `cors-allowed-origin` to the exact storefront origin. Then apply `namespace.yaml`, run `bash deploy/k8s/create-secret.sh`, and apply the remaining manifests. The script pipes the generated Secret directly to `kubectl` and does not write Secret YAML to disk.

Use a JWT signing secret of at least 32 bytes. Never commit `.env.k8s` or Secret output. The application currently returns 501 for login, payment, and webhook operations that have no real credential or provider implementation.
