import { Box, Typography } from '@mui/material';
import type { WorkoutActivityItemDto } from '../../api/client';
import { ActivityIcon } from '../ActivityIcon';
import { hhMmSsToDisplay } from '../../utils/duration';

interface Props {
  item: WorkoutActivityItemDto;
}

export default function WorkoutListItem({ item }: Props) {
  const planKm = item.valuePlan ? (item.valuePlan / 1000).toFixed(1) : '';
  const factKm = item.valueFact ? (item.valueFact / 1000).toFixed(1) : '';
  const planDur = hhMmSsToDisplay(item.durationPlan);
  const factDur = hhMmSsToDisplay(item.durationFact);

  return (
    <Box className="workout-activity-row">
      <Box className="workout-activity-icon">
        <ActivityIcon name={item.activityName} color="primary" />
      </Box>
      <Box className="workout-activity-main">
        <Typography component="strong">{item.activityName}</Typography>
        {item.placeTitle && <span>{item.placeTitle}</span>}
      </Box>
      <Box className="workout-activity-metric">
        <span>Distance</span>
        <strong>{planKm || '-'} / {factKm || '-'}</strong>
      </Box>
      <Box className="workout-activity-metric">
        <span>Time</span>
        <strong>{planDur || '-'} / {factDur || '-'}</strong>
      </Box>
    </Box>
  );
}
