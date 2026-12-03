import { Injectable } from '@angular/core';
import { HttpEvent, HttpInterceptor, HttpHandler, HttpRequest, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { IMessage, messageType } from 'src/app/shared/message/message';

@Injectable()
export class HttpErrorInterceptor implements HttpInterceptor {
  constructor() { }

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(request)
      .pipe(
        catchError((error: HttpErrorResponse) => {
          let message = <IMessage>{
            messageType: messageType.error,
            multiple: false,
            statusCode: error.status,
            message: error.message ? error.message : error.statusText
          };

          if (error.error instanceof ErrorEvent) {
           message.message = error.error.message;
          }
          else if (error.error instanceof ProgressEvent) {
            message.message = 'There are some difficulties connecting to the server. Please refresh browser and try again.';
          }
          else {
            switch (error.status) {
              case 400:
                if (error.error instanceof Array) {
                  message.multiple = true;
                  message.messages = error.error;
                } else {
                  message.message = error.error.message ? error.error.message : error.error;
                }
                break
              case 500:
                message.message = `Oops something went wrong on the server: ${error.error}`;
                break;
              default:
                message.message = error.statusText ? error.statusText : error.message;
                break;
            }
          }
          return throwError(message);
        })
      )
  }
}
