import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IPeriod, IReview } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class TransferPlanService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getAllEmployeeReviewPeriods(serviceNumber: string): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/review/periods/${serviceNumber}`;
    return this._httpService.get(url);
  }

  transferPlanToManager(reviewId: number, newManagerServiceNumber: string): Observable<any> {
    let data = {
      reviewId: reviewId,
      managerServiceNumber: newManagerServiceNumber
    };
    let url = `${this._configService.epmApiBaseUrl}/plan/transfer/employee`;
    return this._httpService.post(url, data);
  }

  getReview(serviceNumber: string, periodId: number,): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/review/${serviceNumber}/${periodId}`;
    return this._httpService.get(url);
  }

  searchByServiceNumber(queriedServiceNumber: string) {
    let url = encodeURI(`${this._configService.epmApiBaseUrl}/employee/${queriedServiceNumber}`);
    return this._httpService.get(url);
  }

}
