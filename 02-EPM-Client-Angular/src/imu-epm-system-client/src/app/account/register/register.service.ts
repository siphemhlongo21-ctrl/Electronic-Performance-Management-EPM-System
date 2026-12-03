import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { EpmUser } from 'src/app/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class RegisterService {

  constructor(private _config: ConfigLoaderService
    , private _httpService: HttpService) { }

  register(serviceNumber: string, password: string, email: string): Observable<any> {
    let url = `${this._config.epmApiBaseUrl}/account/register`;
    let user = <EpmUser>{
      serviceNumber : serviceNumber,
      password : password,
      email : email
    };
    return this._httpService.post(url, user);
  }
}
