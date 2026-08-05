'use client';

import { useState, useEffect } from 'react';
import Link from 'next/link';
import { Stethoscope, UserPlus, Phone, Mail, Clock } from 'lucide-react';
import { getAllDoctors, getAllDepartments } from '@/lib/api';
import type { DoctorDto, DepartmentDto } from '@/types';
import styles from './doctors.module.scss';

export default function DoctorsPage() {
  const [doctors, setDoctors] = useState<DoctorDto[]>([]);
  const [departments, setDepartments] = useState<DepartmentDto[]>([]);
  const [deptFilter, setDeptFilter] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const load = async () => {
      setLoading(true);
      setError(null);
      try {
        const [docs, depts] = await Promise.all([
          getAllDoctors(),
          getAllDepartments(),
        ]);
        setDoctors(docs);
        setDepartments(depts);
      } catch {
        setError('Failed to load doctors. Please try again.');
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  const filtered = deptFilter
    ? doctors.filter((d) => d.departmentId === Number(deptFilter))
    : doctors;

  const initials = (name: string) =>
    name.split(' ').map((n) => n[0]).join('').slice(0, 2).toUpperCase();

  const fmtTime = (t: string) => {
    if (!t) return '—';
    const parts = t.split(':');
    return `${parts[0]}:${parts[1]}`;
  };

  return (
    <div>
      <div className={styles.pageHeader}>
        <div>
          <h1>Doctors</h1>
          <p>Manage doctor profiles and availability</p>
        </div>
        <Link href="/doctors/new" className={styles.addBtn}>
          <UserPlus size={16} /> Add Doctor
        </Link>
      </div>

      <div className={styles.filterBar}>
        <select value={deptFilter} onChange={(e) => setDeptFilter(e.target.value)}>
          <option value="">All Departments</option>
          {departments.map((d) => (
            <option key={d.departmentId} value={d.departmentId}>
              {d.name}
            </option>
          ))}
        </select>
      </div>

      {error && <div className={styles.errorAlert}>{error}</div>}

      {loading && <div className={styles.loading}>Loading doctors…</div>}

      {!loading && !error && (
        <>
          {filtered.length === 0 ? (
            <div className={styles.empty}>No doctors found.</div>
          ) : (
            <div className={styles.cardsGrid}>
              {filtered.map((doc) => (
                <Link
                  key={doc.doctorId}
                  href={`/doctors/${doc.doctorId}`}
                  className={styles.doctorCard}
                >
                  <div className={styles.cardTop}>
                    <div className={styles.avatar}>{initials(doc.fullName)}</div>
                    <div>
                      <div className={styles.cardName}>{doc.displayName}</div>
                      {doc.specialization && (
                        <div className={styles.cardSpec}>{doc.specialization}</div>
                      )}
                      <div className={styles.cardDept}>{doc.departmentName}</div>
                    </div>
                  </div>

                  <div className={styles.badgeRow}>
                    <span className={`${styles.badge} ${doc.isAvailable ? styles.available : styles.unavailable}`}>
                      {doc.isAvailable ? 'Available' : 'Unavailable'}
                    </span>
                    <span className={`${styles.badge} ${doc.isActive ? styles.active : styles.inactive}`}>
                      {doc.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </div>

                  <div className={styles.cardMeta}>
                    {doc.phone && (
                      <span className={styles.metaItem}>
                        <Phone size={12} /> {doc.phone}
                      </span>
                    )}
                    {doc.email && (
                      <span className={styles.metaItem}>
                        <Mail size={12} /> {doc.email}
                      </span>
                    )}
                    <span className={styles.metaItem}>
                      <Clock size={12} /> {fmtTime(doc.workingHoursStart)}–{fmtTime(doc.workingHoursEnd)}
                    </span>
                  </div>
                </Link>
              ))}
            </div>
          )}
        </>
      )}
    </div>
  );
}
