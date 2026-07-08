import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import { Box, IconButton, Menu, MenuItem, Divider } from '@mui/material';
import MoreVertIcon from '@mui/icons-material/MoreVert';
import { useState } from 'react';
import { useAuth } from '../auth/AuthContext';

const mainNav = [
  { path: '/', label: 'Home' },
  { path: '/training/calendar', label: 'Calendar' },
  { path: '/statistics', label: 'Dashboard' },
  { path: '/training/mesocycles', label: 'ATP' },
  { path: '/workouts', label: 'Workouts' },
  { path: '/settings', label: 'Settings' },
];

function activeNav(pathname: string): string {
  if (pathname === '/') return '/';
  if (pathname.startsWith('/training/calendar')) return '/training/calendar';
  if (pathname.startsWith('/statistics')) return '/statistics';
  if (pathname.startsWith('/training/mesocycles')) return '/training/mesocycles';
  if (pathname.startsWith('/workouts') || pathname.startsWith('/workout/')) return '/workouts';
  if (pathname.startsWith('/settings')) return '/settings';
  return '';
}

export default function AppShell() {
  const navigate = useNavigate();
  const location = useLocation();
  const { user, logout } = useAuth();
  const [menuAnchor, setMenuAnchor] = useState<null | HTMLElement>(null);
  const hideNav = location.pathname.startsWith('/login') || location.pathname.startsWith('/auth');
  const current = activeNav(location.pathname);

  if (hideNav) return <Outlet />;

  return (
    <Box className="tp-training-page">
      <header className="tp-topbar">
        <div className="tp-brand">SPORTINME <span>| Coach</span></div>
        <nav>
          {mainNav.map(item => (
            <button
              key={item.path}
              type="button"
              className={current === item.path ? 'active' : ''}
              onClick={() => navigate(item.path)}
            >
              {item.label}
            </button>
          ))}
        </nav>
        <div className="tp-topbar-user">
          <span>{user?.displayName}</span>
          <IconButton
            size="small"
            sx={{ color: '#cbd5e1' }}
            onClick={e => setMenuAnchor(e.currentTarget)}
            aria-label="More"
          >
            <MoreVertIcon fontSize="small" />
          </IconButton>
        </div>
      </header>
      <Menu anchorEl={menuAnchor} open={!!menuAnchor} onClose={() => setMenuAnchor(null)}>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/coach/sportsmen'); }}>Sportsmen</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/teams'); }}>Teams</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/workouts/search'); }}>Workout search</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/device-data'); }}>Device data</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/blogs'); }}>Blogs</MenuItem>
        <Divider />
        <MenuItem onClick={() => { logout(); navigate('/login'); }}>Sign out</MenuItem>
      </Menu>
      <main className="tp-canvas">
        <Outlet />
      </main>
    </Box>
  );
}
