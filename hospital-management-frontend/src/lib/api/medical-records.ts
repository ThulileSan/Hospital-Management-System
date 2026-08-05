import type { MedicalRecordDto, MedicalRecordAddDto } from '@/types';
import { request } from './_request';

export const getPatientMedicalRecords = (patientId: number) =>
  request<MedicalRecordDto[]>(`/medicalrecords/patient/${patientId}`);

export const getDoctorMedicalRecords = (doctorId: number) =>
  request<MedicalRecordDto[]>(`/medicalrecords/doctor/${doctorId}`);

export const getMedicalRecordByAppointment = (appointmentId: number) =>
  request<MedicalRecordDto>(`/medicalrecords/appointment/${appointmentId}`);

export const getMedicalRecordById = (id: number) =>
  request<MedicalRecordDto>(`/medicalrecords/${id}`);

export const addMedicalRecord = (dto: MedicalRecordAddDto) =>
  request<MedicalRecordDto>('/medicalrecords', {
    method: 'POST',
    body: JSON.stringify(dto),
  });
