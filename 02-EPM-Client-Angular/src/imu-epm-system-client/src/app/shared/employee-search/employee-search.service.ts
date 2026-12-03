import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IEmployee } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class EmployeeSearchService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

    searchByServiceNumber(serviceNumber: string): Observable<IEmployee> {
      let url = `${this._configService.epmApiBaseUrl}/employee/${serviceNumber}`;
      return this._httpService.get(url);
    }

    searchByFullName(firstName: string, surname: string): Observable<IEmployee[]> {
      let request = {
        firstName: firstName,
        surname: surname
      };
      let url = `${this._configService.epmApiBaseUrl}/employee/search`;
      return this._httpService.post(url, request);
    }
}
