import type { AppointmentDto, AppointmentAddDto, AppointmentUpdateDto, ApiResponse } from '@/types';
import { request } from './_request';

export const scheduleAppointment = (dto: AppointmentAddDto) =>
  request<ApiResponse<AppointmentDto>>('/appointments', {
    method: 'POST',
    body: JSON.stringify(dto),
  });

export const updateAppointment = (id: number, dto: AppointmentUpdateDto) =>
  request<ApiResponse<AppointmentDto>>(`/appointments/${id}`, {
    method: 'PUT',
    body: JSON.stringify(dto),
  });
