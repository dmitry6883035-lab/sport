import { useCallback, useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Box, Button, Typography, IconButton, CircularProgress, Paper, Stack, Chip,
} from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import AddIcon from '@mui/icons-material/Add';
import DeleteIcon from '@mui/icons-material/Delete';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import { workoutsApi } from '../api/client';
import type { WorkoutSessionDto } from '../api/client';
import WorkoutListItem from '../components/workout/WorkoutListItem';
import { addDays, formatWorkoutDate, getMonday, toDateOnly } from '../utils/dates';
import { hhMmSsToSeconds, secondsToHhMmSs } from '../utils/duration';
import { formatDistance } from '../utils/distance';

function formatCompactDuration(seconds: number) {
  if (!seconds) return '00:00';
  return secondsToHhMmSs(seconds).substring(0, 5);
}

function dayTimeLabel(dayTime: number) {
  switch (dayTime) {
    case 0: return 'Morning';
    case 1: return 'Evening';
    case 2: return 'Noon';
    case 3: return 'Night';
    default: return 'Session';
  }
}

function workoutSummary(workout: WorkoutSessionDto) {
  return workout.activities.reduce((summary, activity) => ({
    plannedSeconds: summary.plannedSeconds + hhMmSsToSeconds(activity.durationPlan),
    factSeconds: summary.factSeconds + hhMmSsToSeconds(activity.durationFact),
    plannedMeters: summary.plannedMeters + activity.valuePlan,
    factMeters: summary.factMeters + activity.valueFact,
  }), { plannedSeconds: 0, factSeconds: 0, plannedMeters: 0, factMeters: 0 });
}

export default function WorkoutsPage() {
  const navigate = useNavigate();
  const [workouts, setWorkouts] = useState<WorkoutSessionDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [dateFrom, setDateFrom] = useState(() => getMonday(new Date()));
  const dateTo = useMemo(() => addDays(dateFrom, 6), [dateFrom]);
  const weekSummary = workouts.reduce((summary, workout) => {
    const current = workoutSummary(workout);
    return {
      plannedSeconds: summary.plannedSeconds + current.plannedSeconds,
      factSeconds: summary.factSeconds + current.factSeconds,
      plannedMeters: summary.plannedMeters + current.plannedMeters,
      factMeters: summary.factMeters + current.factMeters,
    };
  }, { plannedSeconds: 0, factSeconds: 0, plannedMeters: 0, factMeters: 0 });

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const w = await workoutsApi.list({ from: toDateOnly(dateFrom), to: toDateOnly(dateTo), calendarId: 2 });
      setWorkouts(w.data.workouts);
    } finally {
      setLoading(false);
    }
  }, [dateFrom, dateTo]);

  useEffect(() => { load(); }, [load]);

  function changeWeek(direction: 'left' | 'right') {
    setDateFrom(prev => addDays(prev, direction === 'right' ? 7 : -7));
  }

  async function handleDelete(id: string) {
    await workoutsApi.delete(id);
    setWorkouts(prev => prev.filter(w => w.id !== id));
  }

  async function handleDuplicate(id: string) {
    const res = await workoutsApi.duplicate(id);
    setWorkouts(prev => [res.data, ...prev]);
  }

  return (
    <Box className="workout-window">
      <Box className="workout-window-hero">
        <Box>
          <Typography className="workout-eyebrow">Training window</Typography>
          <Typography component="h1">Current week</Typography>
          <Typography className="workout-window-range">
            {dateFrom.toLocaleDateString('ru-RU')} - {dateTo.toLocaleDateString('ru-RU')}
          </Typography>
        </Box>
        <Stack direction="row" spacing={1} className="workout-window-actions">
          <Button variant="outlined" onClick={() => navigate('/workouts/search')}>Search</Button>
          <Button variant="contained" startIcon={<AddIcon />} onClick={() => navigate('/workout/new')}>New workout</Button>
        </Stack>
      </Box>
      <Box className="workout-week-strip">
        <IconButton onClick={() => changeWeek('left')}><ArrowBackIcon /></IconButton>
        <Box className="workout-stat">
          <span>Sessions</span>
          <strong>{workouts.length}</strong>
        </Box>
        <Box className="workout-stat">
          <span>Planned</span>
          <strong>{formatCompactDuration(weekSummary.plannedSeconds)}</strong>
        </Box>
        <Box className="workout-stat">
          <span>Actual</span>
          <strong>{formatCompactDuration(weekSummary.factSeconds)}</strong>
        </Box>
        <Box className="workout-stat">
          <span>Distance</span>
          <strong>{formatDistance(weekSummary.plannedMeters)}</strong>
        </Box>
        <IconButton onClick={() => changeWeek('right')}><ArrowForwardIcon /></IconButton>
      </Box>
      {loading ? (
        <Box className="workout-loading"><CircularProgress /></Box>
      ) : (
        <Box className="workout-list">
          {workouts.length === 0 && (
            <Box className="workout-empty-state">
              <span>No sessions scheduled</span>
              <strong>Build this training week</strong>
              <Button variant="contained" startIcon={<AddIcon />} onClick={() => navigate('/workout/new')}>Create workout</Button>
            </Box>
          )}
          {workouts.map(w => {
            const summary = workoutSummary(w);
            const title = w.activities.map(activity => activity.activityName).join(' + ') || 'Workout';
            return (
              <Paper key={w.id} className="workout-session-card" elevation={0} onClick={() => navigate(`/workout/${w.id}`)}>
                <Box className="workout-session-head">
                  <Box>
                    <Typography className="workout-session-date">
                      {formatWorkoutDate(w.workoutDate)}
                    </Typography>
                    <Typography component="h2">{title}</Typography>
                  </Box>
                  <Stack direction="row" spacing={0.75} onClick={e => e.stopPropagation()}>
                    <Chip label={dayTimeLabel(w.dayTime)} size="small" className="workout-daytime-chip" />
                    <IconButton size="small" color="success" onClick={() => handleDuplicate(w.id)}>
                      <ContentCopyIcon fontSize="small" />
                    </IconButton>
                    <IconButton size="small" color="error" onClick={() => handleDelete(w.id)}>
                      <DeleteIcon fontSize="small" />
                    </IconButton>
                  </Stack>
                </Box>
                <Box className="workout-session-metrics">
                  <span>Plan {formatCompactDuration(summary.plannedSeconds)} / {formatDistance(summary.plannedMeters)}</span>
                  <span>Fact {formatCompactDuration(summary.factSeconds)} / {formatDistance(summary.factMeters)}</span>
                </Box>
                {w.description && <Typography className="workout-session-description">{w.description}</Typography>}
                <Box className="workout-activity-list">
                  {w.activities.map(a => <WorkoutListItem key={a.id} item={a} />)}
                </Box>
              </Paper>
            );
          })}
        </Box>
      )}
    </Box>
  );
}
