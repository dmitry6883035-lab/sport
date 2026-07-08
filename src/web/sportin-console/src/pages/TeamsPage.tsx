import { useCallback, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Box, CircularProgress, Typography } from '@mui/material';
import GroupsIcon from '@mui/icons-material/Groups';
import { teamsApi, type CoachingCompanyListItemDto } from '../api/client';

export default function TeamsPage() {
  const navigate = useNavigate();
  const [teams, setTeams] = useState<CoachingCompanyListItemDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await teamsApi.list();
      setTeams(response.data);
    } catch {
      setError('Не удалось загрузить список команд.');
      setTeams([]);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  return (
    <Box className="tp-coach-board">
      <section className="tp-calendar-hero">
        <div className="tp-calendar-hero-copy">
          <span>Coaching companies</span>
          <h1>Команды</h1>
          <p>Выберите команду, чтобы увидеть тренеров и спортсменов.</p>
        </div>
      </section>

      {loading && (
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 6 }}>
          <CircularProgress />
        </Box>
      )}

      {!loading && error && (
        <Typography sx={{ px: 3, color: 'error.main' }}>{error}</Typography>
      )}

      {!loading && !error && (
        <div className="tp-home-grid" style={{ padding: '0 24px 24px' }}>
          {teams.map(team => (
            <button
              key={team.id}
              type="button"
              className="tp-home-card"
              onClick={() => navigate(`/teams/${team.id}`)}
            >
              <div className="tp-home-card-icon">
                <GroupsIcon fontSize="small" />
              </div>
              <div className="tp-home-card-body">
                <strong>{team.name}</strong>
                <span>{team.trainersCount} тренеров · {team.athletesCount} спортсменов</span>
              </div>
            </button>
          ))}
          {teams.length === 0 && (
            <div className="tp-library-empty" style={{ gridColumn: '1 / -1' }}>
              <strong>Команд нет</strong>
              <span>Пока не создано ни одной команды.</span>
            </div>
          )}
        </div>
      )}
    </Box>
  );
}
