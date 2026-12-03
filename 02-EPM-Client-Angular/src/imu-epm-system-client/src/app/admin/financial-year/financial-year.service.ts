import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IPeriod } from 'src/app/core/models';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class FinancialYearService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }

  getFinancialYears(): Observable<IPeriod[]> {
    let url = `${this._configService.epmApiBaseUrl}/plan/periods`;
    return this._httpService.get(url);
  }

  saveFinancialYear(period: IPeriod): Observable<any> {
    let url = `${this._configService.epmApiBaseUrl}/administration/financialyear`;
    return this._httpService.post(url, period);
  }

}
