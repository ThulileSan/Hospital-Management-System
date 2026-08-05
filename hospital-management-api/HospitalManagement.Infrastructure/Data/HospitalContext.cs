using Microsoft.EntityFrameworkCore;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Common;

namespace HospitalManagement.Infrastructure.Data
{
    public class HospitalContext : DbContext
    {
        public HospitalContext(DbContextOptions<HospitalContext> options) : base(options) { }

        public virtual DbSet<Patient> Patients { get; set; }
        public virtual DbSet<Doctor> Doctors { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<MedicalRecord> MedicalRecords { get; set; }
        public virtual DbSet<Prescription> Prescriptions { get; set; }
        public virtual DbSet<AuditLog> AuditLogs { get; set; }
        public virtual DbSet<GoogleCalendarToken> GoogleCalendarTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Patient entity
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.PatientId);
                entity.HasIndex(p => p.UniqueId).IsUnique();
                entity.HasIndex(p => p.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
                entity.HasIndex(p => new { p.LastName, p.FirstName }).HasDatabaseName("IX_Patient_Name");
                
                entity.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.LastName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Email).HasMaxLength(255);
                entity.Property(p => p.Phone).HasMaxLength(20);
                entity.Property(p => p.Address).HasMaxLength(500);
                entity.Property(p => p.Allergies).HasMaxLength(1000);
                
                entity.Property(p => p.Gender).HasConversion<string>();
                entity.Property(p => p.BloodType).HasConversion<string>();
            });

            // Configure Doctor entity
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(d => d.DoctorId);
                entity.HasIndex(d => d.UniqueId).IsUnique();
                entity.HasIndex(d => d.LicenseNumber).IsUnique();
                
                entity.Property(d => d.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(d => d.LastName).IsRequired().HasMaxLength(100);
                entity.Property(d => d.LicenseNumber).IsRequired().HasMaxLength(50);
                entity.Property(d => d.Specialization).HasMaxLength(200);
                entity.Property(d => d.Email).HasMaxLength(255);
                entity.Property(d => d.Phone).HasMaxLength(20);

                entity.HasOne(d => d.Department)
                      .WithMany(dept => dept.Doctors)
                      .HasForeignKey(d => d.DepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Department entity
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.DepartmentId);
                entity.Property(d => d.Name).IsRequired().HasMaxLength(200);
                entity.Property(d => d.Description).HasMaxLength(500);
                entity.Property(d => d.Location).HasMaxLength(200);

                entity.HasOne(d => d.HeadDoctor)
                      .WithMany()
                      .HasForeignKey(d => d.HeadDoctorId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Appointment entity
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(a => a.AppointmentId);
                entity.HasIndex(a => new { a.DoctorId, a.AppointmentDateTime }).HasDatabaseName("IX_Appointment_Doctor_DateTime");
                entity.HasIndex(a => new { a.PatientId, a.AppointmentDateTime }).HasDatabaseName("IX_Appointment_Patient_DateTime");

                entity.Property(a => a.Reason).HasMaxLength(500);
                entity.Property(a => a.Notes).HasMaxLength(1000);
                entity.Property(a => a.Status).HasConversion<string>();

                entity.HasOne(a => a.Patient)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(a => a.PatientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Doctor)
                      .WithMany(d => d.Appointments)
                      .HasForeignKey(a => a.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(a => a.GoogleEventId).HasMaxLength(200);
            });

            // Configure MedicalRecord entity
            modelBuilder.Entity<MedicalRecord>(entity =>
            {
                entity.HasKey(mr => mr.RecordId);
                entity.HasIndex(mr => new { mr.PatientId, mr.VisitDate }).HasDatabaseName("IX_MedicalRecord_Patient_Date");

                entity.Property(mr => mr.ChiefComplaint).HasMaxLength(500);
                entity.Property(mr => mr.Diagnosis).HasMaxLength(1000);
                entity.Property(mr => mr.Treatment).HasMaxLength(1000);
                entity.Property(mr => mr.Notes).HasMaxLength(2000);
                entity.Property(mr => mr.VitalSigns).HasMaxLength(500);
                entity.Property(mr => mr.BloodPressure).HasMaxLength(20);
                entity.Property(mr => mr.AmendmentReason).HasMaxLength(500);

                entity.HasOne(mr => mr.Patient)
                      .WithMany(p => p.MedicalRecords)
                      .HasForeignKey(mr => mr.PatientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(mr => mr.Doctor)
                      .WithMany(d => d.MedicalRecords)
                      .HasForeignKey(mr => mr.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(mr => mr.Appointment)
                      .WithOne(a => a.MedicalRecord)
                      .HasForeignKey<MedicalRecord>(mr => mr.AppointmentId)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Prescription entity
            modelBuilder.Entity<Prescription>(entity =>
            {
                entity.HasKey(p => p.PrescriptionId);
                entity.Property(p => p.MedicationName).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Dosage).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Frequency).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Instructions).HasMaxLength(500);
                entity.Property(p => p.RefillStatus).HasConversion<string>();

                entity.HasOne(p => p.MedicalRecord)
                      .WithMany(mr => mr.Prescriptions)
                      .HasForeignKey(p => p.MedicalRecordId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure AuditLog entity
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(al => al.AuditId);
                entity.Property(al => al.EntityName).IsRequired().HasMaxLength(100);
                entity.Property(al => al.EntityId).IsRequired().HasMaxLength(50);
                entity.Property(al => al.Action).IsRequired().HasMaxLength(50);
                entity.Property(al => al.PerformedBy).IsRequired().HasMaxLength(255);
                entity.Property(al => al.IPAddress).HasMaxLength(45);
                entity.Property(al => al.UserAgent).HasMaxLength(500);

                entity.HasIndex(al => new { al.EntityName, al.EntityId }).HasDatabaseName("IX_AuditLog_Entity");
                entity.HasIndex(al => al.PerformedAt).HasDatabaseName("IX_AuditLog_PerformedAt");
            });

            // Configure GoogleCalendarToken entity
            modelBuilder.Entity<GoogleCalendarToken>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.HasIndex(t => t.DoctorId).IsUnique();

                entity.Property(t => t.AccessToken).IsRequired().HasMaxLength(500);
                entity.Property(t => t.RefreshToken).IsRequired().HasMaxLength(500);

                entity.HasOne(t => t.Doctor)
                      .WithOne()
                      .HasForeignKey<GoogleCalendarToken>(t => t.DoctorId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
