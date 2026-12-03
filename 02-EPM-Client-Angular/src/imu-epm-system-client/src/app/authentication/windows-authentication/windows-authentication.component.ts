import { Component, OnDestroy, OnInit, Output } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { IMessage } from 'src/app/core/models';
import { constants } from 'src/app/models/constants';
import { SigninService } from '../signin/signin.service';
import { WindowsAuthenticationService } from './windows-authentication.service';

@Component({
  templateUrl: './windows-authentication.component.html',
  providers: [WindowsAuthenticationService, SigninService]
})
export class WindowsAuthenticationComponent implements OnInit, OnDestroy {
  @Output() _message: IMessage = null;
  private _id: string = null;
  private _parameterSubscription: Subscription;
  constructor(private _route: ActivatedRoute
    , private _service: WindowsAuthenticationService
    , private _router: Router
    , private _signinService: SigninService) { }

  ngOnInit(): void {
    let overlayDiv = document.getElementById('overlayLoader');
    overlayDiv.classList.add('show');
    localStorage.removeItem(constants.authorization);
    this._parameterSubscription = this._route.queryParams
      .subscribe(queryParams => {
        if (queryParams['id'] && queryParams['id'] != typeof 'undefined') {
          this._id = queryParams['id'];
          if (this._id) this.authorize(this._id);
        }
      });
  }

  ngOnDestroy(): void {
    if (this._parameterSubscription) this._parameterSubscription.unsubscribe();
  }

  authorize(id: string): void {
    this._service.authorize(id).subscribe((username: string) => this.onAuthorized(username)
      , () => {
        let overlayDiv = document.getElementById('overlayLoader');
        overlayDiv.classList.remove('show');
        overlayDiv.classList.add('hide');
        this._router.navigate([`/account/signin`], { queryParams: { id: this._id } });
      });
  }

  onAuthorized(username: string): void {
    localStorage.setItem(constants.domainUser, 'true');
    this.authenticate(this._id, username);
  }

  authenticate(id: string, username: string): void {
    this._service.authenticate(id, username)
      .subscribe({
        next: this.onAuthenticated.bind(this),
        error: this.onAuthenticationError.bind(this)
      });
  }

  onAuthenticated(): void {
    this._signinService.retrieveAccessToken(this._id);
  }

  onAuthenticationError(error: IMessage): void {
    let overlayDiv = document.getElementById('overlayLoader');
    overlayDiv.classList.remove('show');
    overlayDiv.classList.add('hide');
    this._message = error;
  }
}
