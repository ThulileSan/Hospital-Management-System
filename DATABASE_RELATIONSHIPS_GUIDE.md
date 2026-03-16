# Hospital Management System - Database Relationships Guide

## Overview
This document explains how the Hospital Management System database is connected, the relationships between entities, and how Entity Framework Core manages these connections.

## Database Connection Configuration

### Connection String Setup
The database connection is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "HospitalDB": "Server=.\\SQLEXPRESS;Database=HospitalManagement;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true;Connection Timeout=30;Command Timeout=300;"
  }
}
```

### Entity Framework Configuration
The database context is registered in `Program.cs` through the Infrastructure extension:

```csharp
builder.Services.InfrastructureExtension(builder.Configuration);
```

Which calls the infrastructure configuration in `InfrastructureExtensions.cs`:

```csharp
public static IServiceCollection InfrastructureExtension(this IServiceCollection services, IConfiguration configuration)
{
    services.AddDbContext<HospitalContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("HospitalDB")));
    
    // Repository registrations...
}
```

## Entity Relationship Diagram (ERD)

```
┌─────────────────┐       ┌─────────────────┐       ┌─────────────────┐
│   Departments   │◄──────┤     Doctors     │──────►│   Appointments  │
│                 │       │                 │       │                 │
│ DepartmentId(PK)│       │ DoctorId(PK)    │       │ AppointmentId(PK)│
│ Name            │       │ DepartmentId(FK)│       │ PatientId(FK)   │
│ Description     │       │ FirstName       │       │ DoctorId(FK)    │
│ Location        │       │ LastName        │       │ DateTime        │
│ HeadDoctorId(FK)│       │ LicenseNumber   │       │ Status          │
│ IsActive        │       │ Specialization  │       │ Duration        │
└─────────────────┘       │ WorkingHours    │       └─────────────────┘
                          │ IsActive        │                │
                          └─────────────────┘                │
                                    │                        │
                                    │                        │
                          ┌─────────────────┐                │
                          │ MedicalRecords  │◄───────────────┘
                          │                 │
                          │ RecordId(PK)    │
                          │ PatientId(FK)   │
                          │ DoctorId(FK)    │
                          │ AppointmentId(FK)│
                          │ Diagnosis       │
                          │ Treatment       │
                          │ VitalSigns      │
                          └─────────────────┘
                                    │
                                    │ 1:Many
                                    ▼
                          ┌─────────────────┐
                          │  Prescriptions  │
                          │                 │
                          │ PrescriptionId(PK)│
                          │ MedicalRecordId(FK)│
                          │ MedicationName  │
                          │ Dosage          │
                          │ Frequency       │
                          │ Duration        │
                          │ RefillStatus    │
                          └─────────────────┘

┌─────────────────┐
│    Patients     │
│                 │
│ PatientId(PK)   │
│ UniqueId        │
│ FirstName       │
│ LastName        │
│ DateOfBirth     │
│ Gender          │
│ Phone           │
│ Email           │
│ Address         │
│ BloodType       │
│ GuardianInfo    │
│ IsActive        │
└─────────────────┘
         │
         │ 1:Many
         ▼
┌─────────────────┐
│   Appointments  │
│ (shown above)   │
└─────────────────┘

┌─────────────────┐
│   AuditLogs     │
│                 │
│ AuditLogId(PK)  │
│ EntityName      │
│ EntityId        │
│ Action          │
│ OldValues       │
│ NewValues       │
│ PerformedBy     │
│ PerformedAt     │
└─────────────────┘
```

## Entity Relationships Detailed

### 1. Department ↔ Doctor (One-to-Many)
**Relationship**: One Department can have many Doctors
**Foreign Key**: `Doctor.DepartmentId` → `Department.DepartmentId`

```csharp
// In HospitalContext.cs
modelBuilder.Entity<Doctor>()
    .HasOne(d => d.Department)
    .WithMany(dept => dept.Doctors)
    .HasForeignKey(d => d.DepartmentId)
    .OnDelete(DeleteBehavior.Restrict);
