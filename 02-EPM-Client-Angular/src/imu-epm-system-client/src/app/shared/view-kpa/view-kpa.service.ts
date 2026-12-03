import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { IKeyPerformanceArea } from "src/app/core/models";
import { ConfigLoaderService } from "src/app/services/config-loader-service";
import { HttpService } from "src/app/services/http.service";

@Injectable()
export class ViewKpaService{

  constructor(private _configService: ConfigLoaderService
    , private _httpService: HttpService){}

    getKeyPerformanceAreas(reviewId: number): Observable<IKeyPerformanceArea[]> {
      let url = `${this._configService.epmApiBaseUrl}/plan/${reviewId}/kpas`;
      return this._httpService.get(url);
    }

}
