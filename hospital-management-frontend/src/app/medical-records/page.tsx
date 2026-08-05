import Link from 'next/link';
import { FileText, FilePlus2, Search } from 'lucide-react';
import styles from './medical-records.module.scss';

export default function MedicalRecordsHubPage() {
  return (
    <div>
      <div className={styles.pageHeader}>
        <div>
          <h1>Medical Records</h1>
          <p>Clinical documentation and patient visit history</p>
        </div>
        <Link href="/medical-records/new" className={styles.addBtn}>
          <FilePlus2 size={16} /> New Medical Record
        </Link>
      </div>

      <div className={styles.hubGrid}>
        <Link href="/medical-records/new" className={styles.hubCard}>
          <div className={styles.hubIcon}><FilePlus2 size={20} /></div>
          <span className={styles.hubLabel}>Create Medical Record</span>
          <span className={styles.hubDesc}>Document a patient visit with diagnosis, treatment, and vitals</span>
        </Link>
        <Link href="/patients" className={styles.hubCard}>
          <div className={styles.hubIcon}><Search size={20} /></div>
          <span className={styles.hubLabel}>Find Patient Records</span>
          <span className={styles.hubDesc}>Search for a patient to view their full medical record timeline</span>
        </Link>
        <Link href="/doctors" className={styles.hubCard}>
          <div className={styles.hubIcon}><FileText size={20} /></div>
          <span className={styles.hubLabel}>Doctor Records</span>
          <span className={styles.hubDesc}>View doctors to see medical records they have authored</span>
        </Link>
      </div>
    </div>
  );
}
