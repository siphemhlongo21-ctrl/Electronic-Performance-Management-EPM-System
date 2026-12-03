import { Injectable } from '@angular/core';
import { Router, CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { RolesService } from '../services/role.service';
import { map, catchError } from 'rxjs/operators';
import { of } from 'rxjs';
import { constants } from 'src/app/models';


@Injectable({ providedIn: 'root' })
export class ManagerDelegateGuard implements CanActivate {

  constructor(private router: Router
    , private _roleService: RolesService) { }

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot) {
    return this._roleService.getRoles().pipe(
      map(roles => {
        let multipleRoles = roles.filter(role => role === constants.managerRole || role === constants.delegateRole);
        if (multipleRoles && multipleRoles.length) return true;
        this.router.navigate(['/notauthorized']);
        return false
      }),
      catchError((err) => {
        this.router.navigate(['/notauthorized']);
        return of(false)
      })
    );
  }
}
