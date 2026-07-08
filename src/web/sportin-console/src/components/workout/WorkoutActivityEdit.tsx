import { Box, FormControl, IconButton, InputLabel, MenuItem, Select, TextField, Typography } from '@mui/material';
import AddIcon from '@mui/icons-material/Add';
import RemoveIcon from '@mui/icons-material/Remove';
import type { ActivityDto, ActivityPlaceDto, WorkoutActivityItemRequest } from '../../api/client';
import { hhMmSsToTimeInput, timeInputToHhMmSs } from '../../utils/duration';
import { parseDistanceInput, formatDistanceInput } from '../../utils/distance';
import { colors } from '../../theme/colors';

interface Props {
  activity: WorkoutActivityItemRequest;
  activities: ActivityDto[];
  places: ActivityPlaceDto[];
  showAdd: boolean;
  showDelete: boolean;
  onChange: (next: WorkoutActivityItemRequest) => void;
  onAdd: () => void;
  onDelete: () => void;
}

export default function WorkoutActivityEdit({
  activity,
  activities,
  places,
  showAdd,
  showDelete,
  onChange,
  onAdd,
  onDelete,
}: Props) {
  const activityPlaces = places.filter(place => place.activityId === activity.activityId);

  return (
    <Box sx={{ borderTop: '1px solid #eee', pt: 2, mt: 2 }}>
      <Box sx={{ display: 'flex', gap: 2, mb: 1.5, alignItems: 'center' }}>
        <Typography sx={{ minWidth: 120, fontSize: 15 }}>Activity</Typography>
        <FormControl size="small" fullWidth>
          <InputLabel>Activity</InputLabel>
          <Select
            value={activity.activityId || ''}
            label="Activity"
            onChange={e => onChange({
              ...activity,
              activityId: Number(e.target.value),
              activityPlaceId: undefined,
              placeTitle: undefined,
            })}
          >
            {activities.map(a => (
              <MenuItem key={a.id} value={a.id}>{a.name}</MenuItem>
            ))}
          </Select>
        </FormControl>
      </Box>
      <Box sx={{ display: 'flex', gap: 2, mb: 1.5, alignItems: 'center' }}>
        <Typography sx={{ minWidth: 120, fontSize: 15 }}>Place</Typography>
        {activityPlaces.length > 0 ? (
          <FormControl size="small" fullWidth>
            <InputLabel>Place</InputLabel>
            <Select
              value={activity.activityPlaceId ?? ''}
              label="Place"
              onChange={e => {
                const placeId = Number(e.target.value);
                const place = activityPlaces.find(p => p.id === placeId);
                onChange({ ...activity, activityPlaceId: placeId, placeTitle: place?.name });
              }}
            >
              {activityPlaces.map(place => (
                <MenuItem key={place.id} value={place.id}>{place.name}</MenuItem>
              ))}
            </Select>
          </FormControl>
        ) : (
          <TextField
            size="small"
            fullWidth
            value={activity.placeTitle ?? ''}
            onChange={e => onChange({ ...activity, placeTitle: e.target.value || undefined })}
          />
        )}
      </Box>
      <Box sx={{ display: 'flex', gap: 2, mb: 1.5, alignItems: 'center' }}>
        <Typography sx={{ minWidth: 120, fontSize: 15 }}>Value Plan (km)</Typography>
        <TextField
          size="small"
          type="number"
          fullWidth
          slotProps={{ htmlInput: { min: 0, step: 0.1 } }}
          placeholder="5.0"
          value={formatDistanceInput(activity.valuePlan)}
          onChange={e => onChange({ ...activity, valuePlan: parseDistanceInput(e.target.value) })}
        />
      </Box>
      <Box sx={{ display: 'flex', gap: 2, mb: 1.5, alignItems: 'center' }}>
        <Typography sx={{ minWidth: 120, fontSize: 15 }}>Value Fact (km)</Typography>
        <TextField
          size="small"
          type="number"
          fullWidth
          slotProps={{ htmlInput: { min: 0, step: 0.1 } }}
          placeholder="5.6"
          value={formatDistanceInput(activity.valueFact)}
          onChange={e => onChange({ ...activity, valueFact: parseDistanceInput(e.target.value) })}
        />
      </Box>
      <Box sx={{ display: 'flex', gap: 2, mb: 1.5, alignItems: 'center' }}>
        <Typography sx={{ minWidth: 120, fontSize: 15 }}>Duration Plan (h:m)</Typography>
        <TextField
          size="small"
          type="time"
          fullWidth
          value={hhMmSsToTimeInput(activity.durationPlan)}
          onChange={e => onChange({ ...activity, durationPlan: timeInputToHhMmSs(e.target.value) })}
          slotProps={{ inputLabel: { shrink: true } }}
        />
      </Box>
      <Box sx={{ display: 'flex', gap: 2, mb: 1.5, alignItems: 'center' }}>
        <Typography sx={{ minWidth: 120, fontSize: 15 }}>Duration Fact</Typography>
        <TextField
          size="small"
          type="time"
          fullWidth
          value={hhMmSsToTimeInput(activity.durationFact)}
          onChange={e => onChange({ ...activity, durationFact: timeInputToHhMmSs(e.target.value) })}
          slotProps={{ inputLabel: { shrink: true } }}
        />
      </Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', mt: 1 }}>
        <IconButton
          onClick={onDelete}
          disabled={!showDelete}
          sx={{ color: colors.orange, visibility: showDelete ? 'visible' : 'hidden' }}
        >
          <RemoveIcon />
        </IconButton>
        <IconButton
          onClick={onAdd}
          disabled={!showAdd}
          sx={{ color: colors.orange, visibility: showAdd ? 'visible' : 'hidden' }}
        >
          <AddIcon />
        </IconButton>
      </Box>
    </Box>
  );
}
