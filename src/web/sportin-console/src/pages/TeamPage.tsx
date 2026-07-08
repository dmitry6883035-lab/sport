import { useCallback, useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Box, Button, CircularProgress, Typography } from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import CalendarMonthIcon from '@mui/icons-material/CalendarMonth';
import { teamsApi, type CoachingCompanyDetailDto, type CoachingCompanyMemberDto } from '../api/client';

function initials(name: string) {
  return name.split(' ').map(part => part[0]).join('').slice(0, 2).toUpperCase();
}

function MemberList({
  title,
  members,
  onCalendar,
  onTrainerSelect,
}: {
  title: string;
  members: CoachingCompanyMemberDto[];
  onCalendar: (userId: string) => void;
  onTrainerSelect?: (userId: string) => void;
}) {
  if (members.length === 0) return null;
  return (
    <section style={{ marginBottom: 24 }}>
      <div className="tp-library-head">
        <strong>{title} ({members.length})</strong>
      </div>
      <div className="tp-library-list">
        {members.map(member => (
          <div key={member.id} className="tp-library-item" style={{ display: 'grid', gridTemplateColumns: '1fr auto', gap: 12, alignItems: 'center' }}>
            <div style={{ display: 'flex', gap: 12, alignItems: 'center' }}>
              <div className="tp-avatar">{initials(member.displayName)}</div>
              <div>
                <strong>{member.displayName}</strong>
                <span style={{ display: 'block', fontSize: 12, fontWeight: 500, color: '#5e7180' }}>
                  {member.role}{member.isAdmin ? ' · админ' : ''}
                </span>
              </div>
            </div>
            <div style={{ display: 'flex', gap: 8 }}>
              {onTrainerSelect && member.isTrainer && (
                <Button size="small" variant="text" onClick={() => onTrainerSelect(member.userId)}>
                  Спортсмены
                </Button>
              )}
              {member.canViewCalendar && (
                <Button size="small" variant="outlined" startIcon={<CalendarMonthIcon />} onClick={() => onCalendar(member.userId)}>
                  Календарь
                </Button>
              )}
            </div>
          </div>
        ))}
      </div>
    </section>
  );
}

export default function TeamPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [team, setTeam] = useState<CoachingCompanyDetailDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    if (!id) return;
    setLoading(true);
    setError(null);
    try {
      const response = await teamsApi.get(id);
      setTeam(response.data);
    } catch {
      setError('Не удалось загрузить команду.');
      setTeam(null);
    } finally {
      setLoading(false);
    }
  }, [id]);

  useEffect(() => { load(); }, [load]);

  return (
    <Box className="tp-coach-board">
      <section className="tp-calendar-hero">
        <div className="tp-calendar-hero-copy">
          <Button startIcon={<ArrowBackIcon />} onClick={() => navigate('/teams')} sx={{ mb: 1 }}>
            Все команды
          </Button>
          <span>Coaching company</span>
          <h1>{team?.name ?? 'Команда'}</h1>
          {team?.description && <p>{team.description}</p>}
          {team?.website && (
            <p>
              <a href={team.website.startsWith('http') ? team.website : `https://${team.website}`} target="_blank" rel="noreferrer">
                {team.website}
              </a>
            </p>
          )}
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

      {!loading && team && (
        <Box sx={{ px: 3, pb: 3 }}>
          <MemberList
            title="Администраторы"
            members={team.admins}
            onCalendar={userId => navigate(`/training/calendar?userId=${userId}`)}
            onTrainerSelect={userId => navigate(`/coach/sportsmen?trainerId=${userId}`)}
          />
          <MemberList
            title="Тренеры"
            members={team.trainers.filter(t => !team.admins.some(a => a.userId === t.userId))}
            onCalendar={userId => navigate(`/training/calendar?userId=${userId}`)}
            onTrainerSelect={userId => navigate(`/coach/sportsmen?trainerId=${userId}`)}
          />
          <MemberList
            title="Спортсмены"
            members={team.athletes}
            onCalendar={userId => navigate(`/training/calendar?userId=${userId}`)}
          />
        </Box>
      )}
    </Box>
  );
}
