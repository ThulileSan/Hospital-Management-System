import { z } from 'zod';

export const medicalRecordAddSchema = z.object({
  patientId: z.number({ message: 'Patient is required' }).min(1, 'Patient ID must be greater than 0'),
  doctorId: z.number({ message: 'Doctor is required' }).min(1, 'Doctor ID must be greater than 0'),
  appointmentId: z.number().min(1).optional(),
  visitDate: z.string().min(1, 'Visit date is required'),

  // Clinical information
  diagnosis: z.string().min(1, 'Diagnosis is required'),
  treatment: z.string().min(1, 'Treatment is required'),
  notes: z.string().min(1, 'Notes are required'),

  // Vitals (all optional)
  height: z.number().positive('Height must be positive').optional(),
  weight: z.number().positive('Weight must be positive').optional(),
  temperature: z.number().positive('Temperature must be positive').optional(),
  bloodPressure: z.string().optional(),
  heartRate: z.number().int().positive('Heart rate must be a positive number').optional(),
}).superRefine((data, ctx) => {
  if (data.visitDate) {
    const visit = new Date(data.visitDate);
    if (isNaN(visit.getTime())) {
      ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['visitDate'], message: 'Invalid visit date' });
    } else if (visit > new Date()) {
      ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['visitDate'], message: 'Visit date cannot be in the future' });
    }
  }
});

export type MedicalRecordAddFormData = z.infer<typeof medicalRecordAddSchema>;
