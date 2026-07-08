import { ChangeEvent, useEffect, useState } from 'react';
import { Box, Button, CircularProgress, Paper, Typography } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { deviceDataApi, type DeviceDataListItemDto } from '../api/client';
import { formatDistance } from '../utils/distance';

function statusName(status: number) {
  switch (status) {
    case 0: return 'New';
    case 1: return 'Ready';
    case 2: return 'Error';
    case 3: return 'Attention';
    case 4: return 'Delete';
    default: return String(status);
  }
}

export default function DeviceDataListPage() {
  const navigate = useNavigate();
  const [items, setItems] = useState<DeviceDataListItemDto[]>([]);
  const [loading, setLoading] = useState(true);

  async function load() {
    setLoading(true);
    try {
      const response = await deviceDataApi.list();
      setItems(response.data.items);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    load();
  }, []);

  async function upload(event: ChangeEvent<HTMLInputElement>) {
    const file = event.target.files?.[0];
    if (!file) return;
    await deviceDataApi.upload(file);
    event.target.value = '';
    await load();
  }

  async function setAttention(id: string) {
    await deviceDataApi.attention(id);
    await load();
  }

  async function recalculate(id: string) {
    await deviceDataApi.recalculate(id);
    await load();
  }

  async function remove(id: string) {
    await deviceDataApi.delete(id);
    await load();
  }

  return (
    <Box className="legacy-training-page" sx={{ px: 2, pb: 4 }}>
      <div className="legacy-subnav">
        <Button variant="contained">Device data</Button>
        <Button onClick={() => navigate('/statistics')}>Charts</Button>
      </div>
      <Paper className="legacy-well" sx={{ p: 2, mb: 2 }}>
        <Typography variant="h6" sx={{ mb: 1 }}>Upload file</Typography>
        <Button variant="contained" component="label">
          Upload TCX/HRM/FIT
          <input hidden type="file" onChange={upload} />
        </Button>
      </Paper>
      {loading ? <CircularProgress /> : (
        <Paper sx={{ overflow: 'auto' }}>
          <table className="legacy-table">
            <thead>
              <tr>
                <th>File</th>
                <th>Activity</th>
                <th>Start</th>
                <th>Distance</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {items.map(item => (
                <tr key={item.id}>
                  <td onClick={() => navigate(`/device-data/${item.id}`)}>{item.fileName}</td>
                  <td>{item.activityName ?? '-'}</td>
                  <td>{item.start ? new Date(item.start).toLocaleString('ru-RU') : '-'}</td>
                  <td>{item.distanceMeters ? formatDistance(Number(item.distanceMeters), item.activityName ?? undefined) : '-'}</td>
                  <td>{statusName(item.status)}</td>
                  <td>
                    <Button size="small" onClick={() => recalculate(item.id)}>Recalculate</Button>
                    <Button size="small" onClick={() => setAttention(item.id)}>Attention</Button>
                    <Button size="small" color="error" onClick={() => remove(item.id)}>Delete</Button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </Paper>
      )}
    </Box>
  );
}
