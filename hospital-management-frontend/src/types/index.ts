// ── Enums (values match C# backend exactly — all start at 1)
export enum Gender {
  Male = 1,
  Female = 2,
  Other = 3,
}

export enum AppointmentStatus {
  Scheduled = 1,
  Completed = 2,
  Cancelled = 3,
  NoShow = 4,
}

export enum BloodType {
  APositive = 1,
  ANegative = 2,
  BPositive = 3,
  BNegative = 4,
  ABPositive = 5,
  ABNegative = 6,
  OPositive = 7,
  ONegative = 8,
  Unknown = 9,
}

// ── Display helpers
export const GenderLabel: Record<Gender, string> = {
  [Gender.Male]: 'Male',
  [Gender.Female]: 'Female',
  [Gender.Other]: 'Other',
};

export const BloodTypeLabel: Record<BloodType, string> = {
  [BloodType.APositive]: 'A+',
  [BloodType.ANegative]: 'A-',
  [BloodType.BPositive]: 'B+',
  [BloodType.BNegative]: 'B-',
  [BloodType.ABPositive]: 'AB+',
  [BloodType.ABNegative]: 'AB-',
  [BloodType.OPositive]: 'O+',
  [BloodType.ONegative]: 'O-',
  [BloodType.Unknown]: 'Unknown',
};

export const AppointmentStatusLabel: Record<AppointmentStatus, string> = {
  [AppointmentStatus.Scheduled]: 'Scheduled',
  [AppointmentStatus.Completed]: 'Completed',
  [AppointmentStatus.Cancelled]: 'Cancelled',
  [AppointmentStatus.NoShow]: 'No Show',
};

// ── Patient DTOs
export interface PatientDto {
  patientId: number;
  uniqueId: string;
  firstName: string;
  lastName: string;
  fullName: string;
  dateOfBirth: string;
  age: number;
  gender: Gender;
  phone?: string;
  email?: string;
  address?: string;
  bloodType?: BloodType;
  allergies?: string;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  emergencyContactRelationship?: string;
  guardianName?: string;
  guardianPhone?: string;
  guardianRelationship?: string;
  requiresGuardian: boolean;
  registrationDate: string;
  isActive: boolean;
}

export interface PatientAddDto {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: Gender;
  phone?: string;
  email?: string;
  address?: string;
  bloodType?: BloodType;
  allergies?: string;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  emergencyContactRelationship?: string;
  guardianName?: string;
  guardianPhone?: string;
  guardianRelationship?: string;
}

export interface PatientUpdateDto extends PatientAddDto {
  isActive: boolean;
}

export interface PatientSearchDto {
  firstName?: string;
  lastName?: string;
  phone?: string;
  email?: string;
  dateOfBirth?: string;
  searchTerm?: string;
}

// ── Doctor DTOs
export interface DoctorDto {
  doctorId: number;
  uniqueId: string;
  departmentId: number;
  departmentName: string;
  firstName: string;
  lastName: string;
  fullName: string;
  displayName: string;
  licenseNumber: string;
  specialization?: string;
  phone?: string;
  email?: string;
  workingHoursStart: string;
  workingHoursEnd: string;
  maxDailyAppointments: number;
  isAvailable: boolean;
  hireDate: string;
  createdDate: string;
  isActive: boolean;
}

export interface DoctorAddDto {
  departmentId: number;
  firstName: string;
  lastName: string;
  licenseNumber: string;
  specialization?: string;
  phone?: string;
  email?: string;
  workingHoursStart: string;
  workingHoursEnd: string;
  maxDailyAppointments: number;
  hireDate: string;
}

export interface DoctorUpdateDto {
  departmentId: number;
  firstName: string;
  lastName: string;
  specialization?: string;
  phone?: string;
  email?: string;
  workingHoursStart: string;
  workingHoursEnd: string;
  maxDailyAppointments: number;
  isAvailable: boolean;
  isActive: boolean;
}

// ── Appointment DTOs
export interface AppointmentDto {
  appointmentId: number;
  patientId: number;
  patientName: string;
  doctorId: number;
  doctorName: string;
  appointmentDateTime: string;
  endDateTime: string;
  duration: number;
  status: AppointmentStatus;
  reason?: string;
  notes?: string;
  createdDate: string;
  updatedDate?: string;
  canBeCancelled: boolean;
  isUpcoming: boolean;
}

export interface AppointmentAddDto {
  patientId: number;
  doctorId: number;
  appointmentDateTime: string;
  duration: number;
  reason?: string;
  notes?: string;
}

export interface AppointmentUpdateDto {
  appointmentDateTime: string;
  duration: number;
  status: AppointmentStatus;
  reason?: string;
  notes?: string;
}

// ── Medical Record DTOs
export interface MedicalRecordDto {
  recordId: number;
  patientId: number;
  patientName: string;
  doctorId: number;
  doctorName: string;
  appointmentId?: number;
  visitDate: string;
  diagnosis: string;
  treatment: string;
  notes: string;
  height?: number;
  weight?: number;
  temperature?: number;
  bloodPressure?: string;
  heartRate?: number;
  createdDate: string;
  prescriptionCount: number;
}

export interface MedicalRecordAddDto {
  patientId: number;
  doctorId: number;
  appointmentId?: number;
  visitDate: string;
  diagnosis: string;
  treatment: string;
  notes: string;
  height?: number;
  weight?: number;
  temperature?: number;
  bloodPressure?: string;
  heartRate?: number;
}

// ── Department DTOs
export interface DepartmentDto {
  departmentId: number;
  name: string;
  description: string;
  location: string;
  headDoctorId?: number;
  headDoctorName?: string;
  isActive: boolean;
  createdDate: string;
  doctorCount: number;
}

export interface DepartmentAddDto {
  name: string;
  description: string;
  location: string;
  headDoctorId?: number;
}

// ── API response wrapper (for POST /appointments, POST /patients)
export interface ApiResponse<T> {
  message: string;
  data: T;
}
