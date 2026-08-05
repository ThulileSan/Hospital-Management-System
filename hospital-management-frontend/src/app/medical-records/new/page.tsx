'use client';

import { useState, useEffect, useRef, useCallback } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { ArrowLeft, Save, Search } from 'lucide-react';
import { addMedicalRecord, getAllDoctors, searchPatients, ApiError } from '@/lib/api';
import { medicalRecordAddSchema, type MedicalRecordAddFormData } from '@/schemas/medical-record.schema';
import { useToast } from '@/components/toast/ToastProvider';
import type { PatientDto, DoctorDto } from '@/types';
import styles from '../medical-records.module.scss';

export default function NewMedicalRecordPage() {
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
    formState: { errors },
  } = useForm<MedicalRecordAddFormData>({
    resolver: zodResolver(medicalRecordAddSchema),
    defaultValues: {
      patientId: 0,
      doctorId: 0,
    },
  });

  useEffect(() => {
    getAllDoctors()
      .then(setDoctors)
      .catch(() => setDoctors([]));
  }, []);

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

  useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (searchWrapRef.current && !searchWrapRef.current.contains(e.target as Node)) {
        setShowResults(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const onSubmit = async (data: MedicalRecordAddFormData) => {
    setSubmitting(true);
    setServerError(null);
    try {
      await addMedicalRecord(data);
      showToast('Medical record created successfully', 'success');
      router.push('/medical-records');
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
      <Link href="/medical-records" className={styles.backLink}>
        <ArrowLeft size={15} /> Back to Medical Records
      </Link>

      <div className={styles.pageHeader}>
        <div>
          <h1>New Medical Record</h1>
          <p>Document a patient visit with clinical details and vitals</p>
        </div>
      </div>

      {serverError && <div className={styles.errorAlert}>{serverError}</div>}

      <form onSubmit={handleSubmit(onSubmit, () => {
        const firstError = document.querySelector(`.${styles.fieldError}`);
        firstError?.scrollIntoView({ behavior: 'smooth', block: 'center' });
        (firstError?.parentElement?.querySelector('input, select, textarea') as HTMLElement | null)?.focus();
      })}>
        {/* Patient & Doctor */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Patient & Doctor</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              {selectedPatient ? (
                <div className={`${styles.field} ${styles.cols1}`} style={{ gridColumn: '1 / -1' }}>
                  <label>Patient <span className={styles.required}>*</span></label>
                  <div className={styles.selectedPatient}>
                    <span>
                      {selectedPatient.fullName} · ID: {selectedPatient.uniqueId} · {selectedPatient.age}y
                    </span>
                    <button type="button" className={styles.clearBtn} onClick={clearPatient}>
                      Change
                    </button>
                  </div>
                </div>
              ) : (
                <div className={`${styles.patientSearch} ${styles.cols1}`} ref={searchWrapRef} style={{ gridColumn: '1 / -1' }}>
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
                            ID: {p.uniqueId} · {p.age}y · {p.phone || 'No phone'}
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

              <div className={styles.field}>
                <label>Doctor <span className={styles.required}>*</span></label>
                <select {...register('doctorId', { valueAsNumber: true })}>
                  <option value={0}>Select a doctor…</option>
                  {doctors.map((d) => (
                    <option key={d.doctorId} value={d.doctorId}>
                      {d.displayName} — {d.departmentName}
                    </option>
                  ))}
                </select>
                {errors.doctorId && <span className={styles.fieldError}>{errors.doctorId.message}</span>}
              </div>

              <div className={styles.field}>
                <label>Visit Date <span className={styles.required}>*</span></label>
                <input type="date" {...register('visitDate')} />
                {errors.visitDate && <span className={styles.fieldError}>{errors.visitDate.message}</span>}
              </div>
            </div>
          </div>
        </div>

        {/* Clinical Information */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Clinical Information</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              <div className={`${styles.field} ${styles.cols1}`} style={{ gridColumn: '1 / -1' }}>
                <label>Diagnosis <span className={styles.required}>*</span></label>
                <textarea {...register('diagnosis')} placeholder="Primary diagnosis for this visit…" />
                {errors.diagnosis && <span className={styles.fieldError}>{errors.diagnosis.message}</span>}
              </div>
              <div className={`${styles.field} ${styles.cols1}`} style={{ gridColumn: '1 / -1' }}>
                <label>Treatment <span className={styles.required}>*</span></label>
                <textarea {...register('treatment')} placeholder="Treatment plan and prescribed medication…" />
                {errors.treatment && <span className={styles.fieldError}>{errors.treatment.message}</span>}
              </div>
              <div className={`${styles.field} ${styles.cols1}`} style={{ gridColumn: '1 / -1' }}>
                <label>Notes <span className={styles.required}>*</span></label>
                <textarea {...register('notes')} placeholder="Additional clinical observations and notes…" />
                {errors.notes && <span className={styles.fieldError}>{errors.notes.message}</span>}
              </div>
            </div>
          </div>
        </div>

        {/* Patient Vitals */}
        <div className={styles.formCard}>
          <div className={styles.cardHeader}>Patient Vitals (Optional)</div>
          <div className={styles.formSection}>
            <div className={styles.formGrid}>
              <div className={styles.field}>
                <label>Height (cm)</label>
                <input
                  type="number"
                  step="0.1"
                  {...register('height', { valueAsNumber: true })}
                  placeholder="175"
                />
                {errors.height && <span className={styles.fieldError}>{errors.height.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Weight (kg)</label>
                <input
                  type="number"
                  step="0.1"
                  {...register('weight', { valueAsNumber: true })}
                  placeholder="70"
                />
                {errors.weight && <span className={styles.fieldError}>{errors.weight.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Temperature (°C)</label>
                <input
                  type="number"
                  step="0.1"
                  {...register('temperature', { valueAsNumber: true })}
                  placeholder="36.8"
                />
                {errors.temperature && <span className={styles.fieldError}>{errors.temperature.message}</span>}
              </div>
              <div className={styles.field}>
                <label>Blood Pressure</label>
                <input {...register('bloodPressure')} placeholder="120/80" />
              </div>
              <div className={styles.field}>
                <label>Heart Rate (bpm)</label>
                <input
                  type="number"
                  {...register('heartRate', { valueAsNumber: true })}
                  placeholder="72"
                />
                {errors.heartRate && <span className={styles.fieldError}>{errors.heartRate.message}</span>}
              </div>
            </div>
          </div>
        </div>

        <div className={styles.formActions}>
          <Link href="/medical-records" className={styles.cancelBtn}>Cancel</Link>
          <button type="submit" className={styles.submitBtn} disabled={submitting || !selectedPatient}>
            <Save size={15} />
            {submitting ? 'Saving…' : 'Create Record'}
          </button>
        </div>
      </form>
    </div>
  );
}
