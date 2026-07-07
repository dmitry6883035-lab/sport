import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import {
  AppBar, Toolbar, Typography, IconButton, BottomNavigation, BottomNavigationAction, Box, Menu, MenuItem, Divider,
} from '@mui/material';
import MenuIcon from '@mui/icons-material/Menu';
import HomeIcon from '@mui/icons-material/Home';
import CalendarMonthIcon from '@mui/icons-material/CalendarMonth';
import SettingsIcon from '@mui/icons-material/Settings';
import { useState } from 'react';
import { useAuth } from '../auth/AuthContext';
import { colors } from '../theme/colors';

const tabs = [
  { path: '/', label: 'Home', icon: HomeIcon },
  { path: '/training/calendar', label: 'Тренировки', icon: CalendarMonthIcon },
  { path: '/settings', label: 'Settings', icon: SettingsIcon },
];

export default function AppShell() {
  const navigate = useNavigate();
  const location = useLocation();
  const { user, logout } = useAuth();
  const [menuAnchor, setMenuAnchor] = useState<null | HTMLElement>(null);
  const hideNav = location.pathname.startsWith('/login') || location.pathname.startsWith('/auth');
  const fullBleedCalendar = location.pathname === '/training/calendar';
  const hideBottom = location.pathname.startsWith('/workout/');
  const currentTab = location.pathname.startsWith('/training') || location.pathname === '/workouts'
    ? '/training/calendar'
    : tabs.find(t => t.path === location.pathname)?.path ?? false;

  if (hideNav || fullBleedCalendar) return <Outlet />;

  return (
    <Box sx={{ minHeight: '100vh', bgcolor: '#fff', display: 'flex', flexDirection: 'column' }}>
      <AppBar position="static" sx={{ bgcolor: colors.tint }}>
        <Toolbar>
          <IconButton color="inherit" edge="start" onClick={e => setMenuAnchor(e.currentTarget)}>
            <MenuIcon />
          </IconButton>
          <Typography variant="h6" sx={{ flex: 1, textAlign: 'center' }}>SportIn.Me</Typography>
          <Typography variant="body2" sx={{ mr: 1 }}>{user?.displayName}</Typography>
        </Toolbar>
      </AppBar>
      <Menu anchorEl={menuAnchor} open={!!menuAnchor} onClose={() => setMenuAnchor(null)}>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/training/calendar'); }}>Training</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/training/mesocycles'); }}>Mesocycles</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/workouts'); }}>Workout list</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/workouts/search'); }}>Workout search</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/statistics'); }}>Statistics</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/device-data'); }}>Device data</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/blogs'); }}>Blogs</MenuItem>
        <MenuItem onClick={() => { setMenuAnchor(null); navigate('/settings'); }}>Preferences</MenuItem>
        <Divider />
        <MenuItem onClick={() => { logout(); navigate('/login'); }}>Sign out</MenuItem>
      </Menu>
      <Box sx={{ flex: 1, pb: hideBottom ? 0 : 7 }}>
        <Outlet />
      </Box>
      {!hideBottom && (
        <BottomNavigation
          value={currentTab}
          onChange={(_, v) => navigate(v)}
          showLabels
          sx={{ position: 'fixed', bottom: 0, left: 0, right: 0, borderTop: '1px solid #eee', bgcolor: colors.tabBar }}
        >
          {tabs.map(t => (
            <BottomNavigationAction key={t.path} label={t.label} value={t.path} icon={<t.icon />} />
          ))}
        </BottomNavigation>
      )}
    </Box>
  );
}
