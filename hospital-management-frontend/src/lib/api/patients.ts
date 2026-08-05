import type { PatientDto, PatientAddDto, PatientUpdateDto, PatientSearchDto, ApiResponse } from '@/types';
import { request } from './_request';

function stripEmptyStrings<T extends object>(obj: T): Partial<T> {
  const cleaned: Record<string, unknown> = {};
  for (const [key, value] of Object.entries(obj)) {
    if (value !== '') cleaned[key] = value;
  }
  return cleaned as Partial<T>;
}

export const addPatient = (dto: PatientAddDto) =>
  request<ApiResponse<PatientDto>>('/patients', {
    method: 'POST',
    body: JSON.stringify(stripEmptyStrings(dto)),
  });

export const updatePatient = (id: number, dto: PatientUpdateDto) =>
  request<ApiResponse<PatientDto>>(`/patients/${id}`, {
    method: 'PUT',
    body: JSON.stringify(stripEmptyStrings(dto)),
  });

export const getPatientById = (id: number) =>
  request<PatientDto>(`/patients/${id}`);

export const searchPatients = (params: PatientSearchDto) => {
  const qs = new URLSearchParams(
    Object.entries(params)
      .filter(([, v]) => v !== undefined && v !== '')
      .map(([k, v]) => [k, String(v)])
  ).toString();
  return request<PatientDto[]>(`/patients/search${qs ? `?${qs}` : ''}`);
};

export const getPatientAiSummary = (id: number) =>
  request<{ summary: string }>(`/patients/${id}/ai-summary`);
