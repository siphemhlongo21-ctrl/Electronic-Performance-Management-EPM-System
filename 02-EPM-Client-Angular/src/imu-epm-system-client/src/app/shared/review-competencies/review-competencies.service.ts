import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ICompetency } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ReviewCompetenciesService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getCompetencies(reviewId: number): Observable<ICompetency[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/competencies`;
    return this._httpService.get(url);
  }

  saveCompetency(competency: ICompetency): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/competencies`;
    return this._httpService.post(url, competency);
  }

  deleteCompetency(competencyId:number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/competencies/${competencyId}`;
    return this._httpService.delete(url);
  }
}
