import { z } from 'zod';
import { AppointmentStatus } from '@/types';

export const appointmentAddSchema = z.object({
  patientId: z.number({ message: 'Patient is required' }).min(1, 'Patient is required'),
  doctorId: z.number({ message: 'Doctor is required' }).min(1, 'Doctor is required'),
  appointmentDateTime: z.string().min(1, 'Date and time are required'),
  duration: z
    .number({ message: 'Duration is required' })
    .min(15, 'Minimum duration is 15 minutes')
    .max(120, 'Maximum duration is 120 minutes')
    .refine((v) => v % 15 === 0, 'Duration must be in 15-minute increments'),
  reason: z.string().optional(),
  notes: z.string().optional(),
}).superRefine((data, ctx) => {
  if (!data.appointmentDateTime) return;

  const dt = new Date(data.appointmentDateTime);

  if (isNaN(dt.getTime())) {
    ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['appointmentDateTime'], message: 'Invalid date and time' });
    return;
  }

  // Must be at least 30 minutes from now
  const thirtyMinFromNow = new Date(Date.now() + 30 * 60 * 1000);
  if (dt < thirtyMinFromNow) {
    ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['appointmentDateTime'], message: 'Appointment must be at least 30 minutes from now' });
  }

  // Must be between 08:00 and 20:00
  const hours = dt.getHours();
  const minutes = dt.getMinutes();
  const totalMinutes = hours * 60 + minutes;
  if (totalMinutes < 8 * 60 || totalMinutes > 20 * 60) {
    ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['appointmentDateTime'], message: 'Appointments must be scheduled between 08:00 and 20:00' });
  }
});

export const appointmentUpdateSchema = z.object({
  appointmentDateTime: z.string().min(1, 'Date and time are required'),
  duration: z
    .number()
    .min(15, 'Minimum duration is 15 minutes')
    .max(120, 'Maximum duration is 120 minutes')
    .refine((v) => v % 15 === 0, 'Duration must be in 15-minute increments'),
  status: z.nativeEnum(AppointmentStatus, { message: 'Status is required' }),
  reason: z.string().optional(),
  notes: z.string().optional(),
}).superRefine((data, ctx) => {
  if (!data.appointmentDateTime) return;

  const dt = new Date(data.appointmentDateTime);

  if (isNaN(dt.getTime())) {
    ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['appointmentDateTime'], message: 'Invalid date and time' });
    return;
  }

  const hours = dt.getHours();
  const minutes = dt.getMinutes();
  const totalMinutes = hours * 60 + minutes;
  if (totalMinutes < 8 * 60 || totalMinutes > 20 * 60) {
    ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['appointmentDateTime'], message: 'Appointments must be scheduled between 08:00 and 20:00' });
  }
});

export type AppointmentAddFormData = z.infer<typeof appointmentAddSchema>;
export type AppointmentUpdateFormData = z.infer<typeof appointmentUpdateSchema>;
