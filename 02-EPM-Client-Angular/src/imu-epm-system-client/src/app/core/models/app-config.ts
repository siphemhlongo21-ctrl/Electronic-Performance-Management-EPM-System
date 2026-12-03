export interface IAppConfig{
  epmApiBaseUrl: string;
  identityBaseUrl: string,
  signinUrl: string;
  authorizationEndpoint: string;
  tokenEndpoint: string;
  rolesEndpoint: string;
  clientId: string;
  clientSecret: string;
  responseType: string;
  applicationName: string;
  winAuthEndpoint: string;
}
