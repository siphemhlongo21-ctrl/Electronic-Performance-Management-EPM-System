import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IEmployee, IPeriod, IUserRoleRequest } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class AdministratorService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getAdministrators(): Observable<IEmployee[]> {
    let url = `${this._configService.epmApiBaseUrl}/account/administrators`;
    return this._httpService.get(url);
  }

  addUserToAdmin(request: IUserRoleRequest): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/account/administrator`;
    return this._httpService.post(url, request);
  }

  removeAdmin(request: IUserRoleRequest): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/account/administrator/remove`;
    return this._httpService.post(url, request);
  }
}
