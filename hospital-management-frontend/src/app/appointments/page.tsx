import Link from 'next/link';
import { CalendarPlus, CalendarDays, Search } from 'lucide-react';
import styles from './appointments.module.scss';

export default function AppointmentsHubPage() {
  return (
    <div>
      <div className={styles.pageHeader}>
        <div>
          <h1>Appointments</h1>
          <p>Schedule and manage patient appointments</p>
        </div>
        <Link href="/appointments/new" className={styles.addBtn}>
          <CalendarPlus size={16} /> Schedule Appointment
        </Link>
      </div>

      <div className={styles.hubGrid}>
        <Link href="/appointments/new" className={styles.hubCard}>
          <div className={styles.hubIcon}><CalendarPlus size={20} /></div>
          <span className={styles.hubLabel}>Schedule New Appointment</span>
          <span className={styles.hubDesc}>Book an appointment for a patient with an available doctor</span>
        </Link>
        <Link href="/patients" className={styles.hubCard}>
          <div className={styles.hubIcon}><Search size={20} /></div>
          <span className={styles.hubLabel}>Find a Patient</span>
          <span className={styles.hubDesc}>Look up a patient to view their appointment history</span>
        </Link>
        <Link href="/doctors" className={styles.hubCard}>
          <div className={styles.hubIcon}><CalendarDays size={20} /></div>
          <span className={styles.hubLabel}>Check Doctor Availability</span>
          <span className={styles.hubDesc}>View available doctors and their working hours</span>
        </Link>
      </div>
    </div>
  );
}
