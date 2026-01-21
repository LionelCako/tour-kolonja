import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { LocationTypeList } from '../../types/location';
import { map, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LocationTypeService {
  private httpClient = inject(HttpClient);

  baseUrl = environment.activityUrl;

  getLocationTypes(): Observable<LocationTypeList> {
    return this.httpClient.get<LocationTypeList>(
      this.baseUrl + 'locationType'
    );
  }
}
