'use client';

import { useState, useEffect, useCallback } from 'react';
import { useSearchParams } from 'next/navigation';
import { Calendar, Check, X, Loader2 } from 'lucide-react';
import { getGoogleCalendarStatus, disconnectGoogleCalendar, getGoogleCalendarConnectUrl, ApiError } from '@/lib/api';
import { useToast } from '@/components/toast/ToastProvider';
import styles from '@/app/doctors/doctors.module.scss';

interface GoogleCalendarButtonProps {
  doctorId: number;
}

export function GoogleCalendarButton({ doctorId }: GoogleCalendarButtonProps) {
  const [connected, setConnected] = useState(false);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const { showToast } = useToast();
  const searchParams = useSearchParams();

  const checkStatus = useCallback(async () => {
    try {
      const res = await getGoogleCalendarStatus(doctorId);
      setConnected(res.connected);
    } catch {
      setConnected(false);
    } finally {
      setLoading(false);
    }
  }, [doctorId]);

  useEffect(() => {
    checkStatus();
  }, [checkStatus]);

  useEffect(() => {
    const calendarParam = searchParams.get('calendar');
    if (calendarParam === 'connected') {
      showToast('Google Calendar connected successfully', 'success');
      checkStatus();
    } else if (calendarParam === 'error') {
      const msg = searchParams.get('msg') || 'Failed to connect Google Calendar';
      showToast(msg, 'error');
    }
  }, [searchParams, showToast, checkStatus]);

  const handleConnect = () => {
    window.location.href = getGoogleCalendarConnectUrl(doctorId);
  };

  const handleDisconnect = async () => {
    setActionLoading(true);
    try {
      await disconnectGoogleCalendar(doctorId);
      setConnected(false);
      showToast('Google Calendar disconnected', 'success');
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : 'Failed to disconnect';
      showToast(msg, 'error');
    } finally {
      setActionLoading(false);
    }
  };

  if (loading) {
    return (
      <div className={styles.calendarStatus}>
        <Loader2 size={16} className="animate-spin" />
        <span>Checking Google Calendar…</span>
      </div>
    );
  }

  if (connected) {
    return (
      <div className={styles.calendarStatus}>
        <div className={styles.calendarConnected}>
          <Check size={16} />
          <span>Google Calendar Connected</span>
        </div>
        <button
          onClick={handleDisconnect}
          disabled={actionLoading}
          className={styles.disconnectBtn}
        >
          {actionLoading ? <Loader2 size={14} className="animate-spin" /> : <X size={14} />}
          Disconnect
        </button>
      </div>
    );
  }

  return (
    <button onClick={handleConnect} className={styles.connectBtn}>
      <Calendar size={16} />
      Connect Google Calendar
    </button>
  );
}
