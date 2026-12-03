import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ReviewTypeEnum } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class MidtermService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  sendPlanForApproval(reviewId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/review/${reviewId}/${ReviewTypeEnum.MidtermReview}/signature/employee`;
    return this._httpService.post(url, reviewId);
  }
}
