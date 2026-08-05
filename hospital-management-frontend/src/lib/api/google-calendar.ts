import { request } from './_request';

interface GoogleCalendarStatus {
  connected: boolean;
}

export const getGoogleCalendarStatus = (doctorId: number) =>
  request<GoogleCalendarStatus>(`/googlecalendar/status/${doctorId}`);

export const disconnectGoogleCalendar = (doctorId: number) =>
  request<{ message: string }>(`/googlecalendar/disconnect/${doctorId}`, {
    method: 'DELETE',
  });

export function getGoogleCalendarConnectUrl(doctorId: number): string {
  const base = process.env.NEXT_PUBLIC_API_URL;
  return `${base}/googlecalendar/connect/${doctorId}`;
}
