import { z } from 'zod';

export const departmentAddSchema = z.object({
  name: z.string().min(1, 'Department name is required'),
  description: z.string().min(1, 'Description is required'),
  location: z.string().min(1, 'Location is required'),
  headDoctorId: z.number().min(1).optional(),
});

export type DepartmentAddFormData = z.infer<typeof departmentAddSchema>;
