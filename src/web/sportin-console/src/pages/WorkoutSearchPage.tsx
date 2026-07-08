import { useEffect, useMemo, useState } from 'react';
import {
  Box, Button, Checkbox, CircularProgress, FormControlLabel, Paper, Stack, TextField, Typography,
} from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { activitiesApi, workoutsApi, type ActivityDto, type WorkoutSessionDto } from '../api/client';
import { addDays, getMonday, toDateOnly } from '../utils/dates';
import { secondsToHhMmSs } from '../utils/duration';
import { formatDistance } from '../utils/distance';
import { downloadBlob } from '../utils/download';

function durationToSeconds(value: string) {
  const [hours, minutes, seconds] = value.split(':').map(Number);
  return (hours || 0) * 3600 + (minutes || 0) * 60 + (seconds || 0);
}

function activityTotals(workouts: WorkoutSessionDto[]) {
  const totals = new Map<number, {
    activityName: string;
    valuePlan: number;
    valueFact: number;
    durationPlan: number;
    durationFact: number;
  }>();

  for (const workout of workouts) {
    for (const activity of workout.activities) {
      const current = totals.get(activity.activityId) ?? {
        activityName: activity.activityName,
        valuePlan: 0,
        valueFact: 0,
        durationPlan: 0,
        durationFact: 0,
      };
      current.valuePlan += activity.valuePlan;
      current.valueFact += activity.valueFact;
      current.durationPlan += durationToSeconds(activity.durationPlan);
      current.durationFact += durationToSeconds(activity.durationFact);
      totals.set(activity.activityId, current);
    }
  }

  return Array.from(totals.values()).sort((a, b) => a.activityName.localeCompare(b.activityName));
}

export default function WorkoutSearchPage() {
  const navigate = useNavigate();
  const monday = getMonday(new Date());
  const [activities, setActivities] = useState<ActivityDto[]>([]);
  const [workouts, setWorkouts] = useState<WorkoutSessionDto[]>([]);
  const [from, setFrom] = useState(toDateOnly(monday));
  const [to, setTo] = useState(toDateOnly(addDays(monday, 6)));
  const [selectedActivities, setSelectedActivities] = useState<number[]>([]);
  const [tags, setTags] = useState('');
  const [loading, setLoading] = useState(false);
  const totals = useMemo(() => activityTotals(workouts), [workouts]);

  useEffect(() => {
    activitiesApi.list().then(response => setActivities(response.data.activities));
  }, []);

  async function search() {
    setLoading(true);
    try {
      const response = await workoutsApi.list({
        from,
        to,
        calendarId: 2,
        activityIds: selectedActivities,
        tags: tags || undefined,
      });
      setWorkouts(response.data.workouts);
    } finally {
      setLoading(false);
    }
  }

  async function exportCsv() {
    const response = await workoutsApi.export({
      from,
      to,
      calendarId: 2,
      activityIds: selectedActivities,
      tags: tags || undefined,
    });
    downloadBlob(response.data, 'workouts.csv');
  }

  function toggleActivity(activityId: number) {
    setSelectedActivities(prev => prev.includes(activityId)
      ? prev.filter(id => id !== activityId)
      : [...prev, activityId]);
  }

  return (
    <Box className="legacy-training-page" sx={{ px: 2, pb: 4 }}>
      <div className="legacy-subnav">
        <Button onClick={() => navigate('/training/calendar')}>Workouts</Button>
        <Button variant="contained">Search</Button>
      </div>
      <Paper sx={{ p: 2, mb: 2 }} className="legacy-well">
        <Stack direction={{ xs: 'column', md: 'row' }} spacing={2} sx={{ mb: 2 }}>
          <TextField label="Start" type="date" value={from} onChange={event => setFrom(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
          <TextField label="End" type="date" value={to} onChange={event => setTo(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
          <TextField label="Tags" value={tags} onChange={event => setTags(event.target.value)} />
          <Button variant="contained" onClick={search}>Search</Button>
          <Button onClick={exportCsv}>Excel</Button>
        </Stack>
        <Box sx={{ columnCount: { xs: 1, md: 3 } }}>
          {activities.map(activity => (
            <FormControlLabel
              key={activity.id}
              control={<Checkbox checked={selectedActivities.includes(activity.id)} onChange={() => toggleActivity(activity.id)} />}
              label={activity.name}
            />
          ))}
        </Box>
      </Paper>
      {loading && <Box sx={{ display: 'flex', justifyContent: 'center', pt: 4 }}><CircularProgress /></Box>}
      {!loading && (
        <>
          <Paper sx={{ overflow: 'auto', mb: 2 }}>
            <table className="legacy-table">
              <thead>
                <tr>
                  <th>Date</th>
                  <th>Activity</th>
                  <th>Plan</th>
                  <th>Actual</th>
                  <th>Tags</th>
                </tr>
              </thead>
              <tbody>
                {workouts.flatMap(workout => workout.activities.map(activity => (
                  <tr key={`${workout.id}-${activity.id}`} onClick={() => navigate(`/workout/${workout.id}`)}>
                    <td>{workout.workoutDate}</td>
                    <td>{activity.activityName}</td>
                    <td>{formatDistance(activity.valuePlan, activity.activityName)} / {activity.durationPlan}</td>
                    <td>{formatDistance(activity.valueFact, activity.activityName)} / {activity.durationFact}</td>
                    <td>{workout.tags}</td>
                  </tr>
                )))}
              </tbody>
            </table>
          </Paper>
          <Paper sx={{ p: 2 }}>
            <Typography variant="h6">TTL</Typography>
            {totals.map(total => (
              <Typography key={total.activityName}>
                {total.activityName}: P {formatDistance(total.valuePlan, total.activityName)} / {secondsToHhMmSs(total.durationPlan)}; A {formatDistance(total.valueFact, total.activityName)} / {secondsToHhMmSs(total.durationFact)}
              </Typography>
            ))}
          </Paper>
        </>
      )}
    </Box>
  );
}
