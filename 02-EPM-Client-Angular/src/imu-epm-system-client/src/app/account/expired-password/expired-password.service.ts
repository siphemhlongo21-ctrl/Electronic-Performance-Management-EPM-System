import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ChangePasswordRequest } from 'src/app/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ExpiredPasswordService {

  constructor(private _config: ConfigLoaderService
    , private _httpService: HttpService) { }

    changePassword(serviceNumber: string, oldPassword: string, newPassword: string): Observable<any> {
    let url = `${this._config.epmApiBaseUrl}/account/changepassword`;
    let data = new ChangePasswordRequest(serviceNumber, oldPassword, newPassword);
    return this._httpService.post(url, data);
  }
}
