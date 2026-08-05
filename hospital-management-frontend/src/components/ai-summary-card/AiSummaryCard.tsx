'use client';

import { useState } from 'react';
import { Sparkles, Loader2, AlertCircle } from 'lucide-react';
import { getPatientAiSummary } from '@/lib/api';
import styles from '@/app/patients/patients.module.scss';

interface AiSummaryCardProps {
  patientId: number;
}

export default function AiSummaryCard({ patientId }: AiSummaryCardProps) {
  const [summary, setSummary] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleGenerate = async () => {
    setLoading(true);
    setError(null);
    setSummary(null);
    try {
      const res = await getPatientAiSummary(patientId);
      setSummary(res.summary);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to generate AI summary.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className={styles.card} style={{ marginBottom: '1.5rem' }}>
      <div className={styles.cardHeader}>
        <Sparkles size={14} style={{ display: 'inline', marginRight: 6 }} />
        AI Medical Summary
      </div>
      <div className={styles.cardBody}>
        {!summary && !loading && !error && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: '12px', alignItems: 'flex-start' }}>
            <p style={{ fontSize: '0.875rem', color: 'var(--color-text-muted, #64748b)', margin: 0 }}>
              Generate an AI-powered summary of this patient&apos;s medical history, including diagnoses, allergies, treatments, and active prescriptions.
            </p>
            <button className={styles.addBtn} onClick={handleGenerate}>
              <Sparkles size={14} /> Generate AI Summary
            </button>
          </div>
        )}

        {loading && (
          <div style={{ display: 'flex', alignItems: 'center', gap: '8px', color: 'var(--color-text-muted, #64748b)', fontSize: '0.875rem' }}>
            <Loader2 size={16} className="animate-spin" />
            Analyzing patient records…
          </div>
        )}

        {error && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: '12px', alignItems: 'flex-start' }}>
            <div className={styles.errorAlert} style={{ width: '100%', margin: 0 }}>
              <span style={{ display: 'flex', alignItems: 'center', gap: '6px' }}>
                <AlertCircle size={14} /> {error}
              </span>
            </div>
            <button className={styles.addBtn} onClick={handleGenerate}>
              <Sparkles size={14} /> Try Again
            </button>
          </div>
        )}

        {summary && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: '12px' }}>
            <div
              style={{
                fontSize: '0.875rem',
                lineHeight: 1.6,
                color: 'var(--color-text, #1e293b)',
                whiteSpace: 'pre-wrap',
              }}
            >
              {summary}
            </div>
            <button
              className={styles.cancelBtn}
              onClick={handleGenerate}
              style={{ alignSelf: 'flex-start' }}
            >
              <Sparkles size={14} /> Regenerate
            </button>
          </div>
        )}
      </div>
    </div>
  );
}
