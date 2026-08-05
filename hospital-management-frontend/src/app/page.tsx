import Link from 'next/link';
import {
  Stethoscope,
  Building2,
  UserCheck,
  CheckCircle2,
  UserPlus,
  CalendarPlus,
  BadgePlus,
  LayoutDashboard,
} from 'lucide-react';
import { getAllDoctors, getAllDepartments, getAvailableDoctors, getActiveDepartments } from '@/lib/api';
import styles from './page.module.scss';

export default async function DashboardPage() {
  const [doctorsRes, departmentsRes, availableRes, activeDeptsRes] = await Promise.allSettled([
    getAllDoctors(),
    getAllDepartments(),
    getAvailableDoctors(),
    getActiveDepartments(),
  ]);

  const totalDoctors      = doctorsRes.status      === 'fulfilled' ? doctorsRes.value.length      : null;
  const totalDepartments  = departmentsRes.status  === 'fulfilled' ? departmentsRes.value.length  : null;
  const availableDoctors  = availableRes.status    === 'fulfilled' ? availableRes.value.length    : null;
  const activeDepartments = activeDeptsRes.status  === 'fulfilled' ? activeDeptsRes.value.length  : null;

  const stats = [
    { label: 'Total Doctors',       value: totalDoctors,      icon: <Stethoscope size={18} />, color: 'blue'  },
    { label: 'Total Departments',   value: totalDepartments,  icon: <Building2   size={18} />, color: 'green' },
    { label: 'Available Doctors',   value: availableDoctors,  icon: <UserCheck   size={18} />, color: 'amber' },
    { label: 'Active Departments',  value: activeDepartments, icon: <CheckCircle2 size={18} />, color: 'teal' },
  ] as const;

  const actions = [
    { label: 'Register Patient',       desc: 'Enroll a new patient into the system',     href: '/patients/new',     icon: <UserPlus size={20} /> },
    { label: 'Schedule Appointment',   desc: 'Book an appointment for a patient',         href: '/appointments/new', icon: <CalendarPlus size={20} /> },
    { label: 'Add Doctor',             desc: 'Onboard a new doctor to a department',      href: '/doctors/new',      icon: <Stethoscope size={20} /> },
    { label: 'Add Department',         desc: 'Create a new hospital department unit',     href: '/departments/new',  icon: <BadgePlus size={20} /> },
  ];

  return (
    <div className={styles.dashboard}>
      <div className={styles.welcome}>
        <h1 className={styles.welcomeTitle}>
          <LayoutDashboard size={28} style={{ display: 'inline', marginRight: 10, verticalAlign: 'middle' }} />
          Dashboard
        </h1>
        <p className={styles.welcomeSub}>Hospital Management System overview</p>
      </div>

      <section className={styles.section}>
        <p className={styles.sectionTitle}>Overview</p>
        <div className={styles.statsGrid}>
          {stats.map((s) => (
            <div key={s.label} className={styles.statCard}>
              <div className={styles.statTop}>
                <span className={styles.statLabel}>{s.label}</span>
                <span className={`${styles.statIcon} ${styles[s.color]}`}>{s.icon}</span>
              </div>
              {s.value !== null
                ? <span className={styles.statValue}>{s.value}</span>
                : <span className={styles.statError}>Unavailable</span>
              }
            </div>
          ))}
        </div>
      </section>

      <section className={styles.section}>
        <p className={styles.sectionTitle}>Quick Actions</p>
        <div className={styles.actionsGrid}>
          {actions.map((a) => (
            <Link key={a.href} href={a.href} className={styles.actionCard}>
              <div className={styles.actionIcon}>{a.icon}</div>
              <span className={styles.actionLabel}>{a.label}</span>
              <span className={styles.actionDesc}>{a.desc}</span>
            </Link>
          ))}
        </div>
      </section>
    </div>
  );
}
