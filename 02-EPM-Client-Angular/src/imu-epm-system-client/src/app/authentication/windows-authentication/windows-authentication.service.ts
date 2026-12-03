import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IAuthenticate } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class WindowsAuthenticationService{

  constructor(private _configService: ConfigLoaderService
    , private _httpService: HttpService){}

    authorize(id:string):Observable<any>{
      let url = `${this._configService.winAuthEndpoint}/${id}`;
      return this._httpService.getWithCredentials(url);
    }

    authenticate(id: string, username: string):Observable<any>{
      let data =<IAuthenticate>{
        signInId : id,
        username: username
      };
      let url = `${this._configService.identityBaseUrl}/winauthenticate`;
      return this._httpService.post(url, data);
    }
}
