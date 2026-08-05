-- Seed data for Hospital Management System
-- 2 departments, 2 doctors, 2 patients, 2 appointments

-- Departments
INSERT INTO Departments (Name, Description, Location, IsActive, CreatedDate)
VALUES
('Cardiology', 'Heart and cardiovascular care', 'Floor 3, Wing A', 1, GETUTCDATE()),
('Pediatrics', 'Medical care for infants and children', 'Floor 2, Wing B', 1, GETUTCDATE());

-- Doctors
INSERT INTO Doctors (UniqueId, DepartmentId, FirstName, LastName, LicenseNumber, Specialization, Phone, Email, WorkingHoursStart, WorkingHoursEnd, MaxDailyAppointments, IsAvailable, HireDate, CreatedDate, IsActive)
VALUES
(NEWID(), 1, 'Thulile', 'Sibiya', 'MED-2024-001', 'Interventional Cardiology', '+27 11 555 0101', 'thulile.sibiya@medicore.co.za', '08:00:00', '17:00:00', 20, 1, '2023-01-15', GETUTCDATE(), 1),
(NEWID(), 2, 'James', 'Mokoena', 'MED-2024-002', 'Pediatric Medicine', '+27 11 555 0102', 'james.mokoena@medicore.co.za', '09:00:00', '16:00:00', 15, 1, '2023-03-20', GETUTCDATE(), 1);

-- Set head doctors
UPDATE Departments SET HeadDoctorId = 1 WHERE DepartmentId = 1;
UPDATE Departments SET HeadDoctorId = 2 WHERE DepartmentId = 2;

-- Patients
INSERT INTO Patients (UniqueId, FirstName, LastName, DateOfBirth, Gender, Phone, Email, Address, BloodType, Allergies, EmergencyContactName, EmergencyContactPhone, EmergencyContactRelationship, RegistrationDate, IsActive)
VALUES
(NEWID(), 'Sarah', 'Nkosi', '1990-05-15', 2, '+27 82 555 0201', 'sarah.nkosi@email.com', '12 Main St, Johannesburg', 7, 'Penicillin', 'John Nkosi', '+27 82 555 0202', 'Spouse', GETUTCDATE(), 1),
(NEWID(), 'Michael', 'Botha', '1985-11-22', 1, '+27 83 555 0301', 'michael.botha@email.com', '45 Oak Ave, Sandton', 1, 'None', 'Lisa Botha', '+27 83 555 0302', 'Spouse', GETUTCDATE(), 1);

-- Appointments (tomorrow)
INSERT INTO Appointments (PatientId, DoctorId, AppointmentDateTime, Duration, Status, Reason, Notes, CreatedDate)
VALUES
(1, 1, DATEADD(hour, 2, DATEADD(day, 1, DATEDIFF(day, 0, GETUTCDATE()))), 30, 1, 'Routine cardiac check-up', 'Patient reports occasional chest pain', GETUTCDATE()),
(2, 2, DATEADD(hour, 4, DATEADD(day, 1, DATEDIFF(day, 0, GETUTCDATE()))), 45, 1, 'Follow-up consultation', 'Annual health review', GETUTCDATE());
