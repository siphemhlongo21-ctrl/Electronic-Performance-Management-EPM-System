import { Injectable } from '@angular/core';
import { HttpRequest, HttpHandler, HttpEvent, HttpInterceptor } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IAuthorization } from '../models';
import { constants } from 'src/app/models';
import { Router } from '@angular/router';
@Injectable()

export class TokenExpiryInterceptor implements HttpInterceptor {
  constructor(private _router: Router) { }

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    let authString = localStorage.getItem(constants.authorization);
    if (authString) {
      let auth = <IAuthorization>JSON.parse(authString)
      let expiry = new Date(0) ;
      expiry.setUTCSeconds(auth.expiration);
      let now = new Date();
      if (expiry.getUTCSeconds() > now.getUTCSeconds()) {
        localStorage.removeItem(constants.authorization);
        this._router.navigate['/authentication'];
      }
    }
    return next.handle(request);
  }
}
