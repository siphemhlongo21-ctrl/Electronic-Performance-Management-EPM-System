import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IPeriod, IReview, IReviewDelegation, IReviewException, IReviewExceptionType, IReviewExceptionView, IReviewObjective, IUserRoleRequest } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class DelegationService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getActivePeriods(): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/activeperiods`;
    return this._httpService.get(url);
  }

  removeDelegate(delegateeServiceNumber: string): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/employee/delegation/${delegateeServiceNumber}/delete`;
    return this._httpService.delete(url);
  }

  getDelegations(serviceNumber: string): Observable<IReviewDelegation[]> {
    let url = `${this._configService.epmApiBaseUrl}/employee/delegatee/${serviceNumber}`;
    return this._httpService.get(url);
  }

  getDelegatedEmployee(serviceNumber: string): Observable<IEmployee> {
    let url = `${this._configService.epmApiBaseUrl}/employee/${serviceNumber}`;
    return this._httpService.get(url);
  }

  delegateEmployee(delegation: any): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/employee/delegate`;
    return this._httpService.post(url, delegation);
  }
}
