import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IEmployee, IPeriod, IReview, IReviewException, ReviewDelegationType, ReviewStage, ReviewTypeEnum } from '../../core/models';
import { ConfigLoaderService } from '../../services/config-loader-service';
import { HttpService } from '../../services/http.service';

@Injectable()
export class EmployeeSelectorService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getMyDelegators(serviceNumber: string, reviewDelegationType: ReviewDelegationType): Observable<IEmployee[]> {
    let url = `${this._configService.epmApiBaseUrl}/employee/delegators/${serviceNumber}/${reviewDelegationType}`;
    return this._httpService.get(url);
  }

  getAllMySubordinates(managerServiceNumber: string): Observable<IEmployee[]> {
    let url = `${this._configService.epmApiBaseUrl}/employee/directreports/${managerServiceNumber}`;
    return this._httpService.get(url);
  }

  getEmployee(serviceNumber: string): Observable<IEmployee> {
    let url = `${this._configService.epmApiBaseUrl}/employee/${serviceNumber}`;
    return this._httpService.get(url);
  }

  getAllEmployees(managerServiceNumber: string): Observable<IEmployee[]> {
    let url = `${this._configService.epmApiBaseUrl}/employee/directreports/${managerServiceNumber}`;
    return this._httpService.get(url);
  }

  getReviewEmployees(serviceNumber: string, reviewType: ReviewTypeEnum, periodId: number): Observable<IEmployee[]> {
    let url = `${this._configService.epmApiBaseUrl}/employee/reviewemployees/${serviceNumber}/${reviewType}/${periodId}`;
    return this._httpService.get(url);
  }

  getActivePeriods(): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/activeperiods`;
    return this._httpService.get(url);
  }

  getAllPeriods(): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/periods`;
    return this._httpService.get(url);
  }

  getManagerExceptions(managerServiceNumber: string, periodId: number): Observable<IReviewException[]> {
    let url = `${this._configService.epmApiBaseUrl}/review/exceptions/${managerServiceNumber}/${periodId}`;
    return this._httpService.get(url);
  }

  getPlan(serviceNumber: string, periodId: number, reviewStage: ReviewStage): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${serviceNumber}/${periodId}/${reviewStage}`;
    return this._httpService.get(url);
  }

  searchByServiceNumber(serviceNumber: string): Observable<IEmployee> {
    let url = `${this._configService.epmApiBaseUrl}/employee/${serviceNumber}`;
    return this._httpService.get(url);
  }

  searchByFullName(firstName: string, surname: string): Observable<IEmployee[]> {
    let request = {
      firstName: firstName,
      surname: surname
    };
    let url = `${this._configService.epmApiBaseUrl}/employee/search`;
    return this._httpService.post(url, request);
  }
}
