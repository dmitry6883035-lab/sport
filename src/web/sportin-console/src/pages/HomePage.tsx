import { Box, Button, Typography } from '@mui/material';
import CalendarMonthIcon from '@mui/icons-material/CalendarMonth';
import EmailOutlinedIcon from '@mui/icons-material/EmailOutlined';
import AddIcon from '@mui/icons-material/Add';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { colors } from '../theme/colors';

export default function HomePage() {
  const { user } = useAuth();
  const navigate = useNavigate();

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: 'calc(100vh - 120px)' }}>
      <Box sx={{ flex: 1, display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', px: 4 }}>
        <Typography sx={{ textAlign: 'center', mb: 1 }}>Welcome,</Typography>
        <Typography variant="h5" sx={{ textAlign: 'center', fontWeight: 600 }}>{user?.displayName}</Typography>
      </Box>
      <Box sx={{
        display: 'flex',
        borderTop: '1px solid #eee',
        bgcolor: colors.tabBar,
        position: 'fixed',
        bottom: 56,
        left: 0,
        right: 0,
      }}>
        <Button
          fullWidth
          sx={{ flexDirection: 'column', py: 1.5, color: colors.tint, borderRadius: 0 }}
          onClick={() => navigate('/training/calendar')}
        >
          <CalendarMonthIcon />
          <Typography variant="caption">Calendar</Typography>
        </Button>
        <Button fullWidth sx={{ flexDirection: 'column', py: 1.5, color: colors.tabIconDefault, borderRadius: 0 }} disabled>
          <EmailOutlinedIcon />
          <Typography variant="caption">Messages</Typography>
        </Button>
        <Button
          fullWidth
          sx={{ flexDirection: 'column', py: 1.5, color: colors.tint, borderRadius: 0 }}
          onClick={() => navigate('/workout/new')}
        >
          <AddIcon />
          <Typography variant="caption">Workout</Typography>
        </Button>
      </Box>
    </Box>
  );
}
