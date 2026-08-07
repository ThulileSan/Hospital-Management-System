'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';
import {
  LayoutDashboard,
  Users,
  Stethoscope,
  CalendarDays,
  FileText,
  Building2,
  HeartPulse,
  Pill,
} from 'lucide-react';
import styles from './sidebar.module.scss';

interface NavItem {
  label: string;
  href: string;
  icon: React.ReactNode;
}

const navItems: NavItem[] = [
  { label: 'Dashboard',       href: '/',                icon: <LayoutDashboard /> },
  { label: 'Patients',        href: '/patients',        icon: <Users /> },
  { label: 'Doctors',         href: '/doctors',         icon: <Stethoscope /> },
  { label: 'Appointments',    href: '/appointments',    icon: <CalendarDays /> },
  { label: 'Medical Records', href: '/medical-records', icon: <FileText /> },
  { label: 'Drug Checker',    href: '/drug-interactions', icon: <Pill /> },
  { label: 'Departments',     href: '/departments',     icon: <Building2 /> },
];

export default function Sidebar() {
  const pathname = usePathname();

  const isActive = (href: string) =>
    href === '/' ? pathname === '/' : pathname.startsWith(href);

  return (
    <aside className={styles.sidebar}>
      <div className={styles.brand}>
        <div className={styles.brandIcon}>
          <HeartPulse size={18} />
        </div>
        <div>
          <div className={styles.brandName}>MediCore</div>
          <div className={styles.brandSub}>Hospital Management</div>
        </div>
      </div>

      <nav className={styles.nav}>
        <div className={styles.navSection}>
          <span className={styles.navLabel}>Main Menu</span>
          {navItems.map((item) => (
            <Link
              key={item.href}
              href={item.href}
              className={`${styles.navItem}${isActive(item.href) ? ` ${styles.active}` : ''}`}
            >
              {item.icon}
              {item.label}
            </Link>
          ))}
        </div>
      </nav>

      <div className={styles.footer}>v1.0.0 · Hospital MS</div>
    </aside>
  );
}
