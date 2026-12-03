import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IPlanApprovalFile, IReview } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ReviewApprovalUploadService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getUploadedFile(reviewId: number, planApprovalStageId: number): Observable<IPlanApprovalFile> {
    let url = `${this._configService.epmApiBaseUrl}/file/approval/${reviewId}/stage/${planApprovalStageId}`;
    return this._httpService.get(url);
  }

  downloadFile(reviewId: number, planApprovalStageId: number): Observable<ArrayBuffer> {
    let url = `${this._configService.epmApiBaseUrl}/file/approval/${reviewId}/stage/${planApprovalStageId}/download`;
    return this._httpService.download(url);
  }

  uploadFile(file: IPlanApprovalFile): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/file/approval`;
    return this._httpService.post(url, file);
  }

  replaceFile(file: IPlanApprovalFile): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/file/approval/Replacement`;
    return this._httpService.post(url, file);
  }

  getCurrentPlan(serviceNumber: string, periodId: number): Observable<IReview> {
    let url = `${this._configService.epmApiBaseUrl}/plan/${serviceNumber}/${periodId}`;
    return this._httpService.get(url);
  }
}
