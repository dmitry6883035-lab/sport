import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Box, Button, TextField, Typography, Divider, Alert, ToggleButton, ToggleButtonGroup } from '@mui/material';
import { authApi } from '../api/client';
import { useAuth } from '../auth/AuthContext';

const apiBase = import.meta.env.VITE_API_BASE_URL || 'http://localhost:8088';

export default function LoginPage() {
  const navigate = useNavigate();
  const { login } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const [mode, setMode] = useState<'login' | 'register'>('login');
  const [displayName, setDisplayName] = useState('');
  const [role, setRole] = useState<'Athlete' | 'Trainer'>('Athlete');

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const res = mode === 'login'
        ? await authApi.login(email, password)
        : await authApi.register(email, password, displayName, role);
      login(res.data.accessToken, res.data.user);
      navigate('/');
    } catch {
      setError('Invalid credentials or server error');
    } finally {
      setLoading(false);
    }
  }

  return (
    <Box sx={{ minHeight: '100vh', display: 'flex', alignItems: 'center', justifyContent: 'center', bgcolor: '#f5f5f5' }}>
      <Box sx={{ bgcolor: 'white', p: 4, borderRadius: 2, width: 360, boxShadow: 3 }}>
        <Typography variant="h5" sx={{ mb: 3, textAlign: 'center', fontWeight: 700 }}>SportIn.Me</Typography>

        <ToggleButtonGroup value={mode} exclusive onChange={(_, v) => v && setMode(v)} fullWidth size="small" sx={{ mb: 3 }}>
          <ToggleButton value="login">Sign In</ToggleButton>
          <ToggleButton value="register">Register</ToggleButton>
        </ToggleButtonGroup>

        {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}

        <Box component="form" onSubmit={handleSubmit} sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
          {mode === 'register' && (
            <>
              <TextField label="Display Name" value={displayName} onChange={e => setDisplayName(e.target.value)} required fullWidth size="small" />
              <ToggleButtonGroup value={role} exclusive onChange={(_, v) => v && setRole(v)} fullWidth size="small">
                <ToggleButton value="Athlete">Athlete</ToggleButton>
                <ToggleButton value="Trainer">Trainer</ToggleButton>
              </ToggleButtonGroup>
            </>
          )}
          <TextField label="Email" type="email" value={email} onChange={e => setEmail(e.target.value)} required fullWidth size="small" />
          <TextField label="Password" type="password" value={password} onChange={e => setPassword(e.target.value)} required fullWidth size="small" />
          <Button type="submit" variant="contained" fullWidth disabled={loading}>
            {mode === 'login' ? 'Sign In' : 'Create Account'}
          </Button>
        </Box>

        <Divider sx={{ my: 3 }}>or continue with</Divider>

        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 1.5 }}>
          <Button variant="outlined" fullWidth href={`${apiBase}/api/auth/external/yandex`}>
            Yandex
          </Button>
          <Button variant="outlined" fullWidth href={`${apiBase}/api/auth/external/vkontakte`}>
            VK
          </Button>
        </Box>
      </Box>
    </Box>
  );
}
