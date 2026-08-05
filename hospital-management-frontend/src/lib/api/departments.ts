import type { DepartmentDto, DepartmentAddDto } from '@/types';
import { request } from './_request';

export const getAllDepartments = () =>
  request<DepartmentDto[]>('/departments');

export const getActiveDepartments = () =>
  request<DepartmentDto[]>('/departments/active');

export const getDepartmentById = (id: number) =>
  request<DepartmentDto>(`/departments/${id}`);

export const addDepartment = (dto: DepartmentAddDto) =>
  request<DepartmentDto>('/departments', {
    method: 'POST',
    body: JSON.stringify(dto),
  });
