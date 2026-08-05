'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { ArrowLeft, Save } from 'lucide-react';
import { addDepartment, getActiveDepartments, ApiError } from '@/lib/api';
import { departmentAddSchema, type DepartmentAddFormData } from '@/schemas/department.schema';
import { useToast } from '@/components/toast/ToastProvider';
import type { DoctorDto } from '@/types';
import styles from '../departments.module.scss';

export default function AddDepartmentPage() {
  const router = useRouter();
  const { showToast } = useToast();
  const [serverError, setServerError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<DepartmentAddFormData>({
    resolver: zodResolver(departmentAddSchema),
  });

  const onSubmit = async (data: DepartmentAddFormData) => {
    setSubmitting(true);
    setServerError(null);
    try {
      await addDepartment(data);
      showToast('Department created successfully', 'success');
      router.push('/departments');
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
      <Link href="/departments" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Departments
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>Add Department</h1>
          <p>Create a new hospital department unit</p>
        </div>
      </div>

      {serverError && <div className={styles.errorAlert}>{serverError}</div>}

      <form onSubmit={handleSubmit(onSubmit, () => {
        const firstError = document.querySelector(`.${styles.fieldError}`);
        firstError?.scrollIntoView({ behavior: 'smooth', block: 'center' });
        (firstError?.parentElement?.querySelector('input, select, textarea') as HTMLElement | null)?.focus();
      })}>
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Department Information</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              <div className={styles.field}>
                <label>Department Name <span className={styles.required}>*</span></label>
                <input {...register('name')} placeholder="e.g. Cardiology, Emergency Room…" />
                {errors.name && <span className={styles.fieldError}>{errors.name.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Location <span className={styles.required}>*</span></label>
                <input {...register('location')} placeholder="e.g. Building A, Floor 3, Room 301" />
                {errors.location && <span className={styles.fieldError}>{errors.location.message}</span>}
              </div>
              <div className={`${styles.field} ${styles.cols1}`} style={{ gridColumn: '1 / -1' }}>
                <label>Description <span className={styles.required}>*</span></label>
                <textarea {...register('description')} placeholder="Brief description of the department's purpose and services…" />
                {errors.description && <span className={styles.fieldError}>{errors.description.message}</span>}
              </div>
            </div>
          </div>
        </div>

        <div className={styles.formActions}>
          <Link href="/departments" className={styles.cancelBtn}>Cancel</Link>
          <button type="submit" className={styles.submitBtn} disabled={submitting}>
            <Save size={15} />
            {submitting ? 'Creating…' : 'Add Department'}
          </button>
        </div>
      </form>
    </div>
  );
}