```

**Business Rules**:
- Every doctor must belong to exactly one department
- Departments can exist without doctors
- Deleting a department is restricted if it has doctors

### 2. Department ↔ Head Doctor (One-to-One Optional)
**Relationship**: One Department can have one Head Doctor (optional)
**Foreign Key**: `Department.HeadDoctorId` → `Doctor.DoctorId`

```csharp
modelBuilder.Entity<Department>()
    .HasOne<Doctor>()
    .WithOne()
    .HasForeignKey<Department>(d => d.HeadDoctorId)
    .OnDelete(DeleteBehavior.SetNull);
```

### 3. Patient ↔ Appointment (One-to-Many)
**Relationship**: One Patient can have many Appointments
**Foreign Key**: `Appointment.PatientId` → `Patient.PatientId`

```csharp
modelBuilder.Entity<Appointment>()
    .HasOne(a => a.Patient)
    .WithMany(p => p.Appointments)
    .HasForeignKey(a => a.PatientId)
    .OnDelete(DeleteBehavior.Cascade);
```

**Business Rules**:
- Every appointment must have exactly one patient
- Patients can have multiple appointments
- Deleting a patient cascades to delete their appointments

### 4. Doctor ↔ Appointment (One-to-Many)
**Relationship**: One Doctor can have many Appointments
**Foreign Key**: `Appointment.DoctorId` → `Doctor.DoctorId`

```csharp
modelBuilder.Entity<Appointment>()
    .HasOne(a => a.Doctor)
    .WithMany(d => d.Appointments)
    .HasForeignKey(a => a.DoctorId)
    .OnDelete(DeleteBehavior.Restrict);
```

**Business Rules**:
- Every appointment must have exactly one doctor
- Doctors can have multiple appointments
- Deleting a doctor is restricted if they have appointments

### 5. Appointment ↔ Medical Record (One-to-One Optional)
**Relationship**: One Appointment can have one Medical Record (optional)
**Foreign Key**: `MedicalRecord.AppointmentId` → `Appointment.AppointmentId`

```csharp
modelBuilder.Entity<MedicalRecord>()
    .HasOne(mr => mr.Appointment)
    .WithOne()
    .HasForeignKey<MedicalRecord>(mr => mr.AppointmentId)
    .OnDelete(DeleteBehavior.SetNull);
```

**Business Rules**:
- Medical records are created after appointment completion
- Not all appointments require medical records
- Appointments can exist without medical records

### 6. Patient ↔ Medical Record (One-to-Many)
**Relationship**: One Patient can have many Medical Records
**Foreign Key**: `MedicalRecord.PatientId` → `Patient.PatientId`

```csharp
modelBuilder.Entity<MedicalRecord>()
    .HasOne(mr => mr.Patient)
    .WithMany(p => p.MedicalRecords)
    .HasForeignKey(mr => mr.PatientId)
    .OnDelete(DeleteBehavior.Cascade);
```

### 7. Doctor ↔ Medical Record (One-to-Many)
**Relationship**: One Doctor can create many Medical Records
**Foreign Key**: `MedicalRecord.DoctorId` → `Doctor.DoctorId`

```csharp
modelBuilder.Entity<MedicalRecord>()
    .HasOne(mr => mr.Doctor)
    .WithMany(d => d.MedicalRecords)
    .HasForeignKey(mr => mr.DoctorId)
    .OnDelete(DeleteBehavior.Restrict);
```

### 8. Medical Record ↔ Prescription (One-to-Many)
**Relationship**: One Medical Record can have many Prescriptions
**Foreign Key**: `Prescription.MedicalRecordId` → `MedicalRecord.RecordId`

```csharp
modelBuilder.Entity<Prescription>()
    .HasOne(p => p.MedicalRecord)
    .WithMany(mr => mr.Prescriptions)
    .HasForeignKey(p => p.MedicalRecordId)
    .OnDelete(DeleteBehavior.Cascade);
```

**Business Rules**:
- Prescriptions are always linked to a medical record
- Medical records can have multiple prescriptions
- Deleting a medical record cascades to delete prescriptions

## Database Indexes and Constraints

### Primary Keys
- All entities have auto-incrementing integer primary keys
- Additional unique identifiers (GUIDs) for external references

### Unique Constraints
```csharp
// Patient email must be unique (if provided)
modelBuilder.Entity<Patient>()
    .HasIndex(p => p.Email)
    .IsUnique()
    .HasFilter("[Email] IS NOT NULL");

