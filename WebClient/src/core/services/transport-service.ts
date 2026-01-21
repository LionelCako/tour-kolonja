import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { DriverDTO, ScheduleListDTO, Schedule, Driver } from '../../types/transport';

@Injectable({
  providedIn: 'root'
})
export class TransportService {
  private http = inject(HttpClient);
  private baseUrl = environment.transportUrl;

  getSchedules(firstName: string, lastName: string){
    return this.http.get<ScheduleListDTO>
      (this.baseUrl + "driver/default-schedules/" +  encodeURIComponent(firstName) + '/' +  encodeURIComponent(lastName));
  }

  getDriverByCredentials(firstName: string, lastName: string, email: string){
    return this.http.get<DriverDTO>
      (this.baseUrl + "driver/credentials/" +  encodeURIComponent(firstName) + '/' +  encodeURIComponent(lastName) + '/' +  encodeURIComponent(email));
  }

  getDriverById(id: string){
    return this.http.get<DriverDTO>(this.baseUrl + "driver/" + id);
  }

  updateSchedules(driverId: number, schedules: Schedule[]) {
    const modelToUpdate: Driver = {
      id: driverId,
      firstName: '',
      lastName: '',
      email: '',
      contactNumber: '',
      userId: 0,
      driverSchedules: schedules
    };
    return this.http.post(this.baseUrl + `driver`, modelToUpdate);
  }
}
