import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IReviewFile } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class UploadService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  downloadFile(reviewFileId: number): Observable<ArrayBuffer> {
    let url = `${this._configService.epmApiBaseUrl}/file/${reviewFileId}`;
    return this._httpService.download(url);
  }

  deleteFile(reviewFileId: number): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/file/${reviewFileId}/delete`;
    return this._httpService.delete(url);
  }

  getUploadedFiles(reviewId: number, start: number, numberOfRecords: number): Observable<IPagedResult> {
    let url = `${this._configService.epmApiBaseUrl}/review/${reviewId}/files?start=${start}&numberofrecords=${numberOfRecords}`;
    return this._httpService.get(url);
  }

  uploadFile(reviewFile: IReviewFile): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/files`;
    return this._httpService.post(url, reviewFile);
  }
}
