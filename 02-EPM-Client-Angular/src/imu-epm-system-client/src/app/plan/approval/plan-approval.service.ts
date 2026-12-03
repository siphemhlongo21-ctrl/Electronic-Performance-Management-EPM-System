import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IPlanCompleteResult, IReview, IReviewApproval, IReviewObjective, ReviewTypeEnum } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class PlanApprovalService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getPlan(reviewId: number): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}`;
    return this._httpService.get(url);
  }

  getReviewObjective(reviewId: number): Observable<IReviewObjective> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/objectives`;
    return this._httpService.get(url);
  }

  getLearningPlans(reviewId: number): Observable<ILearningPlan[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/learningplans`;
    return this._httpService.get(url);
  }

  getCompetencies(reviewId: number): Observable<ICompetency[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/competencies`;
    return this._httpService.get(url);
  }

  getKeyPerfomanceAreas(reviewId: number): Observable<IKeyPerformanceArea[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/kpas`;
    return this._httpService.get(url);
  }

  approvePlan(reviewId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/approve`;
    let approval = <IReviewApproval>{
      reviewId: reviewId,
    };
    return this._httpService.post(url, approval);
  }

  completeReview(reviewId: number, reviewType: ReviewTypeEnum): Observable<IPlanCompleteResult> {
    let url = `${this._configService.epmApiBaseUrl}/review/${reviewId}/type/${reviewType}/approveable`;
    return this._httpService.get(url);
  }

  getDownloadLink(reviewFileId: number): string {
    return `${this._configService.epmApiBaseUrl}/file/${reviewFileId}`;
  }

  getPrintLink(reviewId: number): string {
    return `${this._configService.epmApiBaseUrl}/review/${reviewId}/fullreport`;
  }

  getEmployee(serviceNumber: string): Observable<IEmployee> {
    let url = `${this._configService.epmApiBaseUrl}/employee/${serviceNumber}`;
    return this._httpService.get(url);
  }

  rejectPlan(rejection: IReviewApproval): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/reject`;
    return this._httpService.post(url, rejection);
  }
}
