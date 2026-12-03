import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IEmployee, IKeyPerformanceArea, IPeriod, IReview, IReviewException, ReviewStage } from '../core/models';
import { ConfigLoaderService } from '../services/config-loader-service';
import { HttpService } from '../services/http.service';

@Injectable()
export class ReviewService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getPlan(serviceNumber: string, periodId: number, reviewStage: ReviewStage): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${serviceNumber}/${periodId}/${reviewStage}`;
    return this._httpService.get(url);
  }

  getReview(reviewId: number): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}`;
    return this._httpService.get(url);
  }

  getPeriod(periodId: number): Observable<IPeriod> {
    let url = `${this._configService.epmApiBaseUrl}/plan/period/${periodId}`;
    return this._httpService.get(url);
  }

  getManagerExceptions(managerServiceNumber: string, periodId: number): Observable<IReviewException[]> {
    let url = `${this._configService.epmApiBaseUrl}/review/exceptions/${managerServiceNumber}/${periodId}`;
    return this._httpService.get(url);
  }

  sendPlanForApproval(reviewId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/approval/employee`;
    return this._httpService.post(url, reviewId);
  }

  getEmployee(serviceNumber: string): Observable<IEmployee> {
    let url = `${this._configService.epmApiBaseUrl}/employee/${serviceNumber}`;
    return this._httpService.get(url);
  }

  getPrintPlanUrl(reviewId: number): string {
    return `${this._configService.epmApiBaseUrl}/review/${reviewId}/fullreport`;
  }

  kpasInOrder(kpas: IKeyPerformanceArea[]): boolean {
    if (!kpas) return false;
    if (kpas.length < 2) return false;
    if (kpas.filter(k => k.weighting != null).map(k => { return k.weighting; }).reduce((a, b) => { return a + b }, 0) != 100) return false;
    for (let kpa of kpas) {
      if (!kpa.reviewIndicators
        || kpa.reviewIndicators.map(i => { return i.weighting }).reduce((a, b) => { return a + b; }, 0) != 100) return false;
    }
    return true;
  }

  coachingReportRequired(taskGrade: string): boolean {
    if (!taskGrade) return false;
    let taskGrades = ['T13', 'T14', 'T15', 'T16', 'T17', 'T18'];
    taskGrade = taskGrade.toUpperCase();
    if (taskGrades.filter(g => g === taskGrade).length > 0) return true;
    return false;
  }
}
