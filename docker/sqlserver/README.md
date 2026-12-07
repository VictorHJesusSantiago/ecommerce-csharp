# Staging SQL Server TLS files

The staging Compose stack requires `SQLSERVER_TLS_CERT_PATH` and `SQLSERVER_TLS_KEY_PATH` to point to a PEM certificate and private key. The certificate must be issued by a CA trusted by the API and Web containers and include `sqlserver` as a subject alternative name. Set the private key and certificate permissions so only the SQL Server container identity can read them. `mssql.conf` forces TLS; the clients set `Encrypt=True;TrustServerCertificate=False`.

For development only, `docker-compose.yml` binds services to loopback and trusts the local SQL Server certificate. Do not use that development setting for staging or production.
