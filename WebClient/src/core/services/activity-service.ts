import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { environment } from '../../environments/environment';
import { PaginatedResult } from '../../types/pagination';
import { Activity, ActivityDetailedDTO, ActivityFilter, ActivityListDTO, ActivityUpdateRequest } from '../../types/activity';
import { map, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ActivityService {
  private httpClient = inject(HttpClient);
  editMode = signal<boolean>(false);
  
  baseUrl = environment.activityUrl;

  getActivitiesPaged(filters: ActivityFilter): Observable<PaginatedResult<ActivityListDTO>> {
    let params = new HttpParams();
    params = params.append("page", filters.page);
    params = params.append("pageSize", filters.pageSize);

    if(filters.minPrice) params = params.append("minPrice", filters.minPrice);
    if(filters.maxPrice) params = params.append("maxPrice", filters.maxPrice);
    if(filters.minDuration) params = params.append("minDuration", filters.minDuration);
    if(filters.maxDuration) params = params.append("maxDuration", filters.maxDuration);
    
    params = params.append("orderBy", filters.orderBy);
    params = params.append("sortDirection", filters.sortDirection);

    return this.httpClient.get<{ result: PaginatedResult<ActivityListDTO> }>(
      this.baseUrl + 'activities', {params}
    ).pipe(
      map(response => response.result)
    );
  }

  getActivityById(id: string){
    return this.httpClient.get<ActivityDetailedDTO>
              (this.baseUrl + "activities/" + id);
  }

  updateActivity(activity: ActivityUpdateRequest) {
    return this.httpClient.put(this.baseUrl + "activity", activity)
  }
}
