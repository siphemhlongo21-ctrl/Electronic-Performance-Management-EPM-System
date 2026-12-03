import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IPeriod, IReview, IReviewException, IReviewFile, IReviewObjective, ReviewStage } from '../../core/models';
import { ConfigLoaderService } from '../../services/config-loader-service';
import { HttpService } from '../../services/http.service';

@Injectable()
export class ViewPlanService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getPlan(serviceNumber: string, periodId: number, reviewStage: ReviewStage): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${serviceNumber}/${periodId}/${reviewStage}`;
    return this._httpService.get(url);
  }

  getReview(serviceNumber: string, selectedPeriodId: number): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/review/${serviceNumber}/${selectedPeriodId}`;
    return this._httpService.get(url);
  }

  getPrintLink(reviewId: number): string {
    return `${this._configService.epmApiBaseUrl}/review/${reviewId}/fullreport`;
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

  deleteFile(reviewFileId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/file/${reviewFileId}/delete`;
    return this._httpService.delete(url);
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

  getKeyPerformanceAreas(reviewId: number): Observable<IKeyPerformanceArea[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/kpas`;
    return this._httpService.get(url);
  }

  getAllEmployeeReviewPeriods(serviceNumber: string): Observable<IPeriod> {
    let url = `${this._configService.epmApiBaseUrl}/review/periods/${serviceNumber}`;
    return this._httpService.get(url);
  }

  getUploadedFiles(reviewId: number, start: number, numberOfRecords: number): Observable<IPagedResult> {
    let url = `${this._configService.epmApiBaseUrl}/review/${reviewId}/files?start=${start}&numberofrecords=${numberOfRecords}`;
    return this._httpService.get(url);
  }

  getDownloadLink(reviewFileId: number): string {
    return `${this._configService.epmApiBaseUrl}/file/${reviewFileId}`;
  }

  saveFile(file: IReviewFile): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/files`;
    return this._httpService.post(url, file);
  }
}
