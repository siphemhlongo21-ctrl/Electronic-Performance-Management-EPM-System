import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ILearningPlan } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ReviewLearningPlanService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getLearningPlans(reviewId:number):Observable<ILearningPlan[]>{
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/learningplans`;
    return this._httpService.get(url);
  }

  save(learningPlan: ILearningPlan): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/learningplans`;
    return this._httpService.post(url, learningPlan);
  }

  delete(learningPlanId:number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/learningplans/${learningPlanId}`;
    return this._httpService.delete(url);
  }
}
