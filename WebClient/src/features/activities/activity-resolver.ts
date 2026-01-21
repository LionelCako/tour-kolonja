import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { ActivityService } from '../../core/services/activity-service';
import { ActivityDetailedDTO } from '../../types/activity';
import { EMPTY } from 'rxjs';

export const activityResolver: ResolveFn<ActivityDetailedDTO> = (route, state) => {
  const activityService = inject(ActivityService);
  const router = inject(Router);
  const activityId = route.paramMap.get('id');

  if(!activityId)
  {
    router.navigateByUrl('/not-found');
    return EMPTY;
  }

  return activityService.getActivityById(activityId);
};
