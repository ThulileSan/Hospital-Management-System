import { z } from 'zod';

export const doctorAddSchema = z.object({
  departmentId: z.number({ message: 'Department is required' }).min(1, 'Department is required'),
  firstName: z.string().min(1, 'First name is required'),
  lastName: z.string().min(1, 'Last name is required'),
  licenseNumber: z.string().min(1, 'License number is required'),
  specialization: z.string().optional(),
  phone: z.string().optional(),
  email: z.string().email('Invalid email').optional().or(z.literal('')),
  workingHoursStart: z.string().min(1, 'Working hours start is required'),
  workingHoursEnd: z.string().min(1, 'Working hours end is required'),
  maxDailyAppointments: z.number().min(1, 'Max daily appointments is required').max(100),
  hireDate: z.string().min(1, 'Hire date is required'),
});

export const doctorUpdateSchema = z.object({
  departmentId: z.number().min(1, 'Department is required'),
  firstName: z.string().min(1, 'First name is required'),
  lastName: z.string().min(1, 'Last name is required'),
  specialization: z.string().optional(),
  phone: z.string().optional(),
  email: z.string().email('Invalid email').optional().or(z.literal('')),
  workingHoursStart: z.string().min(1, 'Required'),
  workingHoursEnd: z.string().min(1, 'Required'),
  maxDailyAppointments: z.number().min(1).max(100),
  isAvailable: z.boolean(),
  isActive: z.boolean(),
});

export type DoctorAddFormData = z.infer<typeof doctorAddSchema>;
export type DoctorUpdateFormData = z.infer<typeof doctorUpdateSchema>;
