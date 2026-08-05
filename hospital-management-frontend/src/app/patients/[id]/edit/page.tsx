'use client';

import { useState, useEffect } from 'react';
import { useRouter, useParams } from 'next/navigation';
import Link from 'next/link';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { ArrowLeft, Save } from 'lucide-react';
import { getPatientById, updatePatient, ApiError } from '@/lib/api';
import { Gender, BloodType } from '@/types';
import { patientUpdateSchema, type PatientUpdateFormData } from '@/schemas/patient.schema';
import { useToast } from '@/components/toast/ToastProvider';
import styles from '../../patients.module.scss';

export default function EditPatientPage() {
  const router = useRouter();
  const params = useParams<{ id: string }>();
  const patientId = Number(params.id);
  const { showToast } = useToast();
  const [serverError, setServerError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [loading, setLoading] = useState(true);

  const {
    register,
    handleSubmit,
    watch,
    reset,
    formState: { errors },
  } = useForm<PatientUpdateFormData>({
    resolver: zodResolver(patientUpdateSchema),
  });

  useEffect(() => {
    if (isNaN(patientId)) return;
    getPatientById(patientId)
      .then((patient) => {
        reset({
          firstName: patient.firstName,
          lastName: patient.lastName,
          dateOfBirth: patient.dateOfBirth.split('T')[0],
          gender: patient.gender,
          phone: patient.phone ?? '',
          email: patient.email ?? '',
          address: patient.address ?? '',
          bloodType: patient.bloodType ?? undefined,
          allergies: patient.allergies ?? '',
          emergencyContactName: patient.emergencyContactName ?? '',
          emergencyContactPhone: patient.emergencyContactPhone ?? '',
          emergencyContactRelationship: patient.emergencyContactRelationship ?? '',
          guardianName: patient.guardianName ?? '',
          guardianPhone: patient.guardianPhone ?? '',
          guardianRelationship: patient.guardianRelationship ?? '',
          isActive: patient.isActive,
        });
        setLoading(false);
      })
      .catch(() => {
        setServerError('Failed to load patient data.');
        setLoading(false);
      });
  }, [patientId, reset]);

  const dob = watch('dateOfBirth');
  const isMinor = dob
    ? new Date().getFullYear() - new Date(dob).getFullYear() < 18
    : false;

  const onSubmit = async (data: PatientUpdateFormData) => {
    setSubmitting(true);
    setServerError(null);
    try {
      await updatePatient(patientId, data);
      showToast('Patient updated successfully', 'success');
      router.push(`/patients/${patientId}`);
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : 'An unexpected error occurred.';
      setServerError(msg);
      showToast(msg, 'error');
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className={styles.formPage}>
        <div className={styles.loading}>Loading patient data…</div>
      </div>
    );
  }

  return (
    <div className={styles.formPage}>
      <Link href={`/patients/${patientId}`} className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Patient
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>Edit Patient</h1>
          <p>Update patient information</p>
        </div>
      </div>

      {serverError && <div className={styles.errorAlert}>{serverError}</div>}

      <form onSubmit={handleSubmit(onSubmit, () => {
        const firstError = document.querySelector(`.${styles.fieldError}`);
        firstError?.scrollIntoView({ behavior: 'smooth', block: 'center' });
        (firstError?.parentElement?.querySelector('input, select, textarea') as HTMLElement | null)?.focus();
      })}>
        {/* Personal Details */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Personal Details</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              <div className={styles.field}>
                <label>First Name <span className={styles.required}>*</span></label>
                <input {...register('firstName')} placeholder="John" />
                {errors.firstName && <span className={styles.fieldError}>{errors.firstName.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Last Name <span className={styles.required}>*</span></label>
                <input {...register('lastName')} placeholder="Doe" />
                {errors.lastName && <span className={styles.fieldError}>{errors.lastName.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Date of Birth <span className={styles.required}>*</span></label>
                <input type="date" {...register('dateOfBirth')} />
                {errors.dateOfBirth && <span className={styles.fieldError}>{errors.dateOfBirth.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Gender <span className={styles.required}>*</span></label>
                <select {...register('gender', { valueAsNumber: true })}>
                  <option value="">Select gender…</option>
                  <option value={Gender.Male}>Male</option>
                  <option value={Gender.Female}>Female</option>
                  <option value={Gender.Other}>Other</option>
                </select>
                {errors.gender && <span className={styles.fieldError}>{errors.gender.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Blood Type</label>
                <select {...register('bloodType', { valueAsNumber: true })}>
                  <option value="">Select blood type…</option>
                  <option value={BloodType.APositive}>A+</option>
                  <option value={BloodType.ANegative}>A−</option>
                  <option value={BloodType.BPositive}>B+</option>
                  <option value={BloodType.BNegative}>B−</option>
                  <option value={BloodType.ABPositive}>AB+</option>
                  <option value={BloodType.ABNegative}>AB−</option>
                  <option value={BloodType.OPositive}>O+</option>
                  <option value={BloodType.ONegative}>O−</option>
                  <option value={BloodType.Unknown}>Unknown</option>
                </select>
              </div>
              <div className={styles.field}>
                <label>Allergies</label>
                <input {...register('allergies')} placeholder="e.g. Penicillin, Peanuts" />
              </div>
            </div>
          </div>
        </div>

        {/* Contact Information */}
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
                <input type="email" {...register('email')} placeholder="john.doe@email.com" />
                {errors.email && <span className={styles.fieldError}>{errors.email.message}</span>}
              </div>
              <div className={`${styles.field} ${styles.cols1}`} style={{ gridColumn: '1 / -1' }}>
                <label>Address</label>
                <input {...register('address')} placeholder="123 Main St, City, State" />
              </div>
            </div>
          </div>
        </div>

        {/* Emergency Contact */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Emergency Contact</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              <div className={styles.field}>
                <label>Contact Name</label>
                <input {...register('emergencyContactName')} placeholder="Jane Doe" />
              </div>
              <div className={styles.field}>
                <label>Contact Phone</label>
                <input {...register('emergencyContactPhone')} placeholder="+1 555 000 0001" />
              </div>
              <div className={styles.field}>
                <label>Relationship</label>
                <input {...register('emergencyContactRelationship')} placeholder="Spouse, Parent…" />
              </div>
            </div>
          </div>
        </div>

        {/* Guardian Details — shown if patient is under 18 */}
        {isMinor && (
          <div className={styles.formCard}>
            <div className={styles.cardHeader}>Guardian Details <span className={styles.required}>* Required for minors</span></div>
            <div className={styles.formSection}>
              <div className={styles.formGrid}>
                <div className={styles.field}>
                  <label>Guardian Name <span className={styles.required}>*</span></label>
                  <input {...register('guardianName')} placeholder="Parent / Guardian name" />
                  {errors.guardianName && <span className={styles.fieldError}>{errors.guardianName.message}</span>}
                </div>
                <div className={styles.field}>
                  <label>Guardian Phone <span className={styles.required}>*</span></label>
                  <input {...register('guardianPhone')} placeholder="+1 555 000 0002" />
                  {errors.guardianPhone && <span className={styles.fieldError}>{errors.guardianPhone.message}</span>}
                </div>
                <div className={styles.field}>
                  <label>Relationship <span className={styles.required}>*</span></label>
                  <input {...register('guardianRelationship')} placeholder="Mother, Father, Legal Guardian…" />
                  {errors.guardianRelationship && <span className={styles.fieldError}>{errors.guardianRelationship.message}</span>}
                </div>
              </div>
            </div>
          </div>
        )}

        {/* Status */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Patient Status</div>
          <div className={styles.formSection}>
            <div className={styles.field}>
              <label>
                <input type="checkbox" {...register('isActive')} /> Patient is active
              </label>
            </div>
          </div>
        </div>

        <div className={styles.formActions}>
          <Link href={`/patients/${patientId}`} className={styles.cancelBtn}>Cancel</Link>
          <button type="submit" className={styles.submitBtn} disabled={submitting}>
            <Save size={15} />
            {submitting ? 'Saving…' : 'Save Changes'}
          </button>
        </div>
      </form>
    </div>
  );
}
