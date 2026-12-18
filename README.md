# Invoice viewer

The browser page lives in `frontend`. The ASP.NET Core API and MySQL setup live in `backend`.

## API

```bash
cd backend
dotnet run
```

Swagger: http://localhost:5080/swagger

The default connection string is in `backend/appsettings.json` and points at `127.0.0.1:3306`. Override it with `ConnectionStrings__Default` if MySQL is on another host or port. The API creates the tables and seed data on startup. `backend/init.sql` is the same schema for Docker.

Create the database user first:

```sql
CREATE DATABASE IF NOT EXISTS invoice_db;
CREATE USER IF NOT EXISTS 'invoice_app'@'%' IDENTIFIED BY 'InvoiceApp_123';
GRANT ALL PRIVILEGES ON invoice_db.* TO 'invoice_app'@'%';
FLUSH PRIVILEGES;
```

## UI

`frontend/config.js` sets the API address:

```javascript
window.INVOICE_API_BASE = "http://localhost:5080";
```

Serve the `frontend` folder with any static file server and open `index.html`.

## Docker

From the repository root:

```bash
docker compose up --build
```

Swagger: http://localhost:8080/swagger
