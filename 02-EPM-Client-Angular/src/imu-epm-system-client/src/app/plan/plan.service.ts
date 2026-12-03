import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IEmployee, IReview, IReviewDelegation, IReviewException, ReviewDelegationType, ReviewStage } from '../core/models';
import { ConfigLoaderService } from '../services/config-loader-service';
import { HttpService } from '../services/http.service';

@Injectable()
export class PlanService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getPlan(serviceNumber: string, periodId: number, reviewStage: ReviewStage): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${serviceNumber}/${periodId}/${reviewStage}`;
    return this._httpService.get(url);
  }

  getPlanManager(managerServiceNumber: string): Observable<IEmployee> {
    let url = `${this._configService.epmApiBaseUrl}/employee/${managerServiceNumber}`;
    return this._httpService.get(url);
  }

  createPlan(review: IReview): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/create`;
    return this._httpService.post(url, review);
  }

  getManagerExceptions(managerServiceNumber: string, periodId: number): Observable<IReviewException[]> {
    let url = `${this._configService.epmApiBaseUrl}/review/exceptions/${managerServiceNumber}/${periodId}`;
    return this._httpService.get(url);
  }

  getPrintPlanUrl(reviewId: number): string {
    return `${this._configService.epmApiBaseUrl}/review/${reviewId}/fullreport`;
  }

  sendPlanForApproval(reviewId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/approval/employee`;
    return this._httpService.post(url, reviewId);
  }
  getDelegatee(managerServiceNumber: string, reviewPeriodId: number, reviewDelegationTypeId: ReviewDelegationType): Observable<IReviewDelegation> {
    let url = `${this._configService.epmApiBaseUrl}/employee/delegatee/${managerServiceNumber}/${reviewPeriodId}/${reviewDelegationTypeId}`;
    return this._httpService.get(url);
  }
}
