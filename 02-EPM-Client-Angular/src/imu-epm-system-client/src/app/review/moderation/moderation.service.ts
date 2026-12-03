import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ReviewTypeEnum } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ModerationService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  requestEvidence(reviewId: number, request: string): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/review/requestevidence`;
    let data = {
      reviewId: reviewId,
      request: request,
    };
    return this._httpService.post(url, data);
  }

  sendForSignature(reviewId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/review/${reviewId}/${ReviewTypeEnum.Moderation}/signature/employee`;
    return this._httpService.post(url, reviewId);
  }
}
