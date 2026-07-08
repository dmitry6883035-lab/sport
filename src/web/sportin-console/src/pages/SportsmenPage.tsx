import { useCallback, useEffect, useMemo, useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import {
  Box, Button, CircularProgress, FormControl, InputLabel, MenuItem, Select, Typography,
} from '@mui/material';
import CalendarMonthIcon from '@mui/icons-material/CalendarMonth';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import { coachApi, type SportsmanDto, type UserSummaryDto } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import { secondsToHhMmSs } from '../utils/duration';

function formatSeconds(seconds: number) {
  if (!seconds) return '-';
  return secondsToHhMmSs(seconds).substring(0, 5);
}

function formatDate(value?: string | null) {
  if (!value) return '—';
  return new Date(value).toLocaleDateString('ru-RU');
}

function getMonday(date: Date) {
  const copy = new Date(date);
  const offset = (copy.getDay() + 6) % 7;
  copy.setDate(copy.getDate() - offset);
  return copy.toISOString().slice(0, 10);
}

function initials(name: string) {
  return name.split(' ').map(part => part[0]).join('').slice(0, 2).toUpperCase();
}

export default function SportsmenPage() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const [searchParams, setSearchParams] = useSearchParams();
  const [trainers, setTrainers] = useState<UserSummaryDto[]>([]);
  const [sportsmen, setSportsmen] = useState<SportsmanDto[]>([]);
  const [weekStart, setWeekStart] = useState(searchParams.get('weekStart') ?? getMonday(new Date()));
  const [selectedTrainerId, setSelectedTrainerId] = useState(searchParams.get('trainerId') ?? user?.id ?? '');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const selectedTrainer = useMemo(
    () => trainers.find(t => t.id === selectedTrainerId) ?? null,
    [trainers, selectedTrainerId],
  );

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [trainersResponse, sportsmenResponse] = await Promise.all([
        coachApi.trainers(),
        coachApi.sportsmen({
          trainerId: selectedTrainerId || undefined,
          weekStart,
        }),
      ]);
      setTrainers(trainersResponse.data.trainers);
      setSportsmen(sportsmenResponse.data.sportsmen);
      if (!selectedTrainerId && sportsmenResponse.data.selectedTrainer) {
        setSelectedTrainerId(sportsmenResponse.data.selectedTrainer.id);
      }
    } catch {
      setError('Не удалось загрузить список спортсменов.');
      setSportsmen([]);
    } finally {
      setLoading(false);
    }
  }, [selectedTrainerId, weekStart]);

  useEffect(() => { load(); }, [load]);

  useEffect(() => {
    const params: Record<string, string> = { weekStart };
    if (selectedTrainerId) params.trainerId = selectedTrainerId;
    setSearchParams(params, { replace: true });
  }, [weekStart, selectedTrainerId, setSearchParams]);

  function shiftWeek(days: number) {
    const date = new Date(weekStart);
    date.setDate(date.getDate() + days);
    setWeekStart(getMonday(date));
  }

  return (
    <Box className="tp-coach-board">
      <section className="tp-calendar-hero">
        <div className="tp-calendar-hero-copy">
          <span>Coach roster</span>
          <h1>Спортсмены</h1>
          <p>Выберите тренера и откройте календарь каждого спортсмена.</p>
        </div>
        <div className="tp-calendar-hero-actions">
          <FormControl size="small" sx={{ minWidth: 220 }}>
            <InputLabel>Тренер</InputLabel>
            <Select
              value={selectedTrainerId}
              label="Тренер"
              onChange={event => setSelectedTrainerId(event.target.value)}
            >
              {trainers.map(trainer => (
                <MenuItem key={trainer.id} value={trainer.id}>{trainer.displayName}</MenuItem>
              ))}
            </Select>
          </FormControl>
          <Button startIcon={<ArrowBackIcon />} onClick={() => shiftWeek(-7)}>Неделя</Button>
          <Button onClick={() => setWeekStart(getMonday(new Date()))}>Текущая</Button>
          <Button endIcon={<ArrowForwardIcon />} onClick={() => shiftWeek(7)}>Неделя</Button>
        </div>
      </section>

      {selectedTrainer && (
        <Typography variant="body2" sx={{ px: 3, pb: 1, color: '#5e7180' }}>
          Тренер: <strong>{selectedTrainer.displayName}</strong> · неделя с {formatDate(weekStart)}
        </Typography>
      )}

      {loading && (
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 6 }}>
          <CircularProgress />
        </Box>
      )}

      {!loading && error && (
        <Typography sx={{ px: 3, color: 'error.main' }}>{error}</Typography>
      )}

      {!loading && !error && (
        <div className="tp-library-list" style={{ padding: '0 24px 24px' }}>
          {sportsmen.map(sportsman => (
            <div key={sportsman.user.id} className="tp-library-item" style={{ display: 'grid', gridTemplateColumns: '1fr auto', gap: 12, alignItems: 'center' }}>
              <div style={{ display: 'flex', gap: 12, alignItems: 'center' }}>
                <div className="tp-avatar">{initials(sportsman.user.displayName)}</div>
                <div>
                  <strong>{sportsman.user.displayName}</strong>
                  <span style={{ display: 'block', fontSize: 12, fontWeight: 500, color: '#5e7180' }}>
                    P {formatSeconds(sportsman.plannedSeconds)} · A {formatSeconds(sportsman.factSeconds)} · {sportsman.workoutCount} трен.
                  </span>
                  {sportsman.trainers.length > 0 && (
                    <span style={{ display: 'block', fontSize: 12, color: '#7b8b98' }}>
                      Тренеры: {sportsman.trainers.map(t => t.displayName).join(', ')}
                    </span>
                  )}
                </div>
              </div>
              <Button
                variant="outlined"
                startIcon={<CalendarMonthIcon />}
                onClick={() => navigate(`/training/calendar?userId=${sportsman.user.id}&selectedDate=${weekStart}`)}
              >
                Календарь
              </Button>
            </div>
          ))}
          {sportsmen.length === 0 && (
            <div className="tp-library-empty">
              <strong>Спортсменов нет</strong>
              <span>У выбранного тренера пока нет привязанных спортсменов.</span>
            </div>
          )}
        </div>
      )}
    </Box>
  );
}
