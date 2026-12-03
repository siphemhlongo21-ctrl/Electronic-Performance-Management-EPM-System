import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IPagedResult } from '../core/models/paged-result';
import { EmployeeReview, Period } from '../models';
import { ConfigLoaderService } from '../services/config-loader-service';
import { HttpService } from '../services/http.service';
@Injectable()
export class DashboardService{

  constructor(private _httpService: HttpService
    , private _config: ConfigLoaderService){}

    getAllPeriods():Observable<Period[]> {
      let url = `${this._config.epmApiBaseUrl}/plan/periods`;
      return this._httpService.get(url);
    }

    getMyPlan(serviceNumber: string, reviewPeriodId: number):Observable<EmployeeReview>{
      let url =`${this._config.epmApiBaseUrl}/review/employeereview`;
      let data = {
        periodId: reviewPeriodId,
        serviceNumber: serviceNumber
      };
      return this._httpService.post(url, data);
    }

    getEmployeesWithPlans(serviceNumber: string, reviewPeriodId: number, start: number, numberOfRecords):Observable<IPagedResult>{
      let url = `${this._config.epmApiBaseUrl}/review/employeereviews`;
      let data = {
        periodId: reviewPeriodId,
        serviceNumber: serviceNumber,
        start: start,
        numberOfRecords: numberOfRecords
      };
      return this._httpService.post(url, data);
    }

    getEmployeesWithoutPlans(serviceNumber: string, reviewPeriodId: number, start: number, numberOfRecords):Observable<IPagedResult>{
      let url = `${this._config.epmApiBaseUrl}/employee/withoutplans`;
      let data = {
        periodId: reviewPeriodId,
        serviceNumber: serviceNumber,
        start: start,
        numberOfRecords: numberOfRecords
      };
      return this._httpService.post(url, data);
    }

    getEmployeesPendingModeration(serviceNumber: string, reviewPeriodId: number, start: number, numberOfRecords):Observable<IPagedResult>{
      let url = `${this._config.epmApiBaseUrl}/employee/pendingmoderation`;
      let data = {
        periodId: reviewPeriodId,
        serviceNumber: serviceNumber,
        start: start,
        numberOfRecords: numberOfRecords
      };
      return this._httpService.post(url, data);
    }

  getMyDelegators(serviceNumber: string) {
    let url = `${this._config.epmApiBaseUrl}/employee/delegators/${serviceNumber}`;
    return this._httpService.get(url);
  }
}
