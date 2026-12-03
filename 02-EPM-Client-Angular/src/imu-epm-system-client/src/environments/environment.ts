// This file can be replaced during build by using the `fileReplacements` array.
// `ng build --prod` replaces `environment.ts` with `environment.prod.ts`.
// The list of file replacements can be found in `angular.json`.

export const environment = {
  production: false,
  epmApiBaseUrl: 'http://localhost:8234/api',
  identityBaseUrl: 'http://localhost:8234/connect',
  signinUrl: 'http://localhost:8234/connect/authenticate',
  authorizationEndpoint: 'http://localhost:8234/connect/authorize',
  tokenEndpoint: 'http://localhost:8234/connect/token',
  rolesEndpoint: 'http://localhost:8234/connect/roles',
  winAuthEndpoint: 'http://localhost:92/accounts/authorize',
  clientId: '4F504BC3-10F9-4145-9BFE-E0E6C2BE0DA8',
  clientSecret: 'L6QkaOsRSFs/LCmm75YCi8B/8D2vNtcgRRDBmGfC7KWwbERK355O962MOroFELZFogYJrlaEYYUEzZ2gYwDg+A==',
  responseType: 'token',
  applicationName: 'EPM'
};

/*
 * For easier debugging in development mode, you can import the following file
 * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
 *
 * This import should be commented out in production mode because it will have a negative impact
 * on performance if an error is thrown.
 */
// import 'zone.js/dist/zone-error';  // Included with Angular CLI.
