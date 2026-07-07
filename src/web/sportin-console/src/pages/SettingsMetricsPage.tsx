import { useEffect, useState } from 'react';
import { Alert, Box, Button, Checkbox, FormControlLabel, Paper, Typography } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { metricsApi, type UserMetricDto } from '../api/client';

export default function SettingsMetricsPage() {
  const navigate = useNavigate();
  const [metrics, setMetrics] = useState<UserMetricDto[]>([]);
  const [message, setMessage] = useState('');

  useEffect(() => {
    metricsApi.user().then(response => setMetrics(response.data.metrics));
  }, []);

  async function save() {
    await metricsApi.saveUser(metrics.filter(metric => metric.isSelected).map(metric => metric.id));
    setMessage('Metrics saved');
  }

  return (
    <Box className="legacy-training-page" sx={{ maxWidth: 720, mx: 'auto', p: 2 }}>
      <div className="legacy-subnav">
        <Button onClick={() => navigate('/settings')}>Profile</Button>
        <Button variant="contained">Metrics</Button>
        <Button onClick={() => navigate('/settings/zones')}>Pulse zones</Button>
      </div>
      {message && <Alert severity="success" sx={{ mb: 2 }}>{message}</Alert>}
      <Paper className="legacy-well" sx={{ p: 2 }}>
        <Typography variant="h6" sx={{ mb: 1 }}>Metrics</Typography>
        {metrics.map(metric => (
          <FormControlLabel
            key={metric.id}
            control={<Checkbox checked={metric.isSelected} onChange={() => setMetrics(prev => prev.map(item => item.id === metric.id ? { ...item, isSelected: !item.isSelected } : item))} />}
            label={`${metric.name} (${metric.shortName})`}
          />
        ))}
        <Box sx={{ mt: 2 }}>
          <Button variant="contained" onClick={save}>Save</Button>
        </Box>
      </Paper>
    </Box>
  );
}
