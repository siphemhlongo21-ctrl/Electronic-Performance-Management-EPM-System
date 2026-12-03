import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, INotification, IPeriod, IReview, IReviewObjective, IUserRoleRequest } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  private numberOfNotificationsSource = new BehaviorSubject(0);
  $notifications = this.numberOfNotificationsSource.asObservable();

  getNumberOfNotifications(serviceNumber: string): void {
    let url = `${this._configService.epmApiBaseUrl}/notifications/newcommernotifications/${serviceNumber}?start=${0}&numberofrecords=${10}`;
    this._httpService.get(url).subscribe((result: IPagedResult) => {
      this.numberOfNotificationsSource.next(result.totalResults);
    }, () => { this.numberOfNotificationsSource.next(0); });
  }

  forwardNotification(notification: INotification): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/notifications/newcommernotifications`;
    return this._httpService.post(url, notification);
  }

  getNotifications(serviceNumber: string, start: number, numberOfRecords: number): Observable<IPagedResult> {
    let url = `${this._configService.epmApiBaseUrl}/notifications/newcommernotifications/${serviceNumber}?start=${start}&numberofrecords=${numberOfRecords}`;
    return this._httpService.get(url);
  }

  deleteNewComerNotification(newCommerNotificationId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/notifications/newcommernotifications/${newCommerNotificationId}`;
    return this._httpService.delete(url);
  }
}
