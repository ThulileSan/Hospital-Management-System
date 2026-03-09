# Hospital Management System - Database Setup Guide

## Overview
This guide provides complete instructions for setting up the SQL Server database for the Hospital Management System. Follow these steps for initial setup and future deployments.

## Prerequisites

### Required Software
1. **SQL Server Express** (Database Engine)
   - Download: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Choose "Express" version (free)
   - During installation, select "Basic" installation type

2. **SQL Server Management Studio (SSMS)** 
   - Download: https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms
   - This is the management tool for viewing/managing databases

3. **.NET 8.0 SDK** (for Entity Framework commands)
   - Download: https://dotnet.microsoft.com/download/dotnet/8.0

### Verify Installation
Check if SQL Server Express is installed:
```powershell
Get-Service -Name "*SQL*" | Where-Object {$_.Name -like "*MSSQL*"} | Select-Object Name, Status, DisplayName
```

Expected output should show:
- `MSSQL$SQLEXPRESS` (SQL Server Express service)
- `SQLAgent$SQLEXPRESS` (SQL Server Agent)

## Step-by-Step Database Setup

### Step 1: Start SQL Server Express Service

#### Method 1: Using Windows Services (Recommended)
1. Press `Windows + R`
2. Type `services.msc` and press Enter
3. Find **"SQL Server (SQLEXPRESS)"** in the list
4. Right-click → **"Start"**
5. Verify status shows **"Running"**

#### Method 2: Command Prompt (as Administrator)
```cmd
net start "MSSQL$SQLEXPRESS"
```

#### Method 3: PowerShell (as Administrator)
```powershell
Start-Service -Name "MSSQL`$SQLEXPRESS"
```

### Step 2: Connect Using SQL Server Management Studio

1. **Open SQL Server Management Studio**
2. **Connect to Server Dialog:**
   - **Server type:** Database Engine
   - **Server name:** `.\SQLEXPRESS` or `localhost\SQLEXPRESS`
   - **Authentication:** Windows Authentication
3. **If SSL Certificate Error occurs:**
   - Click **"Options >>"**
   - Go to **"Connection Properties"** tab
   - Check **"Trust server certificate"**
   - Set **"Encrypt connection"** to **"Optional"**
4. **Click "Connect"**

### Step 3: Verify Connection String

Ensure your `appsettings.json` has the correct connection string:

```json
{
  "ConnectionStrings": {
    "HospitalDB": "Server=.\\SQLEXPRESS;Database=HospitalManagement;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true;Connection Timeout=30;Command Timeout=300;"
  }
}
```

**Connection String Components:**
- `Server=.\\SQLEXPRESS` - SQL Server Express instance
- `Database=HospitalManagement` - Database name
- `Integrated Security=true` - Windows Authentication
- `TrustServerCertificate=true` - Bypass SSL certificate validation
- `MultipleActiveResultSets=true` - Allow multiple queries
- `Connection Timeout=30` - Connection timeout in seconds
- `Command Timeout=300` - Command timeout in seconds

### Step 4: Create Database Using Entity Framework

Navigate to your project directory:
```cmd
cd C:\Projects\Telesure\User_inject\Prac\HospitalManagement
```

#### Create Migration (if not exists)
```cmd
dotnet ef migrations add InitialCreate --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

