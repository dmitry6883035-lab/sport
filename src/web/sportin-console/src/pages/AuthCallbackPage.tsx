import { useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { Box, CircularProgress, Typography } from '@mui/material';
import { jwtDecode } from 'jwt-decode';
import { useAuth } from '../auth/AuthContext';
import type { UserProfile } from '../api/client';

interface JwtPayload {
  sub: string;
  email: string;
  display_name: string;
  role: string;
}

export default function AuthCallbackPage() {
  const [params] = useSearchParams();
  const navigate = useNavigate();
  const { login } = useAuth();

  useEffect(() => {
    const token = params.get('token');
    if (!token) { navigate('/login'); return; }
    const payload = jwtDecode<JwtPayload>(token);
    const user: UserProfile = {
      id: payload.sub,
      email: payload.email,
      displayName: payload.display_name,
      role: payload.role,
    };
    login(token, user);
    navigate('/');
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', minHeight: '100vh', gap: 2 }}>
      <CircularProgress />
      <Typography>Signing in...</Typography>
    </Box>
  );
}
