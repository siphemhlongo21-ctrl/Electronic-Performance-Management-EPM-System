import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IEmployee, IPeriod, IReview, ReviewDelegationType } from '../../core/models';
import { ConfigLoaderService } from '../../services/config-loader-service';
import { HttpService } from '../../services/http.service';

@Injectable()
export class CopyPlanService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }


  getAllEmployeesWithReviewsForFinancialYear(managerServiceNumber: string, periodId: number): Observable<IEmployee[]> {
    let url = `${this._configService.epmApiBaseUrl}/employee/reviewemployees/${managerServiceNumber}/period/${periodId}`;
    return this._httpService.get(url);
  }

  getEmployee(serviceNumber: string): Observable<IEmployee> {
    let url = `${this._configService.epmApiBaseUrl}/employee/${serviceNumber}`;
    return this._httpService.get(url);
  }

  getMyDelegators(serviceNumber: string, reviewDelegationType: ReviewDelegationType): Observable<IEmployee[]> {
    let url = `${this._configService.epmApiBaseUrl}/employee/delegators/${serviceNumber}/${reviewDelegationType}`;
    return this._httpService.get(url);
  }

  getAllEmployeeReviewPeriods(serviceNumber: string): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/review/periods/${serviceNumber}`;
    return this._httpService.get(url);
  }
  copyPlan(reviewId: number, serviceNumber: string, reviewPeriodId: number, managerServiceNumber: string): Observable<any> {
    let data = {
      reviewId: reviewId,
      serviceNumber: serviceNumber,
      reviewPeriodId: reviewPeriodId,
      managerServiceNumber: managerServiceNumber
    };
    let url = `${this._configService.epmApiBaseUrl}/plan/copy`;
    return this._httpService.post(url, data);
  }

  getActivePeriods(): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/activeperiods`;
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

  getReview(serviceNumber: string, selectedPeriodId: number): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/review/${serviceNumber}/${selectedPeriodId}`;
    return this._httpService.get(url);
  }
}
