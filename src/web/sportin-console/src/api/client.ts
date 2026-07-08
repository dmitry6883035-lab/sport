import axios from 'axios';

const apiBase = import.meta.env.VITE_API_BASE_URL || 'http://localhost:8088';

export const api = axios.create({ baseURL: apiBase });

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('access_token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

export interface TokenResponse {
  accessToken: string;
  expiresIn: number;
  user: UserProfile;
}

export interface UserProfile {
  id: string;
  email: string;
  displayName: string;
  role: string;
}

export interface ActivityDto {
  id: number;
  name: string;
  description?: string;
  iconUrl?: string;
}

export interface ActivityPlaceDto {
  id: number;
  activityId: number;
  name: string;
}

export interface WorkoutActivityItemDto {
  id: string;
  activityId: number;
  activityPlaceId?: number;
  activityName: string;
  activityIconUrl?: string;
  placeTitle?: string;
  valuePlan: number;
  valueFact: number;
  durationPlan: string;
  durationFact: string;
}

export interface WorkoutSessionDto {
  id: string;
  workoutDate: string;
  calendarId: number;
  dayTime: number;
  description?: string;
  preActivityComment?: string;
  postActivityComment?: string;
  tags?: string;
  hyperLink?: string;
  satisfaction?: number;
  health?: number;
  createdAt: string;
  activities: WorkoutActivityItemDto[];
}

export interface WorkoutActivityItemRequest {
  id?: string;
  activityId: number;
  activityPlaceId?: number;
  placeTitle?: string;
  valuePlan: number;
  valueFact: number;
  durationPlan: string;
  durationFact: string;
}

export interface WorkoutSessionSaveRequest {
  workoutDate: string;
  calendarId?: number;
  dayTime?: number;
  description?: string;
  preActivityComment?: string;
  postActivityComment?: string;
  tags?: string;
  hyperLink?: string;
  satisfaction?: number;
  health?: number;
  activities: WorkoutActivityItemRequest[];
}

export interface TrainingCalendarDto {
  selectedDate: string;
  previousDate: string;
  nextDate: string;
  weeksCount: number;
  subjectUser?: UserSummaryDto | null;
  weeks: TrainingCalendarWeekDto[];
}

export interface TrainingCalendarWeekDto {
  start: string;
  end: string;
  totalPlannedSeconds: number;
  totalFactSeconds: number;
  days: TrainingCalendarDayDto[];
  mesocycles: TrainingCalendarMesocycleDto[];
  activityValues: TrainingCalendarActivityValueDto[];
}

export interface TrainingCalendarDayDto {
  date: string;
  isToday: boolean;
  slots: TrainingCalendarSlotDto[];
  coachNotes: TrainingCalendarCoachNoteDto[];
  metricValues: TrainingCalendarMetricValueDto[];
  competitions: TrainingCalendarCompetitionDto[];
}

export interface TrainingCalendarSlotDto {
  dayTime: number;
  title: string;
  workouts: WorkoutSessionDto[];
}

export interface TrainingCalendarMesocycleDto {
  id: number;
  name: string;
  description?: string;
  color: string;
  start: string;
  end: string;
}

export interface TrainingCalendarActivityValueDto {
  activityId: number;
  activityName: string;
  activityIconUrl?: string;
  valuePlan: number;
  valueFact: number;
  durationPlanSeconds: number;
  durationFactSeconds: number;
}

export interface TrainingCalendarCoachNoteDto {
  id: string;
  noteType: number;
  typeName: string;
  message?: string;
  needsAttention: boolean;
}

export interface TrainingCalendarMetricValueDto {
  id: string;
  dayTime: number;
  metricName: string;
  metricShortName: string;
  value: number;
}

export interface UserMetricDto {
  id: number;
  name: string;
  shortName: string;
  note?: string;
  isSelected: boolean;
}

export interface UserMetricsDto {
  metrics: UserMetricDto[];
}

export interface MetricValueDto {
  id: string;
  metricId: number;
  metricName: string;
  metricShortName: string;
  date: string;
  dayTime: number;
  value?: number;
  isCopiedFromPrevious: boolean;
}

export interface MetricValuesDto {
  date: string;
  dayTime: number;
  values: MetricValueDto[];
}

export interface SaveMetricValuesRequest {
  date: string;
  dayTime: number;
  values: { metricId: number; value?: number }[];
}

export interface CoachNoteDto {
  id: string;
  userId: string;
  creatorId: string;
  start: string;
  end?: string;
  noteType: number;
  typeName: string;
  message: string;
  needsAttention: boolean;
  createdAt: string;
}

export interface SaveCoachNoteRequest {
  start: string;
  end?: string;
  noteType: number;
  message: string;
}

export interface ZoneTypeDto {
  id: number;
  name: string;
  activityId: number;
  activityName: string;
  note?: string;
}

export interface UserZoneDto {
  zoneId: number;
  name: string;
  note?: string;
  valueMin?: number;
  valueMax?: number;
}

export interface UserZonesDto {
  zoneTypeId: number;
  zoneTypes: ZoneTypeDto[];
  zones: UserZoneDto[];
}

export interface PlannedActualStatisticsDto {
  start: string;
  end: string;
  activities: ActivityPlannedActualDto[];
}

export interface ActivityPlannedActualDto {
  activityId: number;
  activityName: string;
  valuePlan: number;
  valueFact: number;
  durationPlanSeconds: number;
  durationFactSeconds: number;
}

export interface MetricsStatisticsDto {
  start: string;
  end: string;
  dayTime: number;
  metrics: MetricSeriesDto[];
  workoutDurations: WorkoutDurationSeriesPointDto[];
}

export interface MetricSeriesDto {
  metricId: number;
  metricName: string;
  metricShortName: string;
  points: { date: string; value: number }[];
}

export interface WorkoutDurationSeriesPointDto {
  date: string;
  durationPlanSeconds: number;
  durationFactSeconds: number;
}

export interface DeviceDataListDto {
  page: number;
  pageSize: number;
  total: number;
  items: DeviceDataListItemDto[];
}

export interface DeviceDataListItemDto {
  id: string;
  fileName: string;
  activityId?: number;
  activityName?: string;
  workoutSessionId?: string;
  loadTime?: string;
  start?: string;
  durationSeconds?: number;
  distanceMeters?: number;
  status: number;
}

export interface DeviceDataDetailsDto extends DeviceDataListItemDto {
  note?: string;
  activitySport?: string;
  laps: DeviceDataLapDto[];
}

export interface DeviceDataLapDto {
  id: string;
  startTime?: string;
  totalTimeSeconds?: number;
  distanceMeters?: number;
  maximumSpeed?: number;
  calories?: number;
  averageHeartRateBpm?: number;
  maximumHeartRateBpm?: number;
  trackpoints: DeviceDataTrackPointDto[];
}

export interface DeviceDataTrackPointDto {
  time?: string;
  latitudeDegrees?: number;
  longitudeDegrees?: number;
  altitudeMeters?: number;
  distanceMeters?: number;
  heartRateBpm?: number;
  cadence?: number;
  power?: number;
  speed?: number;
}

export interface TrainingCalendarCompetitionDto {
  id: string;
  title: string;
  pictureUrl?: string;
}

export interface MesocyclesDto {
  start: string;
  end: string;
  notations: MesocycleNotationDto[];
  weeks: MesocycleWeekDto[];
}

export interface MesocycleNotationDto {
  id: number;
  name: string;
  types: MesocycleTypeDto[];
}

export interface MesocycleTypeDto {
  id: number;
  notationId: number;
  name: string;
  displayName: string;
  description?: string;
  color: string;
}

export interface MesocycleWeekDto {
  weekNo: number;
  start: string;
  end: string;
  totalPlannedSeconds: number;
  totalFactSeconds: number;
  mesocycles: TrainingCalendarMesocycleDto[];
  activityValues: TrainingCalendarActivityValueDto[];
  coachNotes: TrainingCalendarCoachNoteDto[];
  competitions: TrainingCalendarCompetitionDto[];
}

export interface SetMesocycleRequest {
  start: string;
  mesocycleTypeId: number;
}

export const authApi = {
  login: (email: string, password: string) =>
    api.post<TokenResponse>('/api/auth/login', { email, password }),
  register: (email: string, password: string, displayName: string, role: string) =>
    api.post<TokenResponse>('/api/auth/register', { email, password, displayName, role }),
  me: () => api.get<UserProfile>('/api/auth/me'),
  updateProfile: (displayName: string) =>
    api.put<UserProfile>('/api/auth/me', { displayName }),
};

export const workoutsApi = {
  list: (params?: { from?: string; to?: string; calendarId?: number; activityIds?: number[]; tags?: string }) =>
    api.get<{ workouts: WorkoutSessionDto[] }>('/api/workouts', { params }),
  get: (id: string) => api.get<WorkoutSessionDto>(`/api/workouts/${id}`),
  print: (id: string) => api.get<WorkoutSessionDto>(`/api/workouts/${id}/print`),
  export: (params?: { from?: string; to?: string; calendarId?: number; activityIds?: number[]; tags?: string }) =>
    api.get<Blob>('/api/workouts/export', { params, responseType: 'blob' }),
  create: (data: WorkoutSessionSaveRequest) =>
    api.post<WorkoutSessionDto>('/api/workouts', data),
  update: (id: string, data: WorkoutSessionSaveRequest) =>
    api.put<WorkoutSessionDto>(`/api/workouts/${id}`, data),
  duplicate: (id: string) => api.post<WorkoutSessionDto>(`/api/workouts/${id}/duplicate`),
  delete: (id: string) => api.delete(`/api/workouts/${id}`),
};

export const activitiesApi = {
  list: () => api.get<{ activities: ActivityDto[] }>('/api/activities'),
  places: (activityId?: number) => api.get<ActivityPlaceDto[]>('/api/activities/places', { params: { activityId } }),
};

export const trainingApi = {
  calendar: (params?: { selectedDate?: string; weeks?: number; calendarId?: number; userId?: string }) =>
    api.get<TrainingCalendarDto>('/api/training/calendar', { params }),
  printCalendar: (params?: { selectedDate?: string; weeks?: number; calendarId?: number; userId?: string }) =>
    api.get<TrainingCalendarDto>('/api/training/calendar/print', { params }),
  exportICal: (params?: { selectedDate?: string; weeks?: number; calendarId?: number; userId?: string }) =>
    api.get<Blob>('/api/training/calendar/export.ics', { params, responseType: 'blob' }),
  mesocycles: (params?: { start?: string; end?: string }) =>
    api.get<MesocyclesDto>('/api/training/mesocycles', { params }),
  setMesocycle: (data: SetMesocycleRequest) =>
    api.put('/api/training/mesocycles', data),
  deleteMesocycle: (start: string) =>
    api.delete('/api/training/mesocycles', { params: { start } }),
};

export const metricsApi = {
  user: () => api.get<UserMetricsDto>('/api/metrics/user'),
  saveUser: (metricIds: number[]) => api.put('/api/metrics/user', { metricIds }),
  values: (params: { date: string; dayTime: number }) =>
    api.get<MetricValuesDto>('/api/metrics/values', { params }),
  saveValues: (data: SaveMetricValuesRequest) => api.put('/api/metrics/values', data),
  deleteValues: (params: { date: string; dayTime: number }) =>
    api.delete('/api/metrics/values', { params }),
};

export const coachNotesApi = {
  list: (params: { start: string; end: string }) => api.get<CoachNoteDto[]>('/api/coach-notes', { params }),
  get: (id: string) => api.get<CoachNoteDto>(`/api/coach-notes/${id}`),
  create: (data: SaveCoachNoteRequest) => api.post<CoachNoteDto>('/api/coach-notes', data),
  update: (id: string, data: SaveCoachNoteRequest) => api.put<CoachNoteDto>(`/api/coach-notes/${id}`, data),
  delete: (id: string) => api.delete(`/api/coach-notes/${id}`),
};

export const zonesApi = {
  get: (zoneTypeId?: number) => api.get<UserZonesDto>('/api/zones', { params: { zoneTypeId } }),
  save: (data: { zoneTypeId: number; zones: { zoneId: number; valueMax?: number }[] }) => api.put('/api/zones', data),
};

export const statisticsApi = {
  plannedActual: (params: { start: string; end: string }) =>
    api.get<PlannedActualStatisticsDto>('/api/statistics/planned-actual', { params }),
  plannedActualExport: (params: { start: string; end: string }) =>
    api.get<Blob>('/api/statistics/planned-actual/export', { params, responseType: 'blob' }),
  metrics: (params: { start: string; end: string; dayTime: number }) =>
    api.get<MetricsStatisticsDto>('/api/statistics/metrics', { params }),
  metricsExport: (params: { start: string; end: string; dayTime: number }) =>
    api.get<Blob>('/api/statistics/metrics/export', { params, responseType: 'blob' }),
};

export const deviceDataApi = {
  list: (params?: { page?: number; pageSize?: number }) => api.get<DeviceDataListDto>('/api/device-data', { params }),
  details: (id: string) => api.get<DeviceDataDetailsDto>(`/api/device-data/${id}`),
  upload: (file: File) => {
    const formData = new FormData();
    formData.append('file', file);
    return api.post<DeviceDataDetailsDto>('/api/device-data/upload', formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    });
  },
  recalculate: (id: string) => api.post(`/api/device-data/${id}/recalculate`),
  attention: (id: string) => api.post(`/api/device-data/${id}/attention`),
  delete: (id: string) => api.delete(`/api/device-data/${id}`),
};

