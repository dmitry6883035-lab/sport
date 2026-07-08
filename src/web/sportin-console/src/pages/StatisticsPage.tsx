import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  Box, Button, FormControl, InputLabel, MenuItem, Paper, Select, Stack, TextField, Typography,
} from '@mui/material';
import { statisticsApi, type MetricsStatisticsDto, type PlannedActualStatisticsDto } from '../api/client';
import { addDays, getMonday, toDateOnly } from '../utils/dates';
import { secondsToHhMmSs } from '../utils/duration';
import { formatDistance } from '../utils/distance';
import { downloadBlob } from '../utils/download';

type Mode = 'charts' | 'tables' | 'metrics';

export default function StatisticsPage() {
  const monday = getMonday(new Date());
  const [mode, setMode] = useState<Mode>('charts');
  const [start, setStart] = useState(toDateOnly(monday));
  const [end, setEnd] = useState(toDateOnly(addDays(monday, 6)));
  const [dayTime, setDayTime] = useState(0);
  const [plannedActual, setPlannedActual] = useState<PlannedActualStatisticsDto | null>(null);
  const [metrics, setMetrics] = useState<MetricsStatisticsDto | null>(null);
  const maxDuration = useMemo(() => Math.max(1, ...(plannedActual?.activities.map(a => Math.max(a.durationPlanSeconds, a.durationFactSeconds)) ?? [1])), [plannedActual]);

  const load = useCallback(async () => {
    if (mode === 'metrics') {
      const response = await statisticsApi.metrics({ start, end, dayTime });
      setMetrics(response.data);
      return;
    }
    const response = await statisticsApi.plannedActual({ start, end });
    setPlannedActual(response.data);
  }, [dayTime, end, mode, start]);

  useEffect(() => {
    load();
  }, [load]);

  async function exportCurrent() {
    if (mode === 'metrics') {
      const response = await statisticsApi.metricsExport({ start, end, dayTime });
      downloadBlob(response.data, 'metrics.csv');
      return;
    }
    const response = await statisticsApi.plannedActualExport({ start, end });
    downloadBlob(response.data, 'planned-actual.csv');
  }

  return (
    <Box className="legacy-training-page" sx={{ px: 2, pb: 4 }}>
      <div className="legacy-subnav">
        <Button variant={mode === 'charts' ? 'contained' : 'text'} onClick={() => setMode('charts')}>Statistics</Button>
        <Button variant={mode === 'tables' ? 'contained' : 'text'} onClick={() => setMode('tables')}>Tables</Button>
        <Button variant={mode === 'metrics' ? 'contained' : 'text'} onClick={() => setMode('metrics')}>Metrics</Button>
      </div>
      <Paper className="legacy-well" sx={{ p: 2, mb: 2 }}>
        <Stack direction={{ xs: 'column', md: 'row' }} spacing={2}>
          <TextField label="Start" type="date" value={start} onChange={event => setStart(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
          <TextField label="End" type="date" value={end} onChange={event => setEnd(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
          {mode === 'metrics' && (
            <FormControl size="small" sx={{ minWidth: 140 }}>
              <InputLabel>Day time</InputLabel>
              <Select label="Day time" value={dayTime} onChange={event => setDayTime(Number(event.target.value))}>
                <MenuItem value={0}>Morning</MenuItem>
                <MenuItem value={2}>Noon</MenuItem>
                <MenuItem value={1}>Evening</MenuItem>
                <MenuItem value={3}>Night</MenuItem>
              </Select>
            </FormControl>
          )}
          <Button variant="contained" onClick={load}>Show</Button>
          <Button onClick={exportCurrent}>Excel</Button>
        </Stack>
      </Paper>
      {mode === 'charts' && (
        <Paper sx={{ p: 2 }}>
          {plannedActual?.activities.map(activity => (
            <Box key={activity.activityId} sx={{ mb: 2 }}>
              <Typography>{activity.activityName}</Typography>
              <div className="legacy-chart-row">
                <span>P</span>
                <div style={{ width: `${Math.round(activity.durationPlanSeconds / maxDuration * 100)}%` }} />
                <strong>{secondsToHhMmSs(activity.durationPlanSeconds)}</strong>
              </div>
              <div className="legacy-chart-row actual">
                <span>A</span>
                <div style={{ width: `${Math.round(activity.durationFactSeconds / maxDuration * 100)}%` }} />
                <strong>{secondsToHhMmSs(activity.durationFactSeconds)}</strong>
              </div>
            </Box>
          ))}
        </Paper>
      )}
      {mode === 'tables' && (
        <Paper sx={{ overflow: 'auto' }}>
          <table className="legacy-table">
            <thead>
              <tr>
                <th>Activity</th>
                <th>Plan duration</th>
                <th>Actual duration</th>
                <th>Plan value</th>
                <th>Actual value</th>
              </tr>
            </thead>
            <tbody>
              {plannedActual?.activities.map(activity => (
                <tr key={activity.activityId}>
                  <td>{activity.activityName}</td>
                  <td>{secondsToHhMmSs(activity.durationPlanSeconds)}</td>
                  <td>{secondsToHhMmSs(activity.durationFactSeconds)}</td>
                  <td>{formatDistance(activity.valuePlan, activity.activityName)}</td>
                  <td>{formatDistance(activity.valueFact, activity.activityName)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </Paper>
      )}
      {mode === 'metrics' && (
        <Paper sx={{ p: 2 }}>
          {metrics?.metrics.map(metric => (
            <Box key={metric.metricId} sx={{ mb: 2 }}>
              <Typography variant="h6">{metric.metricName} ({metric.metricShortName})</Typography>
              <table className="legacy-table">
                <tbody>
                  {metric.points.map(point => (
                    <tr key={`${metric.metricId}-${point.date}`}>
                      <td>{point.date}</td>
                      <td>{point.value}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </Box>
          ))}
          <Typography variant="h6">Workout duration</Typography>
          <table className="legacy-table">
            <tbody>
              {metrics?.workoutDurations.map(point => (
                <tr key={point.date}>
                  <td>{point.date}</td>
                  <td>P {secondsToHhMmSs(point.durationPlanSeconds)}</td>
                  <td>A {secondsToHhMmSs(point.durationFactSeconds)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </Paper>
      )}
    </Box>
  );
}
