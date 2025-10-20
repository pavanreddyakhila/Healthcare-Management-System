# Healthcare Management System Deployment Guide

## 1. Backend (ASP.NET Core Web API)

1. Open `Healthcare.API` in Visual Studio.
2. Right-click project → Publish → Azure → Azure App Service → Create New → Deploy.
3. Configure **Connection String** in Azure portal to point to Azure SQL Database.
4. Update `appsettings.json` if necessary with production JWT key.

## 2. Database

1. Create **Azure SQL Database**.
2. Run `HealthcareDB.sql` in Azure SQL Query Editor.
3. Ensure backend connection string points to Azure SQL server.

## 3. Frontend (Angular)

1. Build production:
   ```bash
   ng build --prod
   ```
