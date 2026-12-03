import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { IReviewObjective } from "src/app/core/models";
import { ConfigLoaderService } from "src/app/services/config-loader-service";
import { HttpService } from "src/app/services/http.service";

@Injectable()
export class ViewObjectivesService{

  constructor(private _configService: ConfigLoaderService
    , private _httpService: HttpService){}

  getReviewObjectives(reviewId: number): Observable<IReviewObjective> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/objectives`;
    return this._httpService.get(url);
  }
}
