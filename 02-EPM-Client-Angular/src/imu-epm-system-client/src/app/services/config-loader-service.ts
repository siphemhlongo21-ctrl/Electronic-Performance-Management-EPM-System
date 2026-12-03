import { Injectable } from '@angular/core';
import { HttpClient, HttpBackend } from '@angular/common/http';
import { IAppConfig } from '../core/models/app-config';

@Injectable({ providedIn: 'root' })
export class ConfigLoaderService {

  private _httpClient: HttpClient;
  private configs: IAppConfig;

  constructor(handler: HttpBackend) {
    this._httpClient = new HttpClient(handler);
  }

  get epmApiBaseUrl(): string { return this.configs.epmApiBaseUrl; }
  get identityBaseUrl(): string { return this.configs.identityBaseUrl; }
  get signinUrl(): string { return this.configs.signinUrl; }
  get authorizationEndpoint(): string { return this.configs.authorizationEndpoint; }
  get tokenEndpoint(): string { return this.configs.tokenEndpoint; }
  get rolesEndpoint(): string { return this.configs.rolesEndpoint; }
  get clientId(): string { return this.configs.clientId; }
  get clientSecret(): string { return this.configs.clientSecret; }
  get responseType(): string { return this.configs.responseType; }
  get applicationName(): string { return this.configs.applicationName; }
  get winAuthEndpoint(): string { return this.configs.winAuthEndpoint; }
  public async loadConfigs(): Promise<any> {
    return this._httpClient.get('assets/appConfigs.json').pipe(settings => settings)
      .toPromise()
      .then(settings => {
        this.configs = settings as IAppConfig;
      });
  }
}
