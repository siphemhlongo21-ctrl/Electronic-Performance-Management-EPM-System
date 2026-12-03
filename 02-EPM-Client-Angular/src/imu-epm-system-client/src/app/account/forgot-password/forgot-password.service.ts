import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IForgotPasswordRequest } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ForgotPasswordService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  recoverPassword(email: string, serviceNumber: string): Observable<any> {
    let request = <IForgotPasswordRequest>{
      email: email,
      serviceNumber: serviceNumber
    };
    let url = `${this._configService.epmApiBaseUrl}/account/forgotpassword`;
    return this._httpService.post(url, request);
  }
}