export interface BlogPostDto {
  id: number;
  title: string;
  excerpt: string;
  coverImageUrl?: string | null;
  author: string;
  publishedAt: string;
  isLocked: boolean;
}

export interface BlogPostDetailDto {
  id: number;
  userId: number;
  title: string;
  text: string;
  author: string;
  publishedAt: string;
  lastEditDate: string | null;
  isLocked: boolean;
}

export interface UpdateBlogPostRequest {
  title: string;
  text: string;
  isLocked: boolean;
}

export interface BlogsListResponse {
  page: number;
  pageSize: number;
  total: number;
  posts: BlogPostDto[];
}

export const blogsApi = {
  list: (params?: { search?: string; page?: number; pageSize?: number }) =>
    api.get<BlogsListResponse>('/api/blogs', { params }),
  get: (id: number | string) => api.get<BlogPostDetailDto>(`/api/blogs/${id}`),
  update: (id: number | string, data: UpdateBlogPostRequest) =>
    api.put<BlogPostDetailDto>(`/api/blogs/${id}`, data),
};

export interface UserSummaryDto {
  id: string;
  displayName: string;
  role: string;
}

export interface SportsmanDto {
  user: UserSummaryDto;
  trainers: UserSummaryDto[];
  lastPlannedWorkoutDate?: string | null;
  plannedSeconds: number;
  factSeconds: number;
  workoutCount: number;
}

