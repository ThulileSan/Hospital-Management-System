import Link from 'next/link';
import { Building2, MapPin, UserCheck, Stethoscope, BadgePlus } from 'lucide-react';
import { getAllDepartments } from '@/lib/api';
import styles from './departments.module.scss';

export default async function DepartmentsPage() {
  let departments: Awaited<ReturnType<typeof getAllDepartments>> = [];
  let loadError = false;

  try {
    departments = await getAllDepartments();
  } catch {
    loadError = true;
  }

  return (
    <div>
      <div className={styles.pageHeader}>
        <div>
          <h1>Departments</h1>
          <p>Hospital organizational units and staffing</p>
        </div>
        <Link href="/departments/new" className={styles.addBtn}>
          <BadgePlus size={16} /> Add Department
        </Link>
      </div>

      {loadError && <div className={styles.errorAlert}>Failed to load departments. Please try again later.</div>}

      {!loadError && departments.length === 0 && (
        <div className={styles.empty}>No departments found. Create one to get started.</div>
      )}

      {!loadError && departments.length > 0 && (
        <div className={styles.cardsGrid}>
          {departments.map((dept) => (
            <Link
              key={dept.departmentId}
              href={`/departments/${dept.departmentId}`}
              className={styles.deptCard}
            >
              <div className={styles.cardTop}>
                <div className={styles.deptIcon}>
                  <Building2 size={20} />
                </div>
                <div>
                  <div className={styles.cardName}>{dept.name}</div>
                  <div className={styles.cardLocation}>
                    <MapPin size={11} style={{ display: 'inline', marginRight: 3 }} />
                    {dept.location}
                  </div>
                </div>
              </div>

              <div className={styles.cardDesc}>{dept.description}</div>

              <div className={styles.cardMeta}>
                <span className={styles.metaItem}>
                  <Stethoscope size={12} /> {dept.doctorCount} {dept.doctorCount === 1 ? 'Doctor' : 'Doctors'}
                </span>
                <span className={styles.metaItem}>
                  <UserCheck size={12} /> {dept.headDoctorName || 'No Head Doctor'}
                </span>
                <span className={`${styles.badge} ${dept.isActive ? styles.active : styles.inactive}`}>
                  {dept.isActive ? 'Active' : 'Inactive'}
                </span>
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
