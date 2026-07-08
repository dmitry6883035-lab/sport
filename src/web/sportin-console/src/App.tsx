import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { CssBaseline, ThemeProvider, createTheme } from '@mui/material';
import { AuthProvider, useAuth } from './auth/AuthContext';
import AppShell from './layout/AppShell';
import LoginPage from './pages/LoginPage';
import HomePage from './pages/HomePage';
import MesocyclesPage from './pages/MesocyclesPage';
import TrainingCalendarPage from './pages/TrainingCalendarPage';
import WorkoutsPage from './pages/WorkoutsPage';
import WorkoutSearchPage from './pages/WorkoutSearchPage';
import WorkoutEditPage from './pages/WorkoutEditPage';
import SettingsPage from './pages/SettingsPage';
import SettingsMetricsPage from './pages/SettingsMetricsPage';
import SettingsZonesPage from './pages/SettingsZonesPage';
import StatisticsPage from './pages/StatisticsPage';
import DeviceDataListPage from './pages/DeviceDataListPage';
import DeviceDataDetailsPage from './pages/DeviceDataDetailsPage';
import AuthCallbackPage from './pages/AuthCallbackPage';
import BlogsPage from './pages/BlogsPage';
import BlogPage from './pages/BlogPage';
import SportsmenPage from './pages/SportsmenPage';
import TeamsPage from './pages/TeamsPage';
import TeamPage from './pages/TeamPage';
import { colors } from './theme/colors';

const theme = createTheme({
  palette: { primary: { main: colors.tint }, secondary: { main: colors.orange } },
});

function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { isAuthenticated } = useAuth();
  return isAuthenticated ? <>{children}</> : <Navigate to="/login" replace />;
}

function AppRoutes() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/auth/callback" element={<AuthCallbackPage />} />
      <Route element={<ProtectedRoute><AppShell /></ProtectedRoute>}>
        <Route path="/" element={<HomePage />} />
        <Route path="/training/calendar" element={<TrainingCalendarPage />} />
        <Route path="/training/mesocycles" element={<MesocyclesPage />} />
        <Route path="/workouts" element={<WorkoutsPage />} />
        <Route path="/workouts/search" element={<WorkoutSearchPage />} />
        <Route path="/workout/:id" element={<WorkoutEditPage />} />
        <Route path="/settings" element={<SettingsPage />} />
        <Route path="/settings/metrics" element={<SettingsMetricsPage />} />
        <Route path="/settings/zones" element={<SettingsZonesPage />} />
        <Route path="/statistics" element={<StatisticsPage />} />
        <Route path="/device-data" element={<DeviceDataListPage />} />
        <Route path="/device-data/:id" element={<DeviceDataDetailsPage />} />
        <Route path="/blogs" element={<BlogsPage />} />
        <Route path="/blog/:id" element={<BlogPage />} />
        <Route path="/coach/sportsmen" element={<SportsmenPage />} />
        <Route path="/teams" element={<TeamsPage />} />
        <Route path="/teams/:id" element={<TeamPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export default function App() {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <AuthProvider>
        <BrowserRouter>
          <AppRoutes />
        </BrowserRouter>
      </AuthProvider>
    </ThemeProvider>
  );
}
