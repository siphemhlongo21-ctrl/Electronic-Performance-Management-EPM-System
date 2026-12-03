import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IPeriod, IPlanCompleteResult, IReview, IReviewApproval, IReviewObjective, IUserRoleRequest, ReviewTypeEnum } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ReviewApprovalService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getReview(reviewId: number): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}`;
    return this._httpService.get(url);
  }

  getReviewObjectives(reviewId: number): Observable<IReviewObjective> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/objectives`;
    return this._httpService.get(url);
  }

  getCompetencies(reviewId: number): Observable<ICompetency[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/competencies`;
    return this._httpService.get(url);
  }

  getLearningPlans(reviewId: number): Observable<ILearningPlan[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/learningplans`;
    return this._httpService.get(url);
  }

  getAllEmployeeReviewPeriods(serviceNumber: string): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/review/periods/${serviceNumber}`;
    return this._httpService.get(url);
  }

  getManager(serviceNumber: string): Observable<IEmployee> {
    let url = `${this._configService.epmApiBaseUrl}/employee/${serviceNumber}`;
    return this._httpService.get(url);
  }

  getUploadedFiles(reviewId: number, start: number, numberOfRecords: number): Observable<IPagedResult> {
    let url = `${this._configService.epmApiBaseUrl}/review/${reviewId}/files?start=${start}&numberofrecords=${numberOfRecords}`;
    return this._httpService.get(url);
  }

  getKeyPerformanceAreas(reviewId: number): Observable<IKeyPerformanceArea[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/kpas`;
    return this._httpService.get(url);
  }

  rejectPlan(rejection: IReviewApproval): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/review/reject/employee`;
    return this._httpService.post(url, rejection);
  }

  approvePlan(approval: any): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/review/sign/employee`;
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
}
