/** API stores distances in meters (ValuePlanMeters / ValueFactMeters). */
export function metersToKm(meters: number): number {
  return meters / 1000;
}

export function kmToMeters(km: number): number {
  return Math.round(km * 1000);
}

/** Parse distance from workout edit field (labeled km). Values >= 1000 are treated as meters. */
export function parseDistanceInput(raw: string | number): number {
  const value = Number(raw) || 0;
  if (!value) return 0;
  if (value >= 1000) return Math.round(value);
  return kmToMeters(value);
}

/** Display stored meters in km for edit inputs. */
export function formatDistanceInput(meters: number): number | '' {
  if (!meters) return '';
  return metersToKm(meters);
}

function prefersMeters(activityName?: string): boolean {
  const normalized = activityName?.toLowerCase() ?? '';
  return normalized.includes('swim');
}

/** Display distance always in meters (for compact workout cards). */
export function formatDistanceMeters(meters: number): string {
  if (!meters) return '-';
  return `${Math.round(meters).toLocaleString('en-US')} m`;
}

/** Display distance from meters: km for run/bike, meters for short/swim distances. */
export function formatDistance(meters: number, activityName?: string): string {
  if (!meters) return '-';
  if (prefersMeters(activityName) && meters < 10000) {
    return `${Math.round(meters)} m`;
  }
  if (meters < 1000) {
    return `${Math.round(meters)} m`;
  }
  return `${metersToKm(meters).toFixed(1)} km`;
}

/** Compact pair for plan/fact lines, e.g. "5.0 km / 5.6 km". */
export function formatDistancePair(planMeters: number, factMeters: number, activityName?: string): string {
  return `${formatDistance(planMeters, activityName)} / ${formatDistance(factMeters, activityName)}`;
}
