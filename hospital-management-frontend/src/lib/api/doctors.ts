import type { DoctorDto, DoctorAddDto } from '@/types';
import { request } from './_request';

export const getAllDoctors = () =>
  request<DoctorDto[]>('/doctors');

export const getDoctorById = (id: number) =>
  request<DoctorDto>(`/doctors/${id}`);

export const getDoctorsByDepartment = (departmentId: number) =>
  request<DoctorDto[]>(`/doctors/department/${departmentId}`);

export const getAvailableDoctors = () =>
  request<DoctorDto[]>('/doctors/available');

export const addDoctor = (dto: DoctorAddDto) =>
  request<DoctorDto>('/doctors', {
    method: 'POST',
    body: JSON.stringify(dto),
  });
