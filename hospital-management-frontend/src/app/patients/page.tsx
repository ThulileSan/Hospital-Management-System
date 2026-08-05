'use client';

import { useState } from 'react';
import Link from 'next/link';
import { Search, UserPlus, ArrowRight } from 'lucide-react';
import { searchPatients } from '@/lib/api';
import { GenderLabel } from '@/types';
import type { PatientDto } from '@/types';
import styles from './patients.module.scss';

export default function PatientsPage() {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<PatientDto[] | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSearch = async () => {
    if (!query.trim()) return;
    setLoading(true);
    setError(null);
    try {
      const data = await searchPatients({ searchTerm: query.trim() });
      setResults(data);
    } catch {
      setError('Failed to search patients. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter') handleSearch();
  };

  const genderClass = (g: number) =>
    g === 1 ? styles.male : g === 2 ? styles.female : styles.other;

  return (
    <div>
      <div className={styles.pageHeader}>
        <div>
          <h1>Patients</h1>
          <p>Search and manage patient records</p>
        </div>
        <Link href="/patients/new" className={styles.addBtn}>
          <UserPlus size={16} /> Register Patient
        </Link>
      </div>

      <div className={styles.searchBar}>
        <input
          type="text"
          placeholder="Search by name, phone, email or ID…"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          onKeyDown={handleKeyDown}
        />
        <button className={styles.searchBtn} onClick={handleSearch} disabled={loading}>
          <Search size={15} />
          {loading ? 'Searching…' : 'Search'}
        </button>
      </div>

      {error && <div className={styles.errorAlert}>{error}</div>}

      {results === null && !loading && (
        <div className={styles.empty}>Enter a name, phone, or email above to find patients.</div>
      )}

      {loading && <div className={styles.loading}>Searching…</div>}

      {results !== null && !loading && (
        <div className={styles.tableWrap}>
          {results.length === 0 ? (
            <div className={styles.empty}>No patients found matching your search.</div>
          ) : (
            <table className={styles.table}>
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Age</th>
                  <th>Gender</th>
                  <th>Phone</th>
                  <th>Email</th>
                  <th>Status</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {results.map((p) => (
                  <tr key={p.patientId}>
                    <td>
                      <Link href={`/patients/${p.patientId}`} className={styles.nameCell}>
                        {p.fullName}
                      </Link>
                    </td>
                    <td>{p.age}</td>
                    <td>
                      <span className={`${styles.badge} ${genderClass(p.gender)}`}>
                        {GenderLabel[p.gender]}
                      </span>
                    </td>
                    <td>{p.phone ?? '—'}</td>
                    <td>{p.email ?? '—'}</td>
                    <td>
                      <span className={`${styles.badge} ${p.isActive ? styles.active : styles.inactive}`}>
                        {p.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </td>
                    <td>
                      <Link href={`/patients/${p.patientId}`}>
                        <ArrowRight size={15} color="var(--color-muted, #64748b)" />
                      </Link>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      )}
    </div>
  );
}
