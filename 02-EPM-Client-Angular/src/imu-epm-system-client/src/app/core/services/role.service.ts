import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { IAuthorization } from '../models';
import { parseJwt } from '../helpers/general.helper';
import { constants } from 'src/app/models';


@Injectable({ providedIn: 'root' })
export class RolesService {

  constructor() { }

  getRoles(): Observable<string[]> {
    let authString = localStorage.getItem(constants.authorization);
    if (authString) {
      let auth = <IAuthorization>JSON.parse(authString)
      const token = parseJwt(auth.token);
      let roles = token["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
      if (!Array.isArray(roles)) {
        roles = [roles]
      }
      return of(roles)
    }
    return of([]);
  }

 get isManager(): boolean {
    let authString = localStorage.getItem(constants.authorization);
    if (!authString) return false;
    let auth = <IAuthorization>JSON.parse(authString)
    const token = parseJwt(auth.token);
    let roles = token["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
    if (!Array.isArray(roles)) {
      roles = [roles]
    }
    return roles.filter(r => r == constants.managerRole).length > 0;
  }

  get isDelegated(): boolean {
    let authString = localStorage.getItem(constants.authorization);
    if (!authString) return false;
    let auth = <IAuthorization>JSON.parse(authString)
    const token = parseJwt(auth.token);
    let roles = token["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
    if (!Array.isArray(roles)) {
      roles = [roles]
    }
    return roles.filter(r => r == constants.delegateRole).length > 0;
  }
}
