import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IEmployee, IPeriod } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class TransferPlanService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getActivePeriods(): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/activeperiods`;
    return this._httpService.get(url);
  }

  getAllEmployees(managerServiceNumber: string): Observable<IEmployee[]> {
    let url = `${this._configService.epmApiBaseUrl}/employee/directreports/${managerServiceNumber}`;
    return this._httpService.get(url);
  }

  transferPlan(reviewId: number, serviceNumbers: string[], reviewPeriodId: number, managerServiceNumber: string): Observable<any> {
    let data = {
      reviewId: reviewId,
      serviceNumbers: serviceNumbers,
      reviewPeriodId: reviewPeriodId,
      managerServiceNumber: managerServiceNumber
    };
    let url = `${this._configService.epmApiBaseUrl}/plan/transfer`;
    return this._httpService.post(url, data);
  }
}
