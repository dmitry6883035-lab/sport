import { useNavigate } from 'react-router-dom';
import CalendarMonthIcon from '@mui/icons-material/CalendarMonth';
import BarChartIcon from '@mui/icons-material/BarChart';
import TimelineIcon from '@mui/icons-material/Timeline';
import FitnessCenterIcon from '@mui/icons-material/FitnessCenter';
import SettingsIcon from '@mui/icons-material/Settings';
import AddIcon from '@mui/icons-material/Add';
import DevicesIcon from '@mui/icons-material/Devices';
import ArticleIcon from '@mui/icons-material/Article';
import SearchIcon from '@mui/icons-material/Search';
import GroupsIcon from '@mui/icons-material/Groups';
import PeopleIcon from '@mui/icons-material/People';
import { useAuth } from '../auth/AuthContext';

const sections = [
  { title: 'Calendar', desc: 'Weekly training board & coach notes', path: '/training/calendar', icon: CalendarMonthIcon },
  { title: 'Sportsmen', desc: 'Trainer roster and athlete calendars', path: '/coach/sportsmen', icon: PeopleIcon },
  { title: 'Teams', desc: 'Coaching companies, trainers and athletes', path: '/teams', icon: GroupsIcon },
  { title: 'Dashboard', desc: 'Charts, tables & body metrics', path: '/statistics', icon: BarChartIcon },
  { title: 'ATP', desc: 'Annual training plan & mesocycles', path: '/training/mesocycles', icon: TimelineIcon },
  { title: 'Workouts', desc: 'Browse and manage sessions', path: '/workouts', icon: FitnessCenterIcon },
  { title: 'New workout', desc: 'Create a session from scratch', path: '/workout/new', icon: AddIcon },
  { title: 'Workout search', desc: 'Find sessions across your history', path: '/workouts/search', icon: SearchIcon },
  { title: 'Settings', desc: 'Profile, metrics & pulse zones', path: '/settings', icon: SettingsIcon },
  { title: 'Device data', desc: 'Imported files from wearables', path: '/device-data', icon: DevicesIcon },
  { title: 'Blogs', desc: 'Articles and training notes', path: '/blogs', icon: ArticleIcon },
];

export default function HomePage() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const initials = (user?.displayName ?? 'SI')
    .split(' ')
    .map(part => part[0])
    .join('')
    .slice(0, 2)
    .toUpperCase();

  return (
    <div className="tp-home-hub">
      <section className="tp-home-hero">
        <div className="tp-home-hero-copy">
          <span>Command center</span>
          <h1>Welcome, {user?.displayName ?? 'Coach'}</h1>
          <p>Plan training, review load, and jump into every section from one focused workspace.</p>
        </div>
        <div className="tp-home-hero-actions">
          <button type="button" className="tp-home-action primary" onClick={() => navigate('/training/calendar')}>
            Open calendar
          </button>
          <button type="button" className="tp-home-action" onClick={() => navigate('/workout/new')}>
            + New workout
          </button>
        </div>
      </section>
      <section className="tp-home-grid" aria-label="App sections">
        {sections.map(section => (
          <button
            key={section.path}
            type="button"
            className="tp-home-card"
            onClick={() => navigate(section.path)}
          >
            <div className="tp-home-card-icon">
              <section.icon fontSize="small" />
            </div>
            <div className="tp-home-card-body">
              <strong>{section.title}</strong>
              <span>{section.desc}</span>
            </div>
          </button>
        ))}
      </section>
      <section className="tp-home-profile">
        <div className="tp-avatar">{initials}</div>
        <div>
          <span>Signed in as</span>
          <strong>{user?.displayName}</strong>
          <span className="tp-home-role">{user?.role ?? 'Athlete'}</span>
        </div>
      </section>
    </div>
  );
}
