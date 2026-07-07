import { useEffect, useState } from 'react';
import { Box, Button, TextField, Typography, Alert, Paper, Divider } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { authApi } from '../api/client';
import { useAuth } from '../auth/AuthContext';

export default function SettingsPage() {
  const navigate = useNavigate();
  const { user, login } = useAuth();
  const [displayName, setDisplayName] = useState('');
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    setDisplayName(user?.displayName ?? '');
  }, [user]);

  async function handleSave() {
    setMessage('');
    setError('');
    setLoading(true);
    try {
      const res = await authApi.updateProfile(displayName);
      const token = localStorage.getItem('access_token');
      if (token) login(token, res.data);
      setMessage('Profile updated');
    } catch {
      setError('Failed to update profile');
    } finally {
      setLoading(false);
    }
  }

  return (
    <Box className="legacy-training-page" sx={{ maxWidth: 720, mx: 'auto', p: 3 }}>
      <div className="legacy-subnav">
        <Button variant="contained">Profile</Button>
        <Button onClick={() => navigate('/settings/metrics')}>Metrics</Button>
        <Button onClick={() => navigate('/settings/zones')}>Pulse zones</Button>
      </div>
      <Typography variant="h5" sx={{ mb: 3 }}>Settings</Typography>
      {message && <Alert severity="success" sx={{ mb: 2 }}>{message}</Alert>}
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      <Paper sx={{ p: 2, mb: 2 }}>
        <Typography variant="subtitle2" color="text.secondary">Account</Typography>
        <Divider sx={{ my: 1 }} />
        <TextField
          label="Display Name"
          fullWidth
          size="small"
          sx={{ mb: 2, mt: 1 }}
          value={displayName}
          onChange={e => setDisplayName(e.target.value)}
        />
        <TextField
          label="Email"
          fullWidth
          size="small"
          disabled
          value={user?.email ?? ''}
          sx={{ mb: 2 }}
        />
        <TextField
          label="Role"
          fullWidth
          size="small"
          disabled
          value={user?.role ?? ''}
        />
        <Button variant="contained" sx={{ mt: 2 }} onClick={handleSave} disabled={loading}>
          Save
        </Button>
      </Paper>
      <Paper sx={{ p: 2 }}>
        <Typography variant="subtitle2" color="text.secondary">App</Typography>
        <Divider sx={{ my: 1 }} />
        <Typography variant="body2">SportIn.Me Web Console</Typography>
        <Typography variant="caption" color="text.secondary">API: {import.meta.env.VITE_API_BASE_URL || 'http://localhost:8088'}</Typography>
      </Paper>
    </Box>
  );
}
