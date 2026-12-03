import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ActivateService {

  constructor(private _config: ConfigLoaderService
    , private _httpService: HttpService) { }

  activate(token: string): Observable<any> {
    let url = `${this._config.epmApiBaseUrl}/account/activate`;
    let data = {
      token: token
    };
    return this._httpService.post(url, data);
  }
}
