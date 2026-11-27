# Deployment Guide (MonsterASP.NET)

This document explains how `AuthCrudApi` is prepared and deployed to MonsterASP.NET (`https://gabrnasser.runasp.net`) without exposing secrets in source control.

## 1. Secrets & Configuration Hygiene

- `deploy.txt` and `appsettings.Production.json` are excluded in `.gitignore` and must never be committed.
- Production settings are written only to the published artifact (`appsettings.Production.json`) or environment variables:
  - `ConnectionStrings:DefaultConnection` uses the **Local access** database host (`db83302.databaseasp.net`) because the deployed app runs inside MonsterASP.NET's network.
  - `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, and `Jwt:ExpiryMinutes` are configured in `appsettings.Production.json`.
- `web.config` configures `AspNetCoreModuleV2` (`hostingModel="inprocess"`) and sets `ASPNETCORE_ENVIRONMENT=Production`.

## 2. Database Migrations (Remote Access)

From your local workstation (with Remote access enabled on MonsterASP.NET):

```powershell
# Apply migrations directly to the remote database using Remote access host
dotnet ef database update --connection "Server=<DB_HOST_REMOTE_ACCESS>,<DB_PORT>;Database=<DB_NAME>;User Id=<DB_USER>;Password=<DB_PASSWORD>;Encrypt=True;TrustServerCertificate=True;"
```

If direct remote connection is blocked by a firewall, generate an idempotent SQL script and execute it in the MonsterASP.NET **Run T-SQL** control panel page:

```powershell
dotnet ef migrations script --idempotent -o schema.sql
```

## 3. Publish & Upload via FTP

```powershell
dotnet publish -c Release -o ./publish
```

Copy `appsettings.Production.json` (containing the Local access connection string and production `Jwt` settings) into `./publish/`, then upload the contents of `./publish/` to `/wwwroot` via FTP.

## 4. Post-Deployment Security Checklist

1. Verify `https://gabrnasser.runasp.net/`, `/health`, `/swagger`, and full auth + CRUD flows.
2. Disable **Remote access** for the SQL Server database in the MonsterASP.NET panel once migrations are complete.
3. Rotate FTP, database, and `Jwt:Key` credentials after grading/submission.
