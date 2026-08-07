import { request } from './_request';

export type InteractionSeverity = 'Low' | 'Moderate' | 'High' | 'Critical';
export type OverallRisk = 'None' | 'Low' | 'Moderate' | 'High' | 'Critical' | 'Unknown';

export interface InteractionWarning {
  severity: InteractionSeverity;
  type: string;
  medicationsInvolved: string[];
  description: string;
  recommendation: string;
}

export interface DrugInteractionResult {
  overallRisk: OverallRisk;
  summary: string;
  warnings: InteractionWarning[];
  proposedMedications: string[];
  existingMedications: string[];
  success: boolean;
  error?: string;
}

export const getPatientAiSummary = (id: number) =>
  request<{ summary: string }>(`/patients/${id}/ai-summary`);

export const checkDrugInteractions = (patientId: number, proposedMedications: string[]) =>
  request<DrugInteractionResult>(`/patients/${patientId}/check-interactions`, {
    method: 'POST',
    body: JSON.stringify({ proposedMedications }),
  });
