import { useCallback, useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Box, Button, CircularProgress, FormControl, InputLabel, ListSubheader, MenuItem,
  Paper, Select, Stack, Table, TableBody, TableCell, TableContainer, TableHead,
  TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import CalendarMonthIcon from '@mui/icons-material/CalendarMonth';
import { ActivityIcon } from '../components/ActivityIcon';
import { trainingApi, type MesocyclesDto } from '../api/client';
import { secondsToHhMmSs } from '../utils/duration';
import { formatDistance } from '../utils/distance';

function todayDateOnly() {
  return new Date().toISOString().slice(0, 10);
}

function yearStart() {
  return `${new Date().getFullYear()}-01-01`;
}

function yearEnd() {
  return `${new Date().getFullYear() + 1}-12-31`;
}

function formatDate(date: string) {
  return new Date(date).toLocaleDateString('ru-RU');
}

function formatSeconds(seconds: number) {
  if (!seconds) return '-';
  return secondsToHhMmSs(seconds).substring(0, 5);
}

export default function MesocyclesPage() {
  const navigate = useNavigate();
  const [data, setData] = useState<MesocyclesDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [start, setStart] = useState(yearStart());
  const [end, setEnd] = useState(yearEnd());
  const [newStart, setNewStart] = useState(todayDateOnly());
  const [mesocycleTypeId, setMesocycleTypeId] = useState<number | ''>('');

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const response = await trainingApi.mesocycles({ start, end });
      setData(response.data);
      const firstType = response.data.notations.flatMap(n => n.types)[0];
      if (firstType && mesocycleTypeId === '') setMesocycleTypeId(firstType.id);
    } finally {
      setLoading(false);
    }
  }, [end, mesocycleTypeId, start]);

  useEffect(() => { load(); }, [load]);

  const typeOptions = useMemo(() => data?.notations.flatMap(notation => [
    { kind: 'header' as const, id: `h-${notation.id}`, label: notation.name },
    ...notation.types.map(type => ({ kind: 'type' as const, id: type.id, label: type.displayName, color: type.color })),
  ]) ?? [], [data]);

  async function handleCreate() {
    if (mesocycleTypeId === '') return;
    await trainingApi.setMesocycle({ start: newStart, mesocycleTypeId });
    await load();
  }

  async function handleDelete(startDate: string) {
    await trainingApi.deleteMesocycle(startDate);
    await load();
  }

  return (
    <Box sx={{ px: 2, pb: 4 }}>
      <Stack direction={{ xs: 'column', md: 'row' }} spacing={1.5} sx={{ mb: 2, alignItems: { xs: 'stretch', md: 'center' } }}>
        <Button startIcon={<CalendarMonthIcon />} onClick={() => navigate('/training/calendar')}>Workouts</Button>
        <Button variant="contained">Mesocycles</Button>
      </Stack>

      <Paper variant="outlined" sx={{ p: 2, mb: 2 }}>
        <Typography sx={{ mb: 1, fontWeight: 600 }}>New mesocycle</Typography>
        <Stack direction={{ xs: 'column', md: 'row' }} spacing={1.5}>
          <FormControl size="small" sx={{ minWidth: 240 }}>
            <InputLabel>Mesocycle</InputLabel>
            <Select
              value={mesocycleTypeId}
              label="Mesocycle"
              onChange={event => setMesocycleTypeId(Number(event.target.value))}
            >
              {typeOptions.map(option => option.kind === 'header'
                ? <ListSubheader key={option.id}>{option.label}</ListSubheader>
                : (
                  <MenuItem key={option.id} value={option.id}>
                    <Box component="span" sx={{ width: 12, height: 12, bgcolor: option.color, display: 'inline-block', mr: 1 }} />
                    {option.label}
                  </MenuItem>
                ))}
            </Select>
          </FormControl>
          <TextField
            size="small"
            type="date"
            label="Start"
            value={newStart}
            onChange={event => setNewStart(event.target.value)}
            slotProps={{ inputLabel: { shrink: true } }}
          />
          <Button variant="outlined" onClick={handleCreate}>Create</Button>
        </Stack>
      </Paper>

      <Paper variant="outlined" sx={{ p: 2, mb: 2 }}>
        <Typography sx={{ mb: 1, fontWeight: 600 }}>Period</Typography>
        <Stack direction={{ xs: 'column', md: 'row' }} spacing={1.5}>
          <TextField
            size="small"
            type="date"
            label="Start"
            value={start}
            onChange={event => setStart(event.target.value)}
            slotProps={{ inputLabel: { shrink: true } }}
          />
          <TextField
            size="small"
            type="date"
            label="End"
            value={end}
            onChange={event => setEnd(event.target.value)}
            slotProps={{ inputLabel: { shrink: true } }}
          />
          <Button onClick={load}>Apply</Button>
        </Stack>
      </Paper>

      {loading && <Box sx={{ display: 'flex', justifyContent: 'center', pt: 4 }}><CircularProgress /></Box>}

      {!loading && data && (
        <TableContainer component={Paper} variant="outlined">
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Week</TableCell>
                <TableCell>Begin</TableCell>
                <TableCell>Mesocycle</TableCell>
                <TableCell align="center">Planned duration</TableCell>
                <TableCell align="center">Actual duration</TableCell>
                <TableCell>Activities</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {data.weeks.map(week => (
                <TableRow key={week.start}>
                  <TableCell>{week.weekNo}</TableCell>
                  <TableCell>
                    {week.mesocycles.length === 0 && (
                      <Button size="small" onClick={() => navigate(`/training/calendar?selectedDate=${week.start}`)}>
                        {formatDate(week.start)}
                      </Button>
                    )}
                    {week.mesocycles.map(mesocycle => (
                      <Stack key={`${mesocycle.id}-${mesocycle.start}`} direction="row" spacing={1} sx={{ alignItems: 'center', mb: 0.5 }}>
                        <Button size="small" onClick={() => navigate(`/training/calendar?selectedDate=${week.start}`)}>
                          {formatDate(mesocycle.start < week.start ? week.start : mesocycle.start)}
                        </Button>
                        {mesocycle.start >= week.start && (
                          <Button size="small" color="error" onClick={() => handleDelete(mesocycle.start)}>
                            <DeleteIcon fontSize="small" />
                          </Button>
                        )}
                      </Stack>
                    ))}
                  </TableCell>
                  <TableCell>
                    {week.mesocycles.length === 0 && '-'}
                    {week.mesocycles.map(mesocycle => (
                      <Stack key={`${mesocycle.id}-${mesocycle.start}`} direction="row" spacing={1} sx={{ alignItems: 'center', mb: 0.5 }}>
                        <Box sx={{ width: 12, height: 12, bgcolor: mesocycle.color }} />
                        <Typography variant="body2">{mesocycle.name}</Typography>
                      </Stack>
                    ))}
                  </TableCell>
                  <TableCell align="center">{formatSeconds(week.totalPlannedSeconds)}</TableCell>
                  <TableCell align="center">{formatSeconds(week.totalFactSeconds)}</TableCell>
                  <TableCell>
                    {week.activityValues.map(activity => (
                      <Stack key={activity.activityId} direction="row" spacing={0.75} sx={{ alignItems: 'center', mb: 0.5 }}>
                        <ActivityIcon name={activity.activityName} fontSize="small" color="primary" />
                        <Typography variant="caption">
                          {activity.activityName}: {formatDistance(activity.valueFact, activity.activityName)}
                        </Typography>
                      </Stack>
                    ))}
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </TableContainer>
      )}
    </Box>
  );
}
