import { useEffect, useState } from 'react';
import {
  Alert, Box, Button, FormControl, InputLabel, MenuItem, Paper, Select, TextField, Typography,
} from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { zonesApi, type UserZonesDto } from '../api/client';

export default function SettingsZonesPage() {
  const navigate = useNavigate();
  const [data, setData] = useState<UserZonesDto | null>(null);
  const [message, setMessage] = useState('');

  async function load(zoneTypeId?: number) {
    const response = await zonesApi.get(zoneTypeId);
    setData(response.data);
  }

  useEffect(() => {
    load();
  }, []);

  async function save() {
    if (!data) return;
    await zonesApi.save({
      zoneTypeId: data.zoneTypeId,
      zones: data.zones.map(zone => ({ zoneId: zone.zoneId, valueMax: zone.valueMax })),
    });
    setMessage('Zones saved');
    await load(data.zoneTypeId);
  }

  return (
    <Box className="legacy-training-page" sx={{ maxWidth: 720, mx: 'auto', p: 2 }}>
      <div className="legacy-subnav">
        <Button onClick={() => navigate('/settings')}>Profile</Button>
        <Button onClick={() => navigate('/settings/metrics')}>Metrics</Button>
        <Button variant="contained">Pulse zones</Button>
      </div>
      {message && <Alert severity="success" sx={{ mb: 2 }}>{message}</Alert>}
      <Paper className="legacy-well" sx={{ p: 2 }}>
        <Typography variant="h6" sx={{ mb: 2 }}>Pulse zones</Typography>
        <FormControl size="small" fullWidth sx={{ mb: 2 }}>
          <InputLabel>Zone type</InputLabel>
          <Select
            label="Zone type"
            value={data?.zoneTypeId ?? ''}
            onChange={event => load(Number(event.target.value))}
          >
            {data?.zoneTypes.map(type => (
              <MenuItem key={type.id} value={type.id}>{type.name} / {type.activityName}</MenuItem>
            ))}
          </Select>
        </FormControl>
        <table className="legacy-table">
          <thead>
            <tr>
              <th>Zone</th>
              <th>Min</th>
              <th>Max</th>
            </tr>
          </thead>
          <tbody>
            {data?.zones.map(zone => (
              <tr key={zone.zoneId}>
                <td>{zone.name}</td>
                <td>{zone.valueMin ?? '-'}</td>
                <td>
                  <TextField
                    size="small"
                    type="number"
                    value={zone.valueMax ?? ''}
                    onChange={event => setData(prev => prev && {
                      ...prev,
                      zones: prev.zones.map(item => item.zoneId === zone.zoneId
                        ? { ...item, valueMax: event.target.value === '' ? undefined : Number(event.target.value) }
                        : item),
                    })}
                  />
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        <Box sx={{ mt: 2 }}>
          <Button variant="contained" onClick={save}>Save</Button>
        </Box>
      </Paper>
    </Box>
  );
}
