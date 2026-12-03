import { Injectable } from '@angular/core';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';

@Injectable()
export class ReviewKpiService {

  constructor(private _httpService: HttpService
    , private _configService: ConfigLoaderService) { }
}
