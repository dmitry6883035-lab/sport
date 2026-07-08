import { useCallback, useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import {
  Box, Button, ButtonGroup, CircularProgress, FormControl, IconButton, InputLabel,
  Dialog, DialogActions, DialogContent, DialogTitle, MenuItem, Select, TextField, Tooltip, Typography,
} from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import AddIcon from '@mui/icons-material/Add';
import FavoriteBorderIcon from '@mui/icons-material/FavoriteBorder';
import NoteAddIcon from '@mui/icons-material/NoteAdd';
import PrintIcon from '@mui/icons-material/Print';
import FileDownloadIcon from '@mui/icons-material/FileDownload';
import { ActivityIcon } from '../components/ActivityIcon';
import { WeekPicker } from '../components/WeekPicker';
import {
  coachNotesApi,
  metricsApi,
  trainingApi,
  type MetricValueDto,
  type SaveCoachNoteRequest,
  type TrainingCalendarDto,
  type TrainingCalendarDayDto,
  type TrainingCalendarCoachNoteDto,
  type TrainingCalendarWeekDto,
  type WorkoutActivityItemDto,
  type WorkoutSessionDto,
} from '../api/client';
import { secondsToHhMmSs } from '../utils/duration';
import { downloadBlob } from '../utils/download';

const dayColumnFormatter = new Intl.DateTimeFormat('en-US', { weekday: 'long' });
const calendarTitleFormatter = new Intl.DateTimeFormat('en-US', { month: 'long', year: 'numeric' });
function formatCalendarTitle(date: string) {
  return calendarTitleFormatter.format(new Date(date));
}

function formatWeekRange(week: TrainingCalendarWeekDto) {
  const start = new Date(week.start).toLocaleDateString('en-GB', { day: '2-digit', month: 'short' });
  const end = new Date(week.end).toLocaleDateString('en-GB', { day: '2-digit', month: 'short' });
  return `${start} - ${end}`;
}

function formatSeconds(seconds: number) {
  if (!seconds) return '-';
  return secondsToHhMmSs(seconds).substring(0, 5);
}

function formatKm(meters: number) {
  return meters ? `${(meters / 1000).toFixed(1)} km` : '-';
}

const CALENDAR_STATE_KEY = 'training-calendar-state';

function readCalendarState(): { selectedDate?: string; weeks?: number } {
  try {
    const raw = sessionStorage.getItem(CALENDAR_STATE_KEY);
    return raw ? JSON.parse(raw) as { selectedDate?: string; weeks?: number } : {};
  } catch {
    return {};
  }
}

function writeCalendarState(state: { selectedDate?: string; weeks: number }) {
  sessionStorage.setItem(CALENDAR_STATE_KEY, JSON.stringify(state));
}

function activityClassName(activityName: string) {
  const normalized = activityName.toLowerCase();
  if (normalized.includes('bike') || normalized.includes('cycling')) return 'tp-activity-bike';
  if (normalized.includes('swim')) return 'tp-activity-swim';
  if (normalized.includes('run')) return 'tp-activity-run';
  if (normalized.includes('rest')) return 'tp-activity-rest';
  if (normalized.includes('gym') || normalized.includes('strength')) return 'tp-activity-strength';
  return 'tp-activity-other';
}

function workoutTitle(workout: WorkoutSessionDto) {
  if (workout.activities.length === 0) return 'Workout';
  return workout.activities.map(activity => activity.activityName).join(' + ');
}

function isDateOnlyDescription(text: string) {
  return /^\d{2}\.\d{2}\.\d{4}(\s+\d{1,2}:\d{2}(:\d{2})?)?\s*$/.test(text.trim());
}

function workoutBodyText(workout: WorkoutSessionDto) {
  const description = workout.description?.trim();
  const preActivityComment = workout.preActivityComment?.trim();
  if (description && !isDateOnlyDescription(description)) return description;
  if (preActivityComment) return preActivityComment;
  const fromActivities = workout.activities
    .map(activity => activity.placeTitle?.trim())
    .filter((title): title is string => Boolean(title))
    .filter((title, index, titles) => titles.indexOf(title) === index)
    .join('\n');
  if (fromActivities) return fromActivities;
  return description || 'No description';
}

function dayTimeClass(dayTime: number) {
  switch (dayTime) {
    case 0: return 'dayTime_Morning';
    case 1: return 'dayTime_Evening';
    case 2: return 'dayTime_Noon';
    case 3: return 'dayTime_Night';
    default: return 'dayTime_Morning';
  }
}

function noteTypeClass(typeName: string, needsAttention: boolean) {
  const normalized = typeName.replace(/\s+/g, '').toLowerCase();
  const map: Record<string, string> = {
    message: 'noteMessage',
    attention: 'noteAttention',
    meeting: 'noteMeeting',
    illness: 'noteIllness',
    target: 'noteTarget',
    pharma: 'notePharma',
    womancycle: 'noteWomanCycle',
    trainingcamp: 'noteTrainingCamp',
    controlworkout: 'noteControlWorkout',
    trip: 'noteTrip',
  };
  const baseClass = map[normalized] ?? 'noteOther';
  return needsAttention && !baseClass.endsWith('New') ? `${baseClass}New` : baseClass;
}

function CalendarActivityGlyph({ activity }: { activity: Pick<WorkoutActivityItemDto, 'activityName'> }) {
  return <ActivityIcon name={activity.activityName} fontSize="small" sx={{ mr: 0.5 }} />;
}

function CalendarWorkout({ workout }: { workout: WorkoutSessionDto }) {
  const navigate = useNavigate();
  const primaryActivity = workout.activities[0];
  const title = workoutTitle(workout);
  const plannedSeconds = workout.activities.reduce((sum, activity) => sum + durationToSeconds(activity.durationPlan), 0);
  const factSeconds = workout.activities.reduce((sum, activity) => sum + durationToSeconds(activity.durationFact), 0);
  const plannedMeters = workout.activities.reduce((sum, activity) => sum + activity.valuePlan, 0);
  const factMeters = workout.activities.reduce((sum, activity) => sum + activity.valueFact, 0);

  return (
    <div
      className={`tp-workout-card ${primaryActivity ? activityClassName(primaryActivity.activityName) : 'tp-activity-other'}`}
      role="button"
      tabIndex={0}
      onClick={() => navigate(`/workout/${workout.id}`)}
      onKeyDown={(event) => {
        if (event.key === 'Enter' || event.key === ' ') navigate(`/workout/${workout.id}`);
      }}
    >
      <div className="tp-workout-card-head">
        {primaryActivity && <CalendarActivityGlyph activity={primaryActivity} />}
        <span>{title}</span>
      </div>
      <div className="tp-workout-card-body">
        {workoutBodyText(workout)}
      </div>
      <div className="tp-workout-card-footer">
        <span>P: {formatSeconds(plannedSeconds)} / {formatKm(plannedMeters)}</span>
        <span>A: {formatSeconds(factSeconds)} / {formatKm(factMeters)}</span>
      </div>
    </div>
  );
}

function durationToSeconds(value: string) {
  const [hours, minutes, seconds] = value.split(':').map(Number);
  return (hours || 0) * 3600 + (minutes || 0) * 60 + (seconds || 0);
}

function CalendarDay({ day }: { day: TrainingCalendarDayDto }) {
  const navigate = useNavigate();
  const openMetricDialog = useCalendarMetricsDialog();
  const openNoteDialog = useCalendarNoteDialog();
  const hasDayContent = day.coachNotes.length > 0
    || day.competitions.length > 0
    || day.slots.some(slot => slot.workouts.length > 0 || day.metricValues.some(metric => metric.dayTime === slot.dayTime));

  return (
    <div className={`tp-calendar-day${day.isToday ? ' is-today' : ''}`}>
      <div className="tp-day-header">
        <span>{dayColumnFormatter.format(new Date(day.date)).toUpperCase()}</span>
        <strong>{new Date(day.date).getDate()}</strong>
        <IconButton size="small" title="Add workout" onClick={() => navigate(`/workout/new?date=${day.date}`)}>
          <AddIcon fontSize="small" />
        </IconButton>
      </div>
      {day.coachNotes.length > 0 && (
        <div className="tp-note-strip">
          {day.coachNotes.map(note => (
            <Tooltip key={note.id} title={`${note.typeName}: ${note.message ?? ''}`}>
              <span
                className={`legacy-note-icon ${noteTypeClass(note.typeName, note.needsAttention)}`}
                aria-label={note.typeName}
                role="button"
                tabIndex={0}
                onClick={() => openNoteDialog(day.date, note)}
                onKeyDown={event => {
                  if (event.key === 'Enter' || event.key === ' ') openNoteDialog(day.date, note);
                }}
              />
            </Tooltip>
          ))}
        </div>
      )}
      {day.competitions.map(comp => (
        <span key={comp.id} className="tp-competition">{comp.title}</span>
      ))}
      {day.slots.map(slot => (
        <div
          key={slot.dayTime}
          className={`tp-day-slot ${dayTimeClass(slot.dayTime)}`}
        >
          {(slot.workouts.length > 0 || day.metricValues.some(metric => metric.dayTime === slot.dayTime)) && (
            <span className="tp-slot-label">{slot.title}</span>
          )}
          {slot.workouts.map(workout => <CalendarWorkout key={workout.id} workout={workout} />)}
          {day.metricValues.filter(metric => metric.dayTime === slot.dayTime).map(metric => (
            <span key={metric.id} className="tp-metric-chip" onClick={() => openMetricDialog(day.date, slot.dayTime)}>
              {metric.value} {metric.metricShortName}
            </span>
          ))}
        </div>
      ))}
      {!hasDayContent && (
        <div className="tp-day-empty">
          <span>Open slot</span>
          <strong>Plan the day</strong>
        </div>
      )}
      <div className="tp-day-actions">
        <Button size="small" startIcon={<FavoriteBorderIcon />} onClick={() => openMetricDialog(day.date, 0)}>Metric</Button>
        <Button size="small" startIcon={<NoteAddIcon />} onClick={() => openNoteDialog(day.date)}>Note</Button>
      </div>
    </div>
  );
}

let openMetricsDialogRef: (date: string, dayTime: number) => void = () => {};
let openNoteDialogRef: (date: string, note?: TrainingCalendarCoachNoteDto) => void = () => {};

function useCalendarMetricsDialog() {
  return openMetricsDialogRef;
}

function useCalendarNoteDialog() {
  return openNoteDialogRef;
}

function WeekTotals({ week }: { week: TrainingCalendarWeekDto }) {
  return (
    <div className="tp-week-summary">
      <div className="tp-summary-header">
        <span>TOTAL</span>
        <strong>{formatWeekRange(week)}</strong>
      </div>
      <div className="tp-summary-total">
        <span>Planned</span>
        <strong>{formatSeconds(week.totalPlannedSeconds)}</strong>
      </div>
      <div className="tp-summary-total">
        <span>Actual</span>
        <strong>{formatSeconds(week.totalFactSeconds)}</strong>
      </div>
      {week.activityValues.map(activity => (
        <div key={activity.activityId} className="tp-summary-activity">
          <ActivityIcon name={activity.activityName} fontSize="small" />
          <div>
            <strong>{activity.activityName}</strong>
            <span>P {formatKm(activity.valuePlan)} / A {formatKm(activity.valueFact)}</span>
          </div>
        </div>
      ))}
    </div>
  );
}

export default function TrainingCalendarPage() {
  const location = useLocation();
  const navigate = useNavigate();
  const storedCalendarState = readCalendarState();
  const query = new URLSearchParams(location.search);
  const querySelectedDate = query.get('selectedDate') ?? storedCalendarState.selectedDate ?? undefined;
  const queryUserId = query.get('userId') ?? undefined;
  const queryWeeks = Math.min(4, Math.max(1, Number(query.get('weeks')) || storedCalendarState.weeks || 1));
  const [calendar, setCalendar] = useState<TrainingCalendarDto | null>(null);
  const [selectedDate, setSelectedDate] = useState<string | undefined>(querySelectedDate);
  const [weeks, setWeeks] = useState(queryWeeks);
  const [loading, setLoading] = useState(true);
  const [metricDialog, setMetricDialog] = useState<null | { date: string; dayTime: number; values: MetricValueDto[] }>(null);
  const [noteDialog, setNoteDialog] = useState<null | (SaveCoachNoteRequest & { id?: string })>(null);
  const [librarySearch, setLibrarySearch] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const response = await trainingApi.calendar({
        selectedDate,
        weeks,
        calendarId: 2,
        userId: queryUserId,
      });
      setCalendar(response.data);
    } finally {
      setLoading(false);
    }
  }, [selectedDate, weeks, queryUserId]);

  const athleteName = queryUserId && calendar?.subjectUser && calendar.subjectUser.id === queryUserId
    ? calendar.subjectUser.displayName
    : null;

  useEffect(() => { load(); }, [load]);

  useEffect(() => {
    if (!calendar) return;
    writeCalendarState({ selectedDate: calendar.selectedDate, weeks: calendar.weeksCount });
  }, [calendar]);

  function syncCalendarUrl(nextDate?: string, nextWeeks?: number) {
    const params = new URLSearchParams(location.search);
    const date = nextDate ?? selectedDate;
    const weeksCount = nextWeeks ?? weeks;
    if (date) params.set('selectedDate', date);
    else params.delete('selectedDate');
    if (weeksCount !== 1) params.set('weeks', String(weeksCount));
    else params.delete('weeks');
    writeCalendarState({ selectedDate: date, weeks: weeksCount });
    const search = params.toString();
    navigate({ pathname: location.pathname, search: search ? `?${search}` : '' }, { replace: true });
  }

  function moveTo(date: string) {
    setSelectedDate(date);
    syncCalendarUrl(date, undefined);
  }

  function changeWeeks(count: number) {
    setWeeks(count);
    syncCalendarUrl(undefined, count);
  }

  openMetricsDialogRef = async (date: string, dayTime: number) => {
    const response = await metricsApi.values({ date, dayTime });
    setMetricDialog({ date, dayTime, values: response.data.values });
  };

  openNoteDialogRef = async (date: string, note?: TrainingCalendarCoachNoteDto) => {
    if (!note) {
      setNoteDialog({ start: date, end: date, noteType: 0, message: '' });
      return;
    }
    const response = await coachNotesApi.get(note.id);
    setNoteDialog({
      id: response.data.id,
      start: response.data.start,
      end: response.data.end,
      noteType: response.data.noteType,
      message: response.data.message,
    });
  };

  async function saveMetricDialog() {
    if (!metricDialog) return;
    await metricsApi.saveValues({
      date: metricDialog.date,
      dayTime: metricDialog.dayTime,
      values: metricDialog.values.map(value => ({ metricId: value.metricId, value: value.value })),
    });
    setMetricDialog(null);
    await load();
  }

  async function deleteMetricDialog() {
    if (!metricDialog) return;
    await metricsApi.deleteValues({ date: metricDialog.date, dayTime: metricDialog.dayTime });
    setMetricDialog(null);
    await load();
  }

  async function saveNoteDialog() {
    if (!noteDialog) return;
    if (noteDialog.id) {
      await coachNotesApi.update(noteDialog.id, noteDialog);
    } else {
      await coachNotesApi.create(noteDialog);
    }
    setNoteDialog(null);
    await load();
  }

  async function deleteNoteDialog() {
    if (!noteDialog?.id) return;
    await coachNotesApi.delete(noteDialog.id);
    setNoteDialog(null);
    await load();
  }

  async function exportICal() {
    const response = await trainingApi.exportICal({ selectedDate, weeks, calendarId: 2, userId: queryUserId });
    downloadBlob(response.data, 'sportinme-calendar.ics');
  }

  const libraryWorkouts = calendar?.weeks
    .flatMap(week => week.days)
    .flatMap(day => day.slots)
    .flatMap(slot => slot.workouts)
    .filter(workout => {
      const text = `${workoutTitle(workout)} ${workout.description ?? ''} ${workout.tags ?? ''}`.toLowerCase();
      return text.includes(librarySearch.toLowerCase());
    }) ?? [];
  const calendarStats = calendar?.weeks.reduce((totals, week) => ({
    plannedSeconds: totals.plannedSeconds + week.totalPlannedSeconds,
    factSeconds: totals.factSeconds + week.totalFactSeconds,
    plannedMeters: totals.plannedMeters + week.activityValues.reduce((sum, activity) => sum + activity.valuePlan, 0),
    factMeters: totals.factMeters + week.activityValues.reduce((sum, activity) => sum + activity.valueFact, 0),
    workouts: totals.workouts + week.days
      .flatMap(day => day.slots)
      .reduce((sum, slot) => sum + slot.workouts.length, 0),
  }), { plannedSeconds: 0, factSeconds: 0, plannedMeters: 0, factMeters: 0, workouts: 0 })
    ?? { plannedSeconds: 0, factSeconds: 0, plannedMeters: 0, factMeters: 0, workouts: 0 };

  return (
    <Box component="div" className="tp-coach-board">
        <section className="tp-calendar-hero">
          <div className="tp-calendar-hero-copy">
            <span>Coach command center</span>
            <h1>{athleteName ? `Календарь: ${athleteName}` : (calendar ? formatCalendarTitle(calendar.selectedDate) : 'Training calendar')}</h1>
            <p>{athleteName ? 'Просмотр тренировочного календаря спортсмена.' : 'Plan the week, review load, and jump into every workout from one focused workspace.'}</p>
          </div>
          <div className="tp-calendar-hero-actions">
            <ButtonGroup variant="contained">
              <Button onClick={() => calendar && moveTo(calendar.previousDate)}><ArrowBackIcon /></Button>
              <Button onClick={() => calendar && moveTo(calendar.nextDate)}><ArrowForwardIcon /></Button>
            </ButtonGroup>
            {calendar && (
              <WeekPicker
                variant="icon"
                weekStart={calendar.selectedDate}
                onSelect={moveTo}
              />
            )}
            <Button variant="outlined" onClick={() => moveTo(new Date().toISOString().slice(0, 10))}>Today</Button>
            <FormControl size="small" className="tp-weeks-control">
              <InputLabel>Weeks</InputLabel>
              <Select value={weeks} label="Weeks" onChange={event => changeWeeks(Number(event.target.value))}>
                {[1, 2, 3, 4].map(value => <MenuItem key={value} value={value}>{value}</MenuItem>)}
              </Select>
            </FormControl>
          </div>
        </section>
        <section className="tp-calendar-kpis" aria-label="Calendar summary">
          <div>
            <span>Planned time</span>
            <strong>{formatSeconds(calendarStats.plannedSeconds)}</strong>
          </div>
          <div>
            <span>Actual time</span>
            <strong>{formatSeconds(calendarStats.factSeconds)}</strong>
          </div>
          <div>
            <span>Sessions</span>
            <strong>{calendarStats.workouts}</strong>
          </div>
          <div>
            <span>Distance</span>
            <strong>{formatKm(calendarStats.plannedMeters)}</strong>
          </div>
        </section>
        <section className="tp-command-layout">
          <aside className="tp-library-panel tp-dashboard-panel">
            <div className="tp-library-head">
              <strong>Workout Library</strong>
              <button type="button" onClick={() => navigate('/workout/new')}>+ New</button>
            </div>
            <TextField
              size="small"
              placeholder="Search"
              value={librarySearch}
              onChange={event => setLibrarySearch(event.target.value)}
              fullWidth
              sx={{ mb: 1.5 }}
            />
            <div className="tp-library-tools">
              <span>Sort</span>
              <span>Filter</span>
            </div>
            <Typography variant="caption" sx={{ display: 'block', mb: 1 }}>My Library {libraryWorkouts.length}</Typography>
            <div className="tp-library-list">
              {libraryWorkouts.map(workout => (
                <div key={workout.id} className="tp-library-item" onClick={() => navigate(`/workout/${workout.id}`)}>
                  <strong>{workoutTitle(workout)}</strong>
                  <span>{formatSeconds(workout.activities.reduce((sum, activity) => sum + durationToSeconds(activity.durationPlan), 0))}</span>
                </div>
              ))}
              {libraryWorkouts.length === 0 && (
                <div className="tp-library-empty">
                  <strong>No workouts found</strong>
                  <span>Try another search or create a new workout.</span>
                </div>
              )}
            </div>
          </aside>
          <section className="tp-calendar-main">
            <div className="tp-calendar-toolbar">
              <div className="tp-athlete">
                <div className="tp-avatar">{(athleteName ?? 'SI').slice(0, 2).toUpperCase()}</div>
                <div>
                  <span>{athleteName ? 'Athlete calendar' : 'SportInMe'}</span>
                  <h2>{athleteName ?? 'Weekly training board'}</h2>
                </div>
              </div>
              <div className="tp-toolbar-actions">
                <Button startIcon={<FileDownloadIcon />} onClick={exportICal}>Outlook</Button>
                <Button startIcon={<PrintIcon />} onClick={() => window.print()}>Print</Button>
              </div>
            </div>

            {loading && <Box sx={{ display: 'flex', justifyContent: 'center', pt: 4 }}><CircularProgress /></Box>}

            {!loading && calendar?.weeks.map(week => (
              <section key={week.start} className="tp-week">
                <div className="tp-week-head">
                  <div>
                    <span>Week focus</span>
                    <WeekPicker
                      weekStart={week.start}
                      label={formatWeekRange(week)}
                      onSelect={moveTo}
                    />
                  </div>
                  {week.mesocycles.length > 0 && (
                    <div className="tp-mesocycles">
                      {week.mesocycles.map(mesocycle => (
                        <span key={mesocycle.id} style={{ backgroundColor: mesocycle.color }}>
                          {mesocycle.name}
                        </span>
                      ))}
                    </div>
                  )}
                </div>
                <div className="tp-week-grid">
                  {week.days.map(day => <CalendarDay key={day.date} day={day} />)}
                  <WeekTotals week={week} />
                </div>
              </section>
            ))}
          </section>
        </section>
      <Dialog open={!!metricDialog} onClose={() => setMetricDialog(null)} fullWidth maxWidth="sm">
        <DialogTitle>Metrics</DialogTitle>
        <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
          <FormControl size="small" fullWidth>
            <InputLabel>Day time</InputLabel>
            <Select
              value={metricDialog?.dayTime ?? 0}
              label="Day time"
              onChange={async event => {
                if (!metricDialog) return;
                const response = await metricsApi.values({ date: metricDialog.date, dayTime: Number(event.target.value) });
                setMetricDialog({ date: metricDialog.date, dayTime: Number(event.target.value), values: response.data.values });
              }}
            >
              <MenuItem value={0}>Morning</MenuItem>
              <MenuItem value={2}>Noon</MenuItem>
              <MenuItem value={1}>Evening</MenuItem>
              <MenuItem value={3}>Night</MenuItem>
            </Select>
          </FormControl>
          {metricDialog?.values.map(metric => (
            <TextField
              key={metric.metricId}
              label={`${metric.metricName} (${metric.metricShortName})`}
              type="number"
              value={metric.value ?? ''}
              onChange={event => setMetricDialog(prev => prev && {
                ...prev,
                values: prev.values.map(value => value.metricId === metric.metricId
                  ? { ...value, value: event.target.value === '' ? undefined : Number(event.target.value) }
                  : value),
              })}
            />
          ))}
        </DialogContent>
        <DialogActions>
          <Button onClick={deleteMetricDialog}>Delete</Button>
          <Button onClick={() => setMetricDialog(null)}>Cancel</Button>
          <Button variant="contained" onClick={saveMetricDialog}>Save</Button>
        </DialogActions>
      </Dialog>
      <Dialog open={!!noteDialog} onClose={() => setNoteDialog(null)} fullWidth maxWidth="sm">
        <DialogTitle>Coach note</DialogTitle>
        <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
          <TextField
            label="Start"
            type="date"
            value={noteDialog?.start ?? ''}
            onChange={event => setNoteDialog(prev => prev && { ...prev, start: event.target.value })}
            slotProps={{ inputLabel: { shrink: true } }}
          />
          <TextField
            label="End"
            type="date"
            value={noteDialog?.end ?? ''}
            onChange={event => setNoteDialog(prev => prev && { ...prev, end: event.target.value || undefined })}
            slotProps={{ inputLabel: { shrink: true } }}
          />
          <FormControl size="small" fullWidth>
            <InputLabel>Type</InputLabel>
            <Select
              value={noteDialog?.noteType ?? 0}
              label="Type"
              onChange={event => setNoteDialog(prev => prev && { ...prev, noteType: Number(event.target.value) })}
            >
              <MenuItem value={0}>Message</MenuItem>
              <MenuItem value={1}>Meeting</MenuItem>
              <MenuItem value={2}>Trip</MenuItem>
              <MenuItem value={3}>Illness</MenuItem>
              <MenuItem value={4}>Attention</MenuItem>
              <MenuItem value={5}>Target</MenuItem>
              <MenuItem value={6}>Pharma</MenuItem>
              <MenuItem value={7}>WomanCycle</MenuItem>
              <MenuItem value={8}>TrainingCamp</MenuItem>
              <MenuItem value={9}>ControlWorkout</MenuItem>
              <MenuItem value={100}>Other</MenuItem>
            </Select>
          </FormControl>
          <TextField
            label="Message"
            multiline
            minRows={4}
            value={noteDialog?.message ?? ''}
            onChange={event => setNoteDialog(prev => prev && { ...prev, message: event.target.value })}
          />
        </DialogContent>
        <DialogActions>
          {noteDialog?.id && <Button onClick={deleteNoteDialog}>Delete</Button>}
          <Button onClick={() => setNoteDialog(null)}>Cancel</Button>
          <Button variant="contained" onClick={saveNoteDialog}>Save</Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
