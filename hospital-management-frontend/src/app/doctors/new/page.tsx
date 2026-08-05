'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { ArrowLeft, Save } from 'lucide-react';
import { addDoctor, getActiveDepartments, ApiError } from '@/lib/api';
import { doctorAddSchema, type DoctorAddFormData } from '@/schemas/doctor.schema';
import { useToast } from '@/components/toast/ToastProvider';
import type { DepartmentDto } from '@/types';
import styles from '../doctors.module.scss';

export default function AddDoctorPage() {
  const router = useRouter();
  const { showToast } = useToast();
  const [departments, setDepartments] = useState<DepartmentDto[]>([]);
  const [serverError, setServerError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    getActiveDepartments()
      .then(setDepartments)
      .catch(() => setDepartments([]));
  }, []);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<DoctorAddFormData>({
    resolver: zodResolver(doctorAddSchema),
    defaultValues: {
      workingHoursStart: '08:00',
      workingHoursEnd: '17:00',
      maxDailyAppointments: 20,
    },
  });

  const onSubmit = async (data: DoctorAddFormData) => {
    setSubmitting(true);
    setServerError(null);
    try {
      await addDoctor(data);
      showToast('Doctor added successfully', 'success');
      router.push('/doctors');
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : 'An unexpected error occurred.';
      setServerError(msg);
      showToast(msg, 'error');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className={styles.formPage}>
      <Link href="/doctors" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Doctors
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>Add Doctor</h1>
          <p>Onboard a new doctor to a department</p>
        </div>
      </div>

      {serverError && <div className={styles.errorAlert}>{serverError}</div>}

      <form onSubmit={handleSubmit(onSubmit, () => {
        const firstError = document.querySelector(`.${styles.fieldError}`);
        firstError?.scrollIntoView({ behavior: 'smooth', block: 'center' });
        (firstError?.parentElement?.querySelector('input, select, textarea') as HTMLElement | null)?.focus();
      })}>
        {/* Personal & Professional */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Personal & Professional Details</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              <div className={styles.field}>
                <label>Department <span className={styles.required}>*</span></label>
                <select {...register('departmentId', { valueAsNumber: true })}>
                  <option value={0}>Select department…</option>
                  {departments.map((d) => (
                    <option key={d.departmentId} value={d.departmentId}>
                      {d.name}
                    </option>
                  ))}
                </select>
                {errors.departmentId && <span className={styles.fieldError}>{errors.departmentId.message}</span>}
              </div>
              <div className={styles.field}>
                <label>License Number <span className={styles.required}>*</span></label>
                <input {...register('licenseNumber')} placeholder="MD-12345" />
                {errors.licenseNumber && <span className={styles.fieldError}>{errors.licenseNumber.message}</span>}
              </div>
              <div className={styles.field}>
                <label>First Name <span className={styles.required}>*</span></label>
                <input {...register('firstName')} placeholder="Jane" />
                {errors.firstName && <span className={styles.fieldError}>{errors.firstName.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Last Name <span className={styles.required}>*</span></label>
                <input {...register('lastName')} placeholder="Smith" />
                {errors.lastName && <span className={styles.fieldError}>{errors.lastName.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Specialization</label>
                <input {...register('specialization')} placeholder="Cardiology, Pediatrics…" />
              </div>
              <div className={styles.field}>
                <label>Hire Date <span className={styles.required}>*</span></label>
                <input type="date" {...register('hireDate')} />
                {errors.hireDate && <span className={styles.fieldError}>{errors.hireDate.message}</span>}
              </div>
            </div>
          </div>
        </div>

        {/* Contact */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Contact Information</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              <div className={styles.field}>
                <label>Phone</label>
                <input {...register('phone')} placeholder="+1 555 000 0000" />
              </div>
              <div className={styles.field}>
                <label>Email</label>
                <input type="email" {...register('email')} placeholder="jane.smith@hospital.com" />
                {errors.email && <span className={styles.fieldError}>{errors.email.message}</span>}
              </div>
            </div>
          </div>
        </div>

        {/* Working Hours */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Working Hours & Capacity</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              <div className={styles.field}>
                <label>Working Hours Start <span className={styles.required}>*</span></label>
                <input type="time" {...register('workingHoursStart')} />
                {errors.workingHoursStart && <span className={styles.fieldError}>{errors.workingHoursStart.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Working Hours End <span className={styles.required}>*</span></label>
                <input type="time" {...register('workingHoursEnd')} />
                {errors.workingHoursEnd && <span className={styles.fieldError}>{errors.workingHoursEnd.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Max Daily Appointments</label>
                <input
                  type="number"
                  {...register('maxDailyAppointments', { valueAsNumber: true })}
                  placeholder="20"
                />
                {errors.maxDailyAppointments && <span className={styles.fieldError}>{errors.maxDailyAppointments.message}</span>}
              </div>
            </div>
          </div>
        </div>

        <div className={styles.formActions}>
          <Link href="/doctors" className={styles.cancelBtn}>Cancel</Link>
          <button type="submit" className={styles.submitBtn} disabled={submitting}>
            <Save size={15} />
            {submitting ? 'Adding…' : 'Add Doctor'}
          </button>
        </div>
      </form>
    </div>
  );
}