// Doctor license number must be unique
modelBuilder.Entity<Doctor>()
    .HasIndex(d => d.LicenseNumber)
    .IsUnique();

// Department name must be unique
modelBuilder.Entity<Department>()
    .HasIndex(d => d.Name)
    .IsUnique();
```

### Performance Indexes
```csharp
// Appointment date/time index for scheduling queries
modelBuilder.Entity<Appointment>()
    .HasIndex(a => a.AppointmentDateTime);

// Patient search indexes
modelBuilder.Entity<Patient>()
    .HasIndex(p => new { p.FirstName, p.LastName });

// Doctor department lookup
modelBuilder.Entity<Doctor>()
    .HasIndex(d => d.DepartmentId);
```

## Value Objects and Complex Types

### Guardian Information
For patients under 18, guardian information is stored as a value object:

```csharp
modelBuilder.Entity<Patient>()
    .OwnsOne(p => p.GuardianInfo, guardian =>
    {
        guardian.Property(g => g.GuardianName).HasMaxLength(200);
        guardian.Property(g => g.GuardianPhone).HasMaxLength(20);
        guardian.Property(g => g.Relationship).HasMaxLength(50);
    });
```

## Data Access Patterns

### Repository Pattern Implementation
Each entity has a dedicated repository implementing common CRUD operations:

```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
```

### Specialized Repository Methods
Each repository extends the base interface with domain-specific methods:

```csharp
public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient?> GetByUniqueIdAsync(string uniqueId, CancellationToken cancellationToken = default);
    Task<Patient?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<List<Patient>> SearchPatientsAsync(PatientSearchDto searchDto, CancellationToken cancellationToken = default);
}
```

## Connection Management

### DbContext Lifecycle
- **Scoped Lifetime**: One DbContext instance per HTTP request
- **Automatic Disposal**: DbContext is disposed at end of request
- **Connection Pooling**: Entity Framework manages connection pooling automatically

### Transaction Management
```csharp
// Automatic transactions for single operations
await _context.SaveChangesAsync();

// Manual transactions for multiple operations
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    // Multiple operations
    await _context.SaveChangesAsync();
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

## Migration Management

### Creating Migrations
```bash
# Create new migration
dotnet ef migrations add MigrationName --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi

# Update database
dotnet ef database update --project HospitalManagement.Infrastructure --startup-project HospitalManagementApi
```

### Migration Files Location
- **Path**: `HospitalManagement.Infrastructure/Migrations/`
- **Naming**: `YYYYMMDDHHMMSS_MigrationName.cs`

## Business Rule Enforcement

### Database Level Constraints
- Foreign key constraints prevent orphaned records
- Check constraints enforce valid enum values
- Unique constraints prevent duplicate data

### Application Level Validation
- Domain aggregates enforce business rules
- Use cases validate complex business logic
- Repository methods handle data access patterns

## Performance Considerations

### Query Optimization
```csharp
// Include related data to avoid N+1 queries
var appointments = await _context.Appointments
    .Include(a => a.Patient)
    .Include(a => a.Doctor)
        .ThenInclude(d => d.Department)
    .ToListAsync();
```

### Lazy Loading
- **Disabled by default** to prevent unexpected database calls
- **Explicit loading** used when needed
- **Projection queries** for read-only scenarios

## Backup and Recovery

### Database Backup Strategy
- **Full backups**: Weekly
- **Differential backups**: Daily
- **Transaction log backups**: Every 15 minutes
- **Point-in-time recovery**: Available

### Connection Resilience
```csharp
// Connection retry policy
services.AddDbContext<HospitalContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null);
    }));
```

## Security Considerations

### Data Protection
- **Connection strings**: Stored in secure configuration
- **Sensitive data**: Encrypted at rest
- **Access control**: Role-based permissions
- **Audit trail**: All changes logged

### SQL Injection Prevention
- **Parameterized queries**: All database access uses parameters
- **Entity Framework**: Built-in protection against SQL injection
- **Input validation**: All user input validated before database operations

---

**Last Updated**: March 2026  
**Database Version**: SQL Server Express 2022  
**Entity Framework Version**: 8.0.0  
**Project**: Hospital Management System Backend API
