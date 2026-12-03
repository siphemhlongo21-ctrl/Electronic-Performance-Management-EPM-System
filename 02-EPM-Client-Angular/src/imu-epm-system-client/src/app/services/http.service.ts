import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpResponse } from '@angular/common/http';
import { map } from 'rxjs/operators';

@Injectable()
export class HttpService{

    constructor(private _httpClient?: HttpClient){}

    download(url: string){
        return this._httpClient.get(url, {  responseType: 'arraybuffer'})
    }
    post(url: string, body: any) {
        return this._httpClient.post<any>(url, body).pipe(map(response => response))
    }

    get(url: string) {
        return this._httpClient.get<any>(url).pipe(map(response => response));
    }

    getWithCredentials(url: string) {
      return this._httpClient.get<any>(url, { withCredentials: true }).pipe(map(response => response));
  }

    delete(url: string) {
        return this._httpClient.delete(url).pipe(map(response => response));
    }
}
