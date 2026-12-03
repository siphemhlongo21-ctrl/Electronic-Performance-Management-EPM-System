import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IKeyPerformanceArea, IKeyPerformanceIndicator } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ReviewKpaService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  saveKpa(kpa: IKeyPerformanceArea): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/kpas`;
    return this._httpService.post(url, kpa);
  }

  getKeyPerfomanceAreas(reviewId: number): Observable<IKeyPerformanceArea[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/kpas`;
    return this._httpService.get(url);
  }

  deletePerformanceArea(keyPerformanceAreaId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/kpas/${keyPerformanceAreaId}`;
    return this._httpService.delete(url);
  }

  saveKpas(kpas: IKeyPerformanceArea[]):Observable<any>{
    let url = `${this._configService.epmApiBaseUrl}/review/performanceareas`;
    return this._httpService.post(url, kpas)
  }

  saveKpi(kpi: IKeyPerformanceIndicator): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/performanceindicators`;
    return this._httpService.post(url, kpi)
  }

  deletePerformanceIndicator(performanceIndicatorId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/performanceindicators/${performanceIndicatorId}`;
    return this._httpService.delete(url);
  }
}
