'use client';

import { useState, useRef, useCallback, useEffect } from 'react';
import {
  Pill,
  Search,
  Plus,
  X,
  ShieldCheck,
  ShieldAlert,
  Loader2,
  TriangleAlert,
} from 'lucide-react';
import {
  searchPatients,
  checkDrugInteractions,
  ApiError,
  type DrugInteractionResult,
} from '@/lib/api';
import type { PatientDto } from '@/types';
import styles from './drug-interactions.module.scss';

const severityClass: Record<string, string> = {
  Low: styles.warnLow,
  Moderate: styles.warnModerate,
  High: styles.warnHigh,
  Critical: styles.warnCritical,
};

const sevBadgeClass: Record<string, string> = {
  Low: styles.sevLow,
  Moderate: styles.sevModerate,
  High: styles.sevHigh,
  Critical: styles.sevCritical,
};

const riskClass: Record<string, string> = {
  None: styles.riskNone,
  Low: styles.riskLow,
  Moderate: styles.riskModerate,
  High: styles.riskHigh,
  Critical: styles.riskCritical,
  Unknown: styles.riskUnknown,
};

export default function DrugInteractionsPage() {
  // Patient search
  const [searchQuery, setSearchQuery] = useState('');
  const [searchResults, setSearchResults] = useState<PatientDto[]>([]);
  const [searching, setSearching] = useState(false);
  const [showResults, setShowResults] = useState(false);
  const [selectedPatient, setSelectedPatient] = useState<PatientDto | null>(null);
  const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const searchWrapRef = useRef<HTMLDivElement>(null);

  // Medications
  const [medications, setMedications] = useState<string[]>(['']);

  // Result
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [result, setResult] = useState<DrugInteractionResult | null>(null);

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
    setShowResults(false);
    setSearchQuery('');
    setResult(null);
    setError(null);
  };

  const clearPatient = () => {
    setSelectedPatient(null);
    setResult(null);
    setError(null);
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

  const updateMedication = (index: number, value: string) => {
    setMedications((prev) => prev.map((m, i) => (i === index ? value : m)));
  };

  const addMedication = () => setMedications((prev) => [...prev, '']);

  const removeMedication = (index: number) => {
    setMedications((prev) => (prev.length === 1 ? [''] : prev.filter((_, i) => i !== index)));
  };

  const validMedications = medications.map((m) => m.trim()).filter(Boolean);
  const canCheck = !!selectedPatient && validMedications.length > 0 && !loading;

  const handleCheck = async () => {
    if (!selectedPatient) return;
    setLoading(true);
    setError(null);
    setResult(null);
    try {
      const res = await checkDrugInteractions(selectedPatient.patientId, validMedications);
      if (!res.success) {
        setError(res.error || 'The AI service could not complete the check.');
      } else {
        setResult(res);
      }
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'An unexpected error occurred.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className={styles.page}>
      <div className={styles.pageHeader}>
        <h1>
          <Pill size={22} /> Drug Interaction Checker
        </h1>
        <p>
          AI-powered analysis of proposed medications against a patient&apos;s active prescriptions,
          allergies, and conditions.
        </p>
      </div>

      {/* Patient selection */}
      <div className={styles.card}>
        <div className={styles.cardHeader}>1. Select Patient</div>
        <div className={styles.cardBody}>
          {selectedPatient ? (
            <>
              <div className={styles.selectedPatient}>
                <span>
                  {selectedPatient.fullName} · ID: {selectedPatient.uniqueId} · {selectedPatient.age}y
                </span>
                <button type="button" className={styles.clearBtn} onClick={clearPatient}>
                  Change
                </button>
              </div>
              <div className={styles.contextRow}>
                <span className={`${styles.chip} ${selectedPatient.allergies ? styles.chipAllergy : ''}`}>
                  {selectedPatient.allergies
                    ? `Allergies: ${selectedPatient.allergies}`
                    : 'No documented allergies'}
                </span>
                {selectedPatient.bloodType && (
                  <span className={styles.chip}>Blood type: {selectedPatient.bloodType}</span>
                )}
              </div>
            </>
          ) : (
            <div className={styles.searchWrap} ref={searchWrapRef}>
              <div className={styles.field}>
                <label>Search for a patient</label>
                <div style={{ position: 'relative' }}>
                  <input
                    type="text"
                    placeholder="Type a name, phone, or email…"
                    value={searchQuery}
                    onChange={handleSearchChange}
                    onFocus={() => searchResults.length > 0 && setShowResults(true)}
                  />
                  <Search
                    size={16}
                    style={{
                      position: 'absolute',
                      right: 12,
                      top: '50%',
                      transform: 'translateY(-50%)',
                      color: '#94a3b8',
                    }}
                  />
                </div>
              </div>

              {showResults && searchResults.length > 0 && (
                <div className={styles.searchResults}>
                  {searchResults.map((p) => (
                    <div key={p.patientId} className={styles.resultItem} onClick={() => selectPatient(p)}>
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
        </div>
      </div>

      {/* Proposed medications */}
      <div className={styles.card}>
        <div className={styles.cardHeader}>2. Proposed Medications</div>
        <div className={styles.cardBody}>
          {medications.map((med, index) => (
            <div key={index} className={styles.medRow}>
              <input
                className={styles.medInput}
                type="text"
                placeholder="e.g. Warfarin 5mg, Amoxicillin 500mg"
                value={med}
                onChange={(e) => updateMedication(index, e.target.value)}
              />
              <button
                type="button"
                className={styles.removeMedBtn}
                onClick={() => removeMedication(index)}
                disabled={medications.length === 1 && !med}
                aria-label="Remove medication"
              >
                <X size={16} />
              </button>
            </div>
          ))}
          <button type="button" className={styles.addMedBtn} onClick={addMedication}>
            <Plus size={14} /> Add another medication
          </button>

          <div className={styles.actions}>
            <button type="button" className={styles.checkBtn} onClick={handleCheck} disabled={!canCheck}>
              {loading ? <Loader2 size={15} className="animate-spin" /> : <ShieldCheck size={15} />}
              {loading ? 'Analyzing…' : 'Check Interactions'}
            </button>
          </div>
        </div>
      </div>

      {/* Results */}
      {error && (
        <div className={styles.errorAlert}>
          <TriangleAlert size={14} style={{ display: 'inline', marginRight: 6 }} />
          {error}
        </div>
      )}

      {loading && (
        <div className={styles.loading}>
          <Loader2 size={16} className="animate-spin" />
          Analyzing medications against patient profile…
        </div>
      )}

      {result && !loading && (
        <div className={styles.card}>
          <div className={styles.cardHeader}>Results</div>
          <div className={styles.cardBody}>
            <div className={`${styles.riskBanner} ${riskClass[result.overallRisk] ?? styles.riskUnknown}`}>
              {result.overallRisk === 'None' ? <ShieldCheck size={20} /> : <ShieldAlert size={20} />}
              <div>
                <div className={styles.riskLabel}>Overall Risk: {result.overallRisk}</div>
                <div>{result.summary}</div>
              </div>
            </div>

            {result.warnings.length === 0 ? (
              <div className={styles.noWarnings}>
                <ShieldCheck size={28} style={{ color: '#15803d', marginBottom: 8 }} />
                <div>No significant interactions detected.</div>
              </div>
            ) : (
              result.warnings.map((w, i) => (
                <div key={i} className={`${styles.warning} ${severityClass[w.severity] ?? styles.warnLow}`}>
                  <div className={styles.warnHead}>
                    <span className={`${styles.sevBadge} ${sevBadgeClass[w.severity] ?? styles.sevLow}`}>
                      {w.severity}
                    </span>
                    <span className={styles.warnType}>{w.type}</span>
                    <span className={styles.warnMeds}>{w.medicationsInvolved.join(' + ')}</span>
                  </div>
                  <div className={styles.warnDesc}>{w.description}</div>
                  <div className={styles.warnRec}>
                    <strong>Recommendation:</strong> {w.recommendation}
                  </div>
                </div>
              ))
            )}

            <p className={styles.disclaimer}>
              This is AI-generated clinical decision support and does not replace professional medical
              judgment. Always verify against an authoritative drug reference.
            </p>
          </div>
        </div>
      )}
    </div>
  );
}
