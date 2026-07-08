import { useEffect, useState } from 'react';
import { Box, Button, CircularProgress, Paper, Typography } from '@mui/material';
import { useNavigate, useParams } from 'react-router-dom';
import { deviceDataApi, type DeviceDataDetailsDto } from '../api/client';
import { formatDistance } from '../utils/distance';

export default function DeviceDataDetailsPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [data, setData] = useState<DeviceDataDetailsDto | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;
    deviceDataApi.details(id).then(response => setData(response.data)).finally(() => setLoading(false));
  }, [id]);

  if (loading) return <Box sx={{ display: 'flex', justifyContent: 'center', pt: 4 }}><CircularProgress /></Box>;
  if (!data) return <Typography sx={{ p: 2 }}>Device data not found</Typography>;

  const firstTrack = data.laps.flatMap(lap => lap.trackpoints).filter(point => point.latitudeDegrees && point.longitudeDegrees);

  return (
    <Box className="legacy-training-page" sx={{ px: 2, pb: 4 }}>
      <div className="legacy-subnav">
        <Button onClick={() => navigate('/device-data')}>Device data</Button>
        <Button variant="contained">Details</Button>
      </div>
      <Paper className="legacy-well" sx={{ p: 2, mb: 2 }}>
        <Typography variant="h6">{data.fileName}</Typography>
        <Typography>Sport: {data.activityName ?? data.activitySport ?? '-'}</Typography>
        <Typography>Start: {data.start ? new Date(data.start).toLocaleString('ru-RU') : '-'}</Typography>
        <Typography>Duration: {data.durationSeconds ?? '-'} sec</Typography>
        <Typography>Distance: {formatDistance(Number(data.distanceMeters ?? 0), data.activityName ?? undefined)}</Typography>
      </Paper>
      <Paper sx={{ overflow: 'auto', mb: 2 }}>
        <table className="legacy-table">
          <thead>
            <tr>
              <th>Lap</th>
              <th>Start</th>
              <th>Time</th>
              <th>Distance</th>
              <th>Avg HR</th>
              <th>Max HR</th>
            </tr>
          </thead>
          <tbody>
            {data.laps.map((lap, index) => (
              <tr key={lap.id}>
                <td>{index + 1}</td>
                <td>{lap.startTime ? new Date(lap.startTime).toLocaleString('ru-RU') : '-'}</td>
                <td>{lap.totalTimeSeconds ?? '-'}</td>
                <td>{lap.distanceMeters ? formatDistance(Number(lap.distanceMeters), data.activityName ?? undefined) : '-'}</td>
                <td>{lap.averageHeartRateBpm ?? '-'}</td>
                <td>{lap.maximumHeartRateBpm ?? '-'}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </Paper>
      <Paper sx={{ overflow: 'auto', mb: 2 }}>
        <Typography variant="h6" sx={{ p: 2 }}>Track points</Typography>
        <table className="legacy-table">
          <thead>
            <tr>
              <th>Time</th>
              <th>HR</th>
              <th>Altitude</th>
              <th>Distance</th>
              <th>Speed</th>
              <th>Coordinates</th>
            </tr>
          </thead>
          <tbody>
            {data.laps.flatMap(lap => lap.trackpoints).slice(0, 500).map((point, index) => (
              <tr key={`${point.time}-${index}`}>
                <td>{point.time ? new Date(point.time).toLocaleTimeString('ru-RU') : '-'}</td>
                <td>{point.heartRateBpm ?? '-'}</td>
                <td>{point.altitudeMeters ?? '-'}</td>
                <td>{point.distanceMeters != null ? formatDistance(Number(point.distanceMeters), data.activityName ?? undefined) : '-'}</td>
                <td>{point.speed ?? '-'}</td>
                <td>{point.latitudeDegrees && point.longitudeDegrees ? `${point.latitudeDegrees}, ${point.longitudeDegrees}` : '-'}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </Paper>
      <Paper sx={{ p: 2 }}>
        <Typography variant="h6">Map data</Typography>
        {firstTrack.length === 0 ? (
          <Typography>No GPS points</Typography>
        ) : (
          <Typography>{firstTrack.length} GPS points available for map rendering.</Typography>
        )}
      </Paper>
    </Box>
  );
}
