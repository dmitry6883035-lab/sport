import { useMemo, useState } from 'react';
import { IconButton, Popover } from '@mui/material';
import CalendarMonthIcon from '@mui/icons-material/CalendarMonth';
import ChevronLeftIcon from '@mui/icons-material/ChevronLeft';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import { addDays, getMonday, toDateOnly } from '../utils/dates';

const weekdayLabels = ['Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa', 'Su'];
const monthFormatter = new Intl.DateTimeFormat('en-GB', { month: 'long' });

function parseDateOnly(value: string): Date {
  return new Date(`${value}T12:00:00`);
}

function isSameDay(a: Date, b: Date): boolean {
  return a.getFullYear() === b.getFullYear() && a.getMonth() === b.getMonth() && a.getDate() === b.getDate();
}

function buildMonthGrid(viewMonth: Date): Date[] {
  const first = new Date(viewMonth.getFullYear(), viewMonth.getMonth(), 1);
  const start = getMonday(first);
  const lastOfMonth = new Date(viewMonth.getFullYear(), viewMonth.getMonth() + 1, 0);
  const days: Date[] = [];
  let cursor = start;
  while (cursor <= lastOfMonth || days.length % 7 !== 0) {
    days.push(new Date(cursor));
    cursor = addDays(cursor, 1);
    if (days.length >= 42) break;
  }
  return days;
}

function isInWeek(day: Date, weekStart: string): boolean {
  const monday = parseDateOnly(weekStart);
  const sunday = addDays(monday, 6);
  const time = day.getTime();
  return time >= monday.getTime() && time <= sunday.getTime();
}

type WeekPickerProps = {
  weekStart: string;
  onSelect: (date: string) => void;
  label?: string;
  variant?: 'label' | 'icon';
};

export function WeekPicker({ weekStart, onSelect, label, variant = 'label' }: WeekPickerProps) {
  const [anchorEl, setAnchorEl] = useState<HTMLElement | null>(null);
  const [viewMonth, setViewMonth] = useState(() => parseDateOnly(weekStart));
  const today = useMemo(() => {
    const now = new Date();
    now.setHours(12, 0, 0, 0);
    return now;
  }, []);
  const days = useMemo(() => buildMonthGrid(viewMonth), [viewMonth]);
  const open = Boolean(anchorEl);

  function openPicker(event: React.MouseEvent<HTMLElement>) {
    setViewMonth(parseDateOnly(weekStart));
    setAnchorEl(event.currentTarget);
  }

  function closePicker() {
    setAnchorEl(null);
  }

  function selectDay(day: Date) {
    onSelect(toDateOnly(getMonday(day)));
    closePicker();
  }

  function shiftMonth(delta: number) {
    setViewMonth(prev => new Date(prev.getFullYear(), prev.getMonth() + delta, 1));
  }

  function shiftYear(delta: number) {
    setViewMonth(prev => new Date(prev.getFullYear() + delta, prev.getMonth(), 1));
  }

  return (
    <>
      {variant === 'icon' ? (
        <IconButton
          className="tp-week-picker-icon"
          onClick={openPicker}
          aria-label="Choose week"
          size="small"
        >
          <CalendarMonthIcon />
        </IconButton>
      ) : (
        <button type="button" className="tp-week-picker-trigger" onClick={openPicker}>
          <span>{label}</span>
          <CalendarMonthIcon fontSize="small" />
        </button>
      )}
      <Popover
        open={open}
        anchorEl={anchorEl}
        onClose={closePicker}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'left' }}
        transformOrigin={{ vertical: 'top', horizontal: 'left' }}
        slotProps={{ paper: { className: 'tp-week-picker-popover' } }}
      >
        <div className="tp-week-picker">
          <div className="tp-week-picker-head">
            <div className="tp-week-picker-nav">
              <IconButton size="small" onClick={() => shiftMonth(-1)} aria-label="Previous month">
                <ChevronLeftIcon fontSize="small" />
              </IconButton>
              <strong>{monthFormatter.format(viewMonth)}</strong>
              <IconButton size="small" onClick={() => shiftMonth(1)} aria-label="Next month">
                <ChevronRightIcon fontSize="small" />
              </IconButton>
            </div>
            <div className="tp-week-picker-nav">
              <IconButton size="small" onClick={() => shiftYear(-1)} aria-label="Previous year">
                <ChevronLeftIcon fontSize="small" />
              </IconButton>
              <strong>{viewMonth.getFullYear()}</strong>
              <IconButton size="small" onClick={() => shiftYear(1)} aria-label="Next year">
                <ChevronRightIcon fontSize="small" />
              </IconButton>
            </div>
          </div>
          <div className="tp-week-picker-weekdays">
            {weekdayLabels.map(name => <span key={name}>{name}</span>)}
          </div>
          <div className="tp-week-picker-grid">
            {days.map(day => {
              const inMonth = day.getMonth() === viewMonth.getMonth();
              const selected = isInWeek(day, weekStart);
              const isToday = isSameDay(day, today);
              return (
                <button
                  key={toDateOnly(day)}
                  type="button"
                  className={[
                    'tp-week-picker-day',
                    !inMonth && 'tp-week-picker-day-outside',
                    selected && 'tp-week-picker-day-selected',
                    isToday && 'tp-week-picker-day-today',
                  ].filter(Boolean).join(' ')}
                  onClick={() => selectDay(day)}
                >
                  {day.getDate()}
                </button>
              );
            })}
          </div>
        </div>
      </Popover>
    </>
  );
}
