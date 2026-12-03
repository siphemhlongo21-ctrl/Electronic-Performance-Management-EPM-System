import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IForgotPasswordRequest, ISchedule } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class SchedulerService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  recoverPassword(email: string, serviceNumber: string): Observable<any> {
    let request = <IForgotPasswordRequest>{
      email: email,
      serviceNumber: serviceNumber
    };
    let url = `${this._configService.epmApiBaseUrl}/account/forgotpassword`;
    return this._httpService.post(url, request);
  }
  scheduleMeeting(schedule: ISchedule):Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/notifications/schedules`;
    return this._httpService.post(url, schedule);
  }

  deleteMeeting(scheduleId: number):Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/notifications/schedules/${scheduleId}/delete`;
    return this._httpService.delete(url);
  }

  getMyMeetings(serviceNumber: string):Observable<ISchedule[]> {
    let url = `${this._configService.epmApiBaseUrl}/notifications/schedules/${serviceNumber}`;
    return this._httpService.get(url);
  }
}
