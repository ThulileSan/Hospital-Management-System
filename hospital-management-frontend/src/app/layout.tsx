import type { Metadata } from 'next';
import Sidebar from '@/components/layout/Sidebar';
import ToastProvider from '@/components/toast/ToastProvider';
import '@/styles/main.scss';

export const metadata: Metadata = {
  title: 'MediCore — Hospital Management',
  description: 'Hospital Management System',
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body>
        <ToastProvider>
          <div className="app-wrapper">
            <Sidebar />
            <main className="main-content">
              {children}
            </main>
          </div>
        </ToastProvider>
      </body>
    </html>
  );
}
