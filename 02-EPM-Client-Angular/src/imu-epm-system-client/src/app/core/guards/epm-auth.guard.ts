import { Injectable } from '@angular/core';
import { Router, CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot} from '@angular/router';
import { constants } from 'src/app/models';



@Injectable({ providedIn: 'root' })
export class EpmAuthGuard implements CanActivate{
    constructor(private router: Router){ }

    canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot){
        const userToken = localStorage.getItem(constants.authorization);
        if(userToken){
            return true;
        }
        this.router.navigate(['/authentication'], { queryParams: { returnUrl: state.url}});
        return false;
    }
}
