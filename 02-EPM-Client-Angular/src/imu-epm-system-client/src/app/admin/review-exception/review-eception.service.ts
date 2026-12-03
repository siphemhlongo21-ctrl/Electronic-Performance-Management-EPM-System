import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IPeriod, IReview, IReviewException, IReviewExceptionType, IReviewExceptionView, IReviewObjective, IUserRoleRequest } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ReviewExceptionService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getReview(serviceNumber: string, selectedPeriodId: number): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/review/${serviceNumber}/${selectedPeriodId}`;
    return this._httpService.get(url);
  }

  getPeriods(): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/periods`;
    return this._httpService.get(url);
  }

  getExceptionTypes(): Observable<IReviewExceptionType[]> {
    let url = `${this._configService.epmApiBaseUrl}/administration/exceptiontypes`;
    return this._httpService.get(url);
  }

  getExceptions(start: number, numberOfRecords: number): Observable<IReviewExceptionView> {
    let url = `${this._configService.epmApiBaseUrl}/administration/exceptions?start=${start}&numberOfRecords=${numberOfRecords}`;
    return this._httpService.get(url);
  }

  deleteException(reviewException: IReviewException): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/administration/exceptions/delete`;
    return this._httpService.post(url, reviewException);
  }

  addException(reviewException: IReviewException): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/administration/exception`;
    return this._httpService.post(url, reviewException);
  }
}
