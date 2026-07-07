import { useEffect, useState } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import {
  Box, Typography, IconButton, TextField, Button, CircularProgress, Alert,
  FormControl, InputLabel, MenuItem, Select,
} from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import PrintIcon from '@mui/icons-material/Print';
import { activitiesApi, workoutsApi } from '../api/client';
import type { ActivityDto, ActivityPlaceDto, WorkoutActivityItemRequest, WorkoutSessionDto } from '../api/client';
import WorkoutActivityEdit from '../components/workout/WorkoutActivityEdit';
import { emptyActivity } from '../components/workout/emptyActivity';
import { formatShortDate } from '../utils/dates';

function sessionToActivities(session?: WorkoutSessionDto): WorkoutActivityItemRequest[] {
  if (!session?.activities.length) return [emptyActivity()];
  return session.activities.map(a => ({
    id: a.id,
    activityId: a.activityId,
    activityPlaceId: a.activityPlaceId,
    placeTitle: a.placeTitle,
    valuePlan: a.valuePlan,
    valueFact: a.valueFact,
    durationPlan: a.durationPlan,
    durationFact: a.durationFact,
  }));
}

export default function WorkoutEditPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const location = useLocation();
  const isNew = id === 'new';
  const queryDate = new URLSearchParams(location.search).get('date');
  const [activities, setActivities] = useState<ActivityDto[]>([]);
  const [places, setPlaces] = useState<ActivityPlaceDto[]>([]);
  const [loading, setLoading] = useState(!isNew);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [workoutDate, setWorkoutDate] = useState(queryDate ?? new Date().toISOString().slice(0, 10));
  const [dayTime, setDayTime] = useState(0);
  const [description, setDescription] = useState('');
  const [preComment, setPreComment] = useState('');
  const [postComment, setPostComment] = useState('');
  const [tags, setTags] = useState('');
  const [hyperLink, setHyperLink] = useState('');
  const [health, setHealth] = useState('');
  const [satisfaction, setSatisfaction] = useState('');
  const [items, setItems] = useState<WorkoutActivityItemRequest[]>([emptyActivity()]);

  useEffect(() => {
    activitiesApi.list().then(r => setActivities(r.data.activities));
    activitiesApi.places().then(r => setPlaces(r.data));
    if (isNew) return;
    workoutsApi.get(id!).then(r => {
      const s = r.data;
      setWorkoutDate(s.workoutDate);
      setDayTime(s.dayTime);
      setDescription(s.description ?? '');
      setPreComment(s.preActivityComment ?? '');
      setPostComment(s.postActivityComment ?? '');
      setTags(s.tags ?? '');
      setHyperLink(s.hyperLink ?? '');
      setHealth(s.health?.toString() ?? '');
      setSatisfaction(s.satisfaction?.toString() ?? '');
      setItems(sessionToActivities(s));
    }).finally(() => setLoading(false));
  }, [id, isNew]);

  function updateItem(index: number, next: WorkoutActivityItemRequest) {
    setItems(prev => prev.map((item, i) => i === index ? next : item));
  }

  function addItem() {
    if (items.length >= 3) return;
    const defaultId = activities[0]?.id ?? 1;
    setItems(prev => [...prev, emptyActivity(defaultId)]);
  }

  function removeItem(index: number) {
    if (items.length <= 1) return;
    setItems(prev => prev.filter((_, i) => i !== index));
  }

  async function handleSave() {
    setError('');
    setSaving(true);
    const payload = {
      workoutDate,
      calendarId: 2,
      dayTime,
      description,
      preActivityComment: preComment,
      postActivityComment: postComment,
      tags,
      hyperLink,
      health: health === '' ? undefined : Number(health),
      satisfaction: satisfaction === '' ? undefined : Number(satisfaction),
      activities: items,
    };
    try {
      if (isNew) {
        await workoutsApi.create(payload);
      } else {
        await workoutsApi.update(id!, payload);
      }
      navigate('/workouts');
    } catch {
      setError('Failed to save workout');
    } finally {
      setSaving(false);
    }
  }

  if (loading) {
    return <Box sx={{ display: 'flex', justifyContent: 'center', pt: 4 }}><CircularProgress /></Box>;
  }

  return (
    <Box sx={{ maxWidth: 720, mx: 'auto', pb: 4 }}>
      <Box sx={{ display: 'flex', alignItems: 'center', px: 1, py: 1, borderBottom: '1px solid #eee' }}>
        <IconButton onClick={() => navigate(-1)}><ArrowBackIcon /></IconButton>
        <Typography variant="h6" sx={{ flex: 1, textAlign: 'center' }}>Workout</Typography>
        {!isNew && <IconButton onClick={() => window.print()}><PrintIcon /></IconButton>}
        <Button onClick={handleSave} disabled={saving}>Save</Button>
      </Box>
      <Box sx={{ p: 2, display: 'flex', flexDirection: 'column', gap: 2 }}>
        {error && <Alert severity="error">{error}</Alert>}
        <Box sx={{ display: 'flex', gap: 2, alignItems: 'center' }}>
          <Typography sx={{ minWidth: 80 }}>Date</Typography>
          <TextField
            type="date"
            size="small"
            fullWidth
            value={workoutDate}
            onChange={e => setWorkoutDate(e.target.value)}
            slotProps={{ inputLabel: { shrink: true } }}
          />
          <Typography variant="body2" color="text.secondary">{formatShortDate(workoutDate)}</Typography>
        </Box>
        <Box sx={{ display: 'flex', gap: 2, alignItems: 'center' }}>
          <Typography sx={{ minWidth: 80 }}>Day time</Typography>
          <FormControl size="small" fullWidth>
            <InputLabel>Day time</InputLabel>
            <Select value={dayTime} label="Day time" onChange={e => setDayTime(Number(e.target.value))}>
              <MenuItem value={0}>Morning</MenuItem>
              <MenuItem value={2}>Noon</MenuItem>
              <MenuItem value={1}>Evening</MenuItem>
              <MenuItem value={3}>Night</MenuItem>
            </Select>
          </FormControl>
        </Box>
        {items.map((item, index) => (
          <WorkoutActivityEdit
            key={index}
            activity={item}
            activities={activities}
            places={places}
            showAdd={index === items.length - 1 && items.length < 3}
            showDelete={items.length > 1}
            onChange={next => updateItem(index, next)}
            onAdd={addItem}
            onDelete={() => removeItem(index)}
          />
        ))}
        <TextField
          label="Description"
          multiline
          rows={4}
          fullWidth
          value={description}
          onChange={e => setDescription(e.target.value)}
        />
        <TextField
          label="Tags"
          fullWidth
          value={tags}
          onChange={e => setTags(e.target.value)}
        />
        <TextField
          label="Hyperlink"
          fullWidth
          value={hyperLink}
          onChange={e => setHyperLink(e.target.value)}
        />
        <Box sx={{ display: 'flex', gap: 2 }}>
          <TextField
            label="Health"
            type="number"
            fullWidth
            value={health}
            onChange={e => setHealth(e.target.value)}
          />
          <TextField
            label="Satisfaction"
            type="number"
            fullWidth
            value={satisfaction}
            onChange={e => setSatisfaction(e.target.value)}
          />
        </Box>
        <TextField
          label="Comment before workout"
          multiline
          rows={2}
          fullWidth
          value={preComment}
          onChange={e => setPreComment(e.target.value)}
        />
        <TextField
          label="Comment after workout"
          multiline
          rows={2}
          fullWidth
          value={postComment}
          onChange={e => setPostComment(e.target.value)}
        />
      </Box>
    </Box>
  );
}
