import type { ComponentType } from 'react';
import DirectionsRunIcon from '@mui/icons-material/DirectionsRun';
import DirectionsBikeIcon from '@mui/icons-material/DirectionsBike';
import PoolIcon from '@mui/icons-material/Pool';
import FitnessCenterIcon from '@mui/icons-material/FitnessCenter';
import SelfImprovementIcon from '@mui/icons-material/SelfImprovement';
import DownhillSkiingIcon from '@mui/icons-material/DownhillSkiing';
import SportsMartialArtsIcon from '@mui/icons-material/SportsMartialArts';
import HotelIcon from '@mui/icons-material/Hotel';
import SportsIcon from '@mui/icons-material/Sports';
import { SvgIconProps } from '@mui/material';

const iconMap: Record<string, ComponentType<SvgIconProps>> = {
  Run: DirectionsRunIcon,
  Bike: DirectionsBikeIcon,
  Swim: PoolIcon,
  Gym: FitnessCenterIcon,
  Yoga: SelfImprovementIcon,
  NordicWalking: DirectionsRunIcon,
  Pilates: SelfImprovementIcon,
  Rest: HotelIcon,
  Ski: DownhillSkiingIcon,
  Skiing: DownhillSkiingIcon,
  Equestrian: SportsIcon,
  GameSport: SportsIcon,
  Physiotherapy: SelfImprovementIcon,
  Stratching: SelfImprovementIcon,
  Boxing: SportsMartialArtsIcon,
};

export function ActivityIcon({ name, ...props }: { name: string } & SvgIconProps) {
  const Icon = iconMap[name] ?? SportsIcon;
  return <Icon {...props} />;
}

export function activityImageUrl(iconUrl?: string, name?: string): string | undefined {
  if (iconUrl) return iconUrl;
  if (name) return `/activities/${name}.png`;
  return undefined;
}
