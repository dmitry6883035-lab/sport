export function secondsToHhMmSs(seconds: number): string {
  const h = Math.floor(seconds / 3600);
  const m = Math.floor((seconds % 3600) / 60);
  const s = seconds % 60;
  return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
}

export function hhMmSsToSeconds(value: string): number {
  const parts = value.split(':');
  if (parts.length !== 3) return 0;
  const h = Number(parts[0]) || 0;
  const m = Number(parts[1]) || 0;
  const s = Number(parts[2]) || 0;
  return h * 3600 + m * 60 + s;
}

export function hhMmSsToDisplay(value: string): string {
  if (!value || value === '00:00:00') return '';
  return value.substring(0, 5);
}

export function timeInputToHhMmSs(hhmm: string): string {
  if (!hhmm) return '00:00:00';
  const [h = '0', m = '0'] = hhmm.split(':');
  return `${h.padStart(2, '0')}:${m.padStart(2, '0')}:00`;
}

export function hhMmSsToTimeInput(value: string): string {
  return hhMmSsToDisplay(value);
}
