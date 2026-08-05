'use client';

import { useState, useEffect, useRef, useCallback } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { ArrowLeft, Save, Search, X } from 'lucide-react';
import { scheduleAppointment, getAvailableDoctors, searchPatients, ApiError } from '@/lib/api';
import { appointmentAddSchema, type AppointmentAddFormData } from '@/schemas/appointment.schema';
import { useToast } from '@/components/toast/ToastProvider';
import type { PatientDto, DoctorDto } from '@/types';
import styles from '../appointments.module.scss';

export default function ScheduleAppointmentPage() {
  const router = useRouter();
  const { showToast } = useToast();
  const [doctors, setDoctors] = useState<DoctorDto[]>([]);
  const [serverError, setServerError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  // Patient search state
  const [searchQuery, setSearchQuery] = useState('');
  const [searchResults, setSearchResults] = useState<PatientDto[]>([]);
  const [searching, setSearching] = useState(false);
  const [selectedPatient, setSelectedPatient] = useState<PatientDto | null>(null);
  const [showResults, setShowResults] = useState(false);
  const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const searchWrapRef = useRef<HTMLDivElement>(null);

  const {
    register,
    handleSubmit,
    setValue,
    watch,
    formState: { errors },
  } = useForm<AppointmentAddFormData>({
    resolver: zodResolver(appointmentAddSchema),
    defaultValues: {
      duration: 30,
      patientId: 0,
      doctorId: 0,
    },
  });

  useEffect(() => {
    getAvailableDoctors()
      .then(setDoctors)
      .catch(() => setDoctors([]));
  }, []);

  // Debounced patient search
  const performSearch = useCallback(async (term: string) => {
    if (!term.trim()) {
      setSearchResults([]);
      return;
    }
    setSearching(true);
    try {
      const results = await searchPatients({ searchTerm: term.trim() });
      setSearchResults(results);
      setShowResults(true);
    } catch {
      setSearchResults([]);
    } finally {
      setSearching(false);
    }
  }, []);

  const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    setSearchQuery(value);
    if (debounceRef.current) clearTimeout(debounceRef.current);
    debounceRef.current = setTimeout(() => performSearch(value), 350);
  };

  const selectPatient = (patient: PatientDto) => {
    setSelectedPatient(patient);
    setValue('patientId', patient.patientId);
    setShowResults(false);
    setSearchQuery('');
  };

  const clearPatient = () => {
    setSelectedPatient(null);
    setValue('patientId', 0);
  };

  // Close search results when clicking outside
  useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (searchWrapRef.current && !searchWrapRef.current.contains(e.target as Node)) {
        setShowResults(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const onSubmit = async (data: AppointmentAddFormData) => {
    setSubmitting(true);
    setServerError(null);
    try {
      await scheduleAppointment(data);
      showToast('Appointment scheduled successfully', 'success');
      router.push('/');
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
      <Link href="/appointments" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Appointments
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>Schedule Appointment</h1>
          <p>Book a new appointment for a patient</p>
        </div>
      </div>

      {serverError && <div className={styles.errorAlert}>{serverError}</div>}

      <form onSubmit={handleSubmit(onSubmit, () => {
        const firstError = document.querySelector(`.${styles.fieldError}`);
        firstError?.scrollIntoView({ behavior: 'smooth', block: 'center' });
        (firstError?.parentElement?.querySelector('input, select, textarea') as HTMLElement | null)?.focus();
      })}>
        {/* Patient Lookup */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Patient Lookup</div>
          <div className={styles.cardBody}>
            {selectedPatient ? (
              <div className={styles.selectedPatient}>
                <span>
                  {selectedPatient.fullName} · ID: {selectedPatient.uniqueId} · {selectedPatient.age}y · {selectedPatient.phone || 'No phone'}
                </span>
                <button type="button" className={styles.clearBtn} onClick={clearPatient}>
                  Change
                </button>
              </div>
            ) : (
              <div className={styles.patientSearch} ref={searchWrapRef}>
                <div className={styles.field}>
                  <label>Search for a patient <span className={styles.required}>*</span></label>
                  <div style={{ position: 'relative' }}>
                    <input
                      type="text"
                      placeholder="Type a name, phone, or email…"
                      value={searchQuery}
                      onChange={handleSearchChange}
                      onFocus={() => searchResults.length > 0 && setShowResults(true)}
                    />
                    {searching && (
                      <span style={{
                        position: 'absolute', right: 12, top: '50%', transform: 'translateY(-50%)',
                        fontSize: '0.75rem', color: '#94a3b8',
                      }}>
                        Searching…
                      </span>
                    )}
                  </div>
                  {errors.patientId && <span className={styles.fieldError}>{errors.patientId.message}</span>}
                </div>

                {showResults && searchResults.length > 0 && (
                  <div className={styles.searchResults}>
                    {searchResults.map((p) => (
                      <div
                        key={p.patientId}
                        className={styles.resultItem}
                        onClick={() => selectPatient(p)}
                      >
                        <div className={styles.resultName}>{p.fullName}</div>
                        <div className={styles.resultMeta}>
                          ID: {p.uniqueId} · {p.age}y · {p.phone || 'No phone'} · {p.email || 'No email'}
                        </div>
                      </div>
                    ))}
                  </div>
                )}

                {showResults && !searching && searchResults.length === 0 && searchQuery.trim() && (
                  <div className={styles.searchResults}>
                    <div className={styles.resultItem} style={{ cursor: 'default' }}>
                      <div className={styles.resultMeta}>No patients found. Try a different search term.</div>
                    </div>
                  </div>
                )}
              </div>
            )}
          </div>
        </div>

        {/* Doctor & Scheduling */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Doctor & Scheduling</div>
          <div className={styles.cardBody}>
            <div className={styles.formGrid}>
              <div className={styles.field}>
                <label>Doctor <span className={styles.required}>*</span></label>
                <select {...register('doctorId', { valueAsNumber: true })}>
                  <option value={0}>Select an available doctor…</option>
                  {doctors.map((d) => (
                    <option key={d.doctorId} value={d.doctorId}>
                      {d.displayName} — {d.departmentName}
                    </option>
                  ))}
                </select>
                {errors.doctorId && <span className={styles.fieldError}>{errors.doctorId.message}</span>}
              </div>

              <div className={styles.field}>
                <label>Date & Time <span className={styles.required}>*</span></label>
                <input
                  type="datetime-local"
                  {...register('appointmentDateTime')}
                />
                {errors.appointmentDateTime && (
                  <span className={styles.fieldError}>{errors.appointmentDateTime.message}</span>
                )}
              </div>

              <div className={styles.field}>
                <label>Duration (minutes) <span className={styles.required}>*</span></label>
                <select {...register('duration', { valueAsNumber: true })}>
                  <option value={15}>15 minutes</option>
                  <option value={30}>30 minutes</option>
                  <option value={45}>45 minutes</option>
                  <option value={60}>60 minutes</option>
                  <option value={75}>75 minutes</option>
                  <option value={90}>90 minutes</option>
                  <option value={105}>105 minutes</option>
                  <option value={120}>120 minutes</option>
                </select>
                {errors.duration && <span className={styles.fieldError}>{errors.duration.message}</span>}
              </div>

              <div className={styles.field}>
                <label>Reason for Visit</label>
                <input {...register('reason')} placeholder="e.g. Annual check-up, Follow-up…" />
              </div>

              <div className={`${styles.field} ${styles.cols1}`} style={{ gridColumn: '1 / -1' }}>
                <label>Notes</label>
                <textarea {...register('notes')} placeholder="Any additional notes…" />
              </div>
            </div>
          </div>
        </div>

        <div className={styles.formActions}>
          <Link href="/appointments" className={styles.cancelBtn}>Cancel</Link>
          <button type="submit" className={styles.submitBtn} disabled={submitting || !selectedPatient}>
            <Save size={15} />
            {submitting ? 'Scheduling…' : 'Schedule Appointment'}
          </button>
        </div>
      </form>
    </div>
  );
}
