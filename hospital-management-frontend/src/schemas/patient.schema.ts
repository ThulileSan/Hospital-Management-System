import { z } from 'zod';
import { Gender, BloodType } from '@/types';

const baseSchema = z.object({
  firstName: z.string().min(1, 'First name is required'),
  lastName: z.string().min(1, 'Last name is required'),
  dateOfBirth: z.string().min(1, 'Date of birth is required').refine((val) => {
    const dob = new Date(val);
    return dob < new Date();
  }, 'Date of birth cannot be in the future'),
  gender: z.nativeEnum(Gender, { message: 'Gender is required' }),
  phone: z.string().optional(),
  email: z.string().email('Invalid email format').optional().or(z.literal('')),
  address: z.string().optional(),
  bloodType: z.nativeEnum(BloodType).optional(),
  allergies: z.string().optional(),
  emergencyContactName: z.string().optional(),
  emergencyContactPhone: z.string().optional(),
  emergencyContactRelationship: z.string().optional(),
  guardianName: z.string().optional(),
  guardianPhone: z.string().optional(),
  guardianRelationship: z.string().optional(),
});

// If patient is under 18, guardian fields are required
export const patientAddSchema = baseSchema.superRefine((data, ctx) => {
  const dob = new Date(data.dateOfBirth);
  const age = new Date().getFullYear() - dob.getFullYear();
  const isMinor = age < 18;
  if (isMinor) {
    if (!data.guardianName) ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['guardianName'], message: 'Guardian name is required for patients under 18' });
    if (!data.guardianPhone) ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['guardianPhone'], message: 'Guardian phone is required for patients under 18' });
    if (!data.guardianRelationship) ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['guardianRelationship'], message: 'Guardian relationship is required for patients under 18' });
  }
});

export const patientUpdateSchema = baseSchema.extend({
  isActive: z.boolean(),
}).superRefine((data, ctx) => {
  const dob = new Date(data.dateOfBirth);
  const age = new Date().getFullYear() - dob.getFullYear();
  if (age < 18) {
    if (!data.guardianName) ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['guardianName'], message: 'Guardian name is required for patients under 18' });
    if (!data.guardianPhone) ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['guardianPhone'], message: 'Guardian phone is required for patients under 18' });
    if (!data.guardianRelationship) ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['guardianRelationship'], message: 'Guardian relationship is required for patients under 18' });
  }
});

export type PatientAddFormData = z.infer<typeof patientAddSchema>;
export type PatientUpdateFormData = z.infer<typeof patientUpdateSchema>;
