import { Injectable } from '@angular/core';
import { HttpRequest, HttpHandler, HttpEvent, HttpInterceptor } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IAuthorization } from '../models';
import { constants } from 'src/app/models';
@Injectable()

export class TokenInterceptor implements HttpInterceptor {
  constructor() { }

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    let authString = localStorage.getItem(constants.authorization);
    if (authString) {
      let auth = <IAuthorization>JSON.parse(authString)
      request = request.clone({
        setHeaders: {
          Authorization: `Bearer ${auth.token}`
        }
      });
    }

    return next.handle(request);
  }
}
