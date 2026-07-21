import type {
  PatientDto, PatientAddDto, PatientUpdateDto, PatientSearchDto,
  DoctorDto, DoctorAddDto, DoctorUpdateDto,
  AppointmentDto, AppointmentAddDto, AppointmentUpdateDto,
  MedicalRecordDto, MedicalRecordAddDto,
  DepartmentDto, DepartmentAddDto,
  ApiResponse,
} from '@/types';

const BASE = process.env.NEXT_PUBLIC_API_URL;

class ApiError extends Error {
  constructor(public status: number, message: string) {
    super(message);
    this.name = 'ApiError';
  }
}

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  });
  if (!res.ok) {
    let message = `Request failed (${res.status})`;
    try {
      const body = await res.json();
      message = body?.message ?? body?.title ?? message;
    } catch {}
    throw new ApiError(res.status, message);
  }
  if (res.status === 204) return undefined as T;
  return res.json();
}

// ── Patients
export const addPatient = (dto: PatientAddDto) =>
  request<ApiResponse<PatientDto>>('/patients', { method: 'POST', body: JSON.stringify(dto) });

export const updatePatient = (id: number, dto: PatientUpdateDto) =>
  request<ApiResponse<PatientDto>>(`/patients/${id}`, { method: 'PUT', body: JSON.stringify(dto) });

export const getPatientById = (id: number) =>
  request<PatientDto>(`/patients/${id}`);

export const searchPatients = (params: PatientSearchDto) => {
  const qs = new URLSearchParams(
    Object.entries(params).filter(([, v]) => v !== undefined && v !== '').map(([k, v]) => [k, String(v)])
  ).toString();
  return request<PatientDto[]>(`/patients/search${qs ? `?${qs}` : ''}`);
};

// ── Doctors
export const getAllDoctors = () =>
  request<DoctorDto[]>('/doctors');

export const getDoctorById = (id: number) =>
  request<DoctorDto>(`/doctors/${id}`);

export const getDoctorsByDepartment = (departmentId: number) =>
  request<DoctorDto[]>(`/doctors/department/${departmentId}`);

export const getAvailableDoctors = () =>
  request<DoctorDto[]>('/doctors/available');

export const addDoctor = (dto: DoctorAddDto) =>
  request<DoctorDto>('/doctors', { method: 'POST', body: JSON.stringify(dto) });

export const updateDoctor = (id: number, dto: DoctorUpdateDto) =>
  request<DoctorDto>(`/doctors/${id}`, { method: 'PUT', body: JSON.stringify(dto) });

// ── Appointments
export const scheduleAppointment = (dto: AppointmentAddDto) =>
  request<ApiResponse<AppointmentDto>>('/appointments', { method: 'POST', body: JSON.stringify(dto) });

export const updateAppointment = (id: number, dto: AppointmentUpdateDto) =>
  request<ApiResponse<AppointmentDto>>(`/appointments/${id}`, { method: 'PUT', body: JSON.stringify(dto) });

// ── Medical Records
export const getPatientMedicalRecords = (patientId: number) =>
  request<MedicalRecordDto[]>(`/medicalrecords/patient/${patientId}`);

export const getDoctorMedicalRecords = (doctorId: number) =>
  request<MedicalRecordDto[]>(`/medicalrecords/doctor/${doctorId}`);

export const getMedicalRecordByAppointment = (appointmentId: number) =>
  request<MedicalRecordDto>(`/medicalrecords/appointment/${appointmentId}`);

export const getMedicalRecordById = (id: number) =>
  request<MedicalRecordDto>(`/medicalrecords/${id}`);

export const addMedicalRecord = (dto: MedicalRecordAddDto) =>
  request<MedicalRecordDto>('/medicalrecords', { method: 'POST', body: JSON.stringify(dto) });

// ── Departments
export const getAllDepartments = () =>
  request<DepartmentDto[]>('/departments');

export const getActiveDepartments = () =>
  request<DepartmentDto[]>('/departments/active');

export const getDepartmentById = (id: number) =>
  request<DepartmentDto>(`/departments/${id}`);

export const addDepartment = (dto: DepartmentAddDto) =>
  request<DepartmentDto>('/departments', { method: 'POST', body: JSON.stringify(dto) });

export { ApiError };