export interface SportsmenListDto {
  weekStart: string;
  selectedTrainer?: UserSummaryDto | null;
  sportsmen: SportsmanDto[];
}

export interface CoachingCompanyListItemDto {
  id: string;
  name: string;
  website?: string | null;
  description?: string | null;
  trainersCount: number;
  athletesCount: number;
}

export interface CoachingCompanyMemberDto {
  id: string;
  userId: string;
  displayName: string;
  role: string;
  isAdmin: boolean;
  isTrainer: boolean;
  isAthlete: boolean;
  canViewCalendar: boolean;
}

export interface CoachingCompanyDetailDto {
  id: string;
  name: string;
  website?: string | null;
  description?: string | null;
  admins: CoachingCompanyMemberDto[];
  trainers: CoachingCompanyMemberDto[];
  athletes: CoachingCompanyMemberDto[];
}

export const coachApi = {
  trainers: () => api.get<{ trainers: UserSummaryDto[] }>('/api/coach/trainers'),
  sportsmen: (params?: { trainerId?: string; weekStart?: string }) =>
    api.get<SportsmenListDto>('/api/coach/sportsmen', { params }),
};

export const teamsApi = {
  list: () => api.get<CoachingCompanyListItemDto[]>('/api/teams'),
  get: (id: string) => api.get<CoachingCompanyDetailDto>(`/api/teams/${id}`),
};
