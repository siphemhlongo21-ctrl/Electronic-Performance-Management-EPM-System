import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IReviewObjective } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ReviewObjectivesService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getReviewObjective(reviewId: number):Observable<IReviewObjective>{
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/objectives`;
    return this._httpService.get(url);
  }

  saveObjectives(objective:IReviewObjective):Observable<any>{
    let url = `${this._configService.epmApiBaseUrl}/plan/objectives`;
    return this._httpService.post(url, objective);
  }
}
