import { Injectable } from '@angular/core';
import { Observable, BehaviorSubject } from 'rxjs';
import { parseJwt, randomString } from '../../core/helpers/general.helper';
import { ConfigLoaderService } from 'src/app/services/config-loader-service';
import { HttpService } from 'src/app/services/http.service';
import { IAuthorization } from 'src/app/core/models/authorization';
import { constants, EpmUser } from 'src/app/models';

@Injectable({ providedIn: 'root' })
export class SigninService {
  constructor(private _httpService: HttpService
    , private _apiConfigService: ConfigLoaderService) {

  }

  authenticate(username: string, password: string, id: string): Observable<any> {
    const url = `${this._apiConfigService.signinUrl}`;
    let data = {
      username: username,
      password: password,
      signInId: id
    };

    return this._httpService.post(url, data);
  }

  requestAccessToken(): void {
    const redirectUri = location.origin + '/authentication/callback';
    const state = randomString(10);
    localStorage.setItem("state", state);
    const url = this._apiConfigService.authorizationEndpoint + `?client_id=${this._apiConfigService.clientId}&redirect_uri=${redirectUri}&response_type=${this._apiConfigService.responseType}&state=${state}`;
    window.location.href = url;
  }

  retrieveAccessToken(id: string): void {
    const redirectUri = location.origin + '/authentication/callback';
    const state = randomString(10);
    localStorage.setItem("state", state);
    const url = this._apiConfigService.authorizationEndpoint + `?client_id=${this._apiConfigService.clientId}&redirect_uri=${redirectUri}&response_type=${this._apiConfigService.responseType}&state=${state}&id=${id}`;
    window.location.href = url;
  }

  storeAccessToken(url: string) {
    let token = this.getParameterByName('access_token', url);
    let unprotectedToken = parseJwt(token);
    let auth = <IAuthorization>{
      token: token,
      expiration: unprotectedToken['exp']
    };
    localStorage.setItem(constants.authorization, JSON.stringify(auth));
    this.setUser();
  }

  getParameterByName(name, url) {
    name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
    var regex = new RegExp("[\\?&#]" + name + "=([^&#]*)"),
      results = regex.exec(url);
    return results == null ? "" :
      decodeURIComponent(results[1].replace(/\+/g, " "));
  }

  getSignedInUser(): Observable<EpmUser> {
    let url = `${this._apiConfigService.identityBaseUrl}/user`;
    return this._httpService.get(url);
  }

  private _userSource = new BehaviorSubject<EpmUser>(null);
  $user = this._userSource.asObservable();
  setUser(): void {
    this.getSignedInUser().subscribe((user: EpmUser) => {
      this._userSource.next(user);
    }
      , () => {
        this._userSource.next(null);
      });
  }

  getLoggeInServiceNumber(): string {
    let authString = localStorage.getItem(constants.authorization);
    if (!authString) return null;
    let auth = <IAuthorization>JSON.parse(authString)
    const token = parseJwt(auth.token);
    return token["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"];
  }
}