#### Apply Migration to Create Database
```cmd
dotnet ef database update --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

**Expected Output:**
- Build succeeded
- Migration applied successfully
- Database and tables created

### Step 5: Verify Database Creation

#### Using SSMS:
1. In **Object Explorer**, expand your server
2. Expand **"Databases"**
3. You should see **"HospitalManagement"** database
4. Expand it to see tables:
   - Patients
   - Doctors
   - Departments
   - Appointments
   - MedicalRecords
   - Prescriptions
   - AuditLogs

#### Using Command Line:
```cmd
sqlcmd -S .\SQLEXPRESS -E -Q "SELECT name FROM sys.databases WHERE name = 'HospitalManagement'"
```

## Database Schema Overview

### Tables Created:
- **Patients** - Patient information with guardian support for minors
- **Doctors** - Doctor details with department relationships
- **Departments** - Hospital departments with head doctor assignments
- **Appointments** - Appointment scheduling with conflict detection
- **MedicalRecords** - Patient visit records with vital signs
- **Prescriptions** - Medication prescriptions linked to medical records
- **AuditLogs** - Change tracking for compliance

### Key Relationships:
- Patient 1-to-many Appointments
- Doctor 1-to-many Appointments
- Department 1-to-many Doctors
- MedicalRecord 1-to-many Prescriptions
- Appointment 1-to-1 MedicalRecord (optional)

## Troubleshooting Common Issues

### Issue 1: "Server not found or was not accessible"
**Cause:** SQL Server Express service is not running
**Solution:** Start the service using Step 1 methods above

### Issue 2: "Certificate chain was issued by an authority that is not trusted"
**Cause:** SSL certificate validation failing
**Solution:** 
- In SSMS connection dialog, check "Trust server certificate"
- Set "Encrypt connection" to "Optional"

### Issue 3: "Login failed for user"
**Cause:** Authentication issues
**Solution:** 
- Use Windows Authentication
- Ensure you're running as a user with SQL Server access
- Try running SSMS as Administrator

### Issue 4: "Database does not exist"
**Cause:** Migration not applied
**Solution:** Run the Entity Framework update command:
```cmd
dotnet ef database update --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

### Issue 5: Build errors during migration
**Cause:** Missing packages or project references
**Solution:** 
1. Restore packages: `dotnet restore`
2. Build solution: `dotnet build`
3. Check project references are correct

## Entity Framework Commands Reference

### Common Commands:

#### Add New Migration:
```cmd
dotnet ef migrations add [MigrationName] --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

#### Update Database:
```cmd
dotnet ef database update --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

#### Remove Last Migration:
```cmd
dotnet ef migrations remove --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

#### List Migrations:
```cmd
dotnet ef migrations list --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

#### Generate SQL Script:
```cmd
dotnet ef migrations script --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

#### Drop Database:
```cmd
dotnet ef database drop --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

## Production Deployment Notes

### For Production Environment:
1. **Use Full SQL Server** instead of Express for better performance
2. **Update Connection String** to point to production server:
   ```json
   "HospitalDB": "Server=ProductionServer;Database=HospitalManagement;User Id=AppUser;Password=SecurePassword;TrustServerCertificate=true;"
   ```
3. **Use SQL Authentication** instead of Windows Authentication
4. **Enable SSL** with proper certificates
5. **Set up Database Backups**
6. **Configure Firewall Rules** for database access

### Security Considerations:
- Store connection strings in secure configuration (Azure Key Vault, etc.)
- Use least privilege database accounts
- Enable SQL Server audit logging
- Regular security updates
- Network isolation for database servers

## Maintenance Commands

### Start SQL Server Express (if stopped):
```cmd
net start "MSSQL$SQLEXPRESS"
```

### Stop SQL Server Express:
```cmd
net stop "MSSQL$SQLEXPRESS"
```

### Check Service Status:
```powershell
Get-Service -Name "MSSQL`$SQLEXPRESS"
```

### Backup Database:
```sql
BACKUP DATABASE HospitalManagement 
TO DISK = 'C:\Backup\HospitalManagement.bak'
```

### Restore Database:
```sql
RESTORE DATABASE HospitalManagement 
FROM DISK = 'C:\Backup\HospitalManagement.bak'
```

## Quick Setup Checklist

- [ ] SQL Server Express installed and running
- [ ] SQL Server Management Studio installed
- [ ] .NET 8.0 SDK installed
- [ ] Can connect to `.\SQLEXPRESS` via SSMS
- [ ] Connection string configured correctly
- [ ] Entity Framework migrations applied
- [ ] Database and tables visible in SSMS
- [ ] Application can connect to database

## Support and Resources

- **SQL Server Documentation:** https://docs.microsoft.com/en-us/sql/
- **Entity Framework Core Documentation:** https://docs.microsoft.com/en-us/ef/core/
- **SSMS Documentation:** https://docs.microsoft.com/en-us/sql/ssms/
- **Connection String Reference:** https://www.connectionstrings.com/sql-server/

---

**Last Updated:** March 2026  
**Project:** Hospital Management System  
**Database:** SQL Server Express with Entity Framework Core
