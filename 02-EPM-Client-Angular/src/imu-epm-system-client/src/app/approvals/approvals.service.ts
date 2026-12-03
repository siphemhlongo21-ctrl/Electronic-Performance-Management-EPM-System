import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';
import { IPeriod, IReview } from '../core/models';

@Injectable()
export class ApprovalService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getActivePeriods(): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/activeperiods`;
    return this._httpService.get(url);
  }

  getMyCurrentReview(serviceNumber: string, reviewPeriodId: number): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${serviceNumber}/${reviewPeriodId}`;
    return this._httpService.get(url);
  }
}
