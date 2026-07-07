import type { WorkoutActivityItemRequest } from '../../api/client';

export function emptyActivity(activityId = 1): WorkoutActivityItemRequest {
  return {
    activityId,
    valuePlan: 0,
    valueFact: 0,
    durationPlan: '00:00:00',
    durationFact: '00:00:00',
  };
}
