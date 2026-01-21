export type ActivityDetailedDTO = {
  activity: Activity;
}

export type ActivityListDTO = {
  id: string
  locationId: any
  title: string
  description: string
  price: number
  avgRating: number
  ratedBy: number
  durationInHours: number
  activityPhotoUrl: any
  activityPhotoPublicId: any
  activityStatus: number
  updatedAt: string
}


export type Activity = {
  id: string
  locationId: any
  title: string
  description: string
  price: number
  avgRating: number
  ratedBy: number
  durationInHours: number
  activityPhotoUrl: any
  activityPhotoPublicId: any
  activityStatus: number
  updatedAt: string
  includes: Include[]
  necessities: Necessity[]
  ratings: Rating[]
}

export type Include = {
  id: string
  activityId: string
  title: string
  description: string
  isItenerary: boolean
}

export type Necessity = {
  id: string
  activityId: string
  title: string
  description: string
}

export type Rating = {
  id: string,
  activityId: string,
  description: string,
  rating: number
}

export class ActivityFilter {
  minPrice?: number;
  maxPrice?: number;
  minDuration?: number;
  maxDuration?: number;
  orderBy = 'UpdatedAt';
  sortDirection = 'ASC';
  page = 1;
  pageSize = 8;
}

export type ActivityUpdateRequest = {
  activity: {
    id: string | null;
    locationId: any;
    title: string;
    description: string;
    price: number;
    durationInHours: number;
    activityStatus: number;
    includes: {
      title: string;
      description: string;
      isItenerary: boolean;
    }[];
    necessities: {
      title: string;
      description: string;
    }[];
  };
};