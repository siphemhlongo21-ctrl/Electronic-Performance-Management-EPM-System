import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IKeyPerformanceArea, IReview, IReviewFile, ReviewFileType, ReviewTypeEnum } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class FinalService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  assignModerator(review: IReview): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/plan/create`;
    return this._httpService.post(url, review);
  }

  sendForSignature(reviewId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/review/${reviewId}/${ReviewTypeEnum.FinalReview}/signature/employee`;
    return this._httpService.post(url, reviewId);
  }

  approveModeration(reviewId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/review/moderation/approval/manager`;
    var data = {
      "reviewId": reviewId
    };
    return this._httpService.post(url, data);
  }
  kpasInOrder(kpas: IKeyPerformanceArea[]): boolean {
    if (!kpas) return false;
    if (kpas.length < 2) return false;
    if (kpas.filter(k => k.weighting != null).map(k => { return k.weighting; }).reduce((a, b) => { return a + b }, 0) != 100) return false;
    for (let kpa of kpas) {
      if (!kpa.reviewIndicators
        || kpa.reviewIndicators.map(i => { return i.weighting }).reduce((a, b) => { return a + b; }, 0) != 100) return false;
      for (let kpi of kpa.reviewIndicators) {
        if (!kpi.finalScore) return false;
      }
    }
    return true;
  }
  allKpasScored(kpas: IKeyPerformanceArea[]): boolean {
    if (kpas == null || kpas.length == 0) return false;
    if (kpas.filter(k => k.reviewIndicators.every(i => i.finalScore == 0 || i.finalScore == null)).length != 0) return false;
    return true;
  }

  evidenceUploaded(files: IReviewFile[]):boolean{
    if(files == null || files.length == 0) return false;
    if(files.filter(f => f.reviewFileTypeId == ReviewFileType.Evidence).length == 0) return false;
    return true;
  }


}
