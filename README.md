# Invoice viewer

ASP.NET Core app that reads an invoice from MySQL and shows it in the browser. Swagger documents the API.

## Run with Docker

```bash
docker compose up --build
```

- UI: http://localhost:8080
- Swagger: http://localhost:8080/swagger

## Run locally

1. Start MySQL and create the database and user:

```sql
CREATE DATABASE IF NOT EXISTS invoice_db;
CREATE USER IF NOT EXISTS 'invoice_app'@'%' IDENTIFIED BY 'InvoiceApp_123';
GRANT ALL PRIVILEGES ON invoice_db.* TO 'invoice_app'@'%';
FLUSH PRIVILEGES;
```

2. Apply `init.sql` (the app also creates the tables and seed data on startup).

3. Start the site:

```bash
dotnet run
```

- UI: http://localhost:5080
- Swagger: http://localhost:5080/swagger

The default connection string is in `appsettings.json` and points at `127.0.0.1:3306`. Override it with `ConnectionStrings__Default` if MySQL is on another host or port.
