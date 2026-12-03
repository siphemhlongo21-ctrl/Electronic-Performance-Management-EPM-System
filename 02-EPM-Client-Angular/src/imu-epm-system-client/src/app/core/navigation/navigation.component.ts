import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { constants, EpmUser } from '../../models';
import { IAuthorization } from '../models';
import { parseJwt } from '../helpers/general.helper';
import { SigninService } from '../../authentication/signin/signin.service';
import { NotificationService } from 'src/app/notification/notification.service';

@Component({
  selector: 'app-nav',
  templateUrl: 'navigation.component.html',
  styleUrls: ['layout.css']
})
export class NavigationComponent implements OnInit, OnDestroy {
  _loggedInUserServiceNumber: string;
  _loggedInEmployeeFullName: string;
  _isManager = false;
  _isDelegated = false;
  _isAdmin = false;
  _isDomainUser = true;
  _numberOfNotifications = 0;
  _notificationSubscription: Subscription;
  _userSubscription: Subscription;
  constructor(private router: Router
    , private _notificationService: NotificationService
    , private _signInService: SigninService) { }

  ngOnInit() {
    this._userSubscription = this._signInService.$user
      .subscribe((user: EpmUser) => {
        this.getTokenDetails();
        this.setDomainUser();
      });
    this._notificationSubscription = this._notificationService.$notifications
      .subscribe(count => this._numberOfNotifications = count);

    this.getTokenDetails();
    this.setDomainUser();
  }

  ngOnDestroy(): void {
    if (this._notificationSubscription) this._notificationSubscription.unsubscribe();
  }

  getTokenDetails(): void {
    this._loggedInEmployeeFullName = null;
    let authString = localStorage.getItem(constants.authorization);
    if (authString) {
      let auth = <IAuthorization>JSON.parse(authString)
      const token = parseJwt(auth.token);
      let firstName = token["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname"];
      let lastName = token["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname"];
      this._loggedInUserServiceNumber = token["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"];
      this._notificationService.getNumberOfNotifications(this._loggedInUserServiceNumber);
      this._loggedInEmployeeFullName = `${firstName} ${lastName}`;
      let roles = token["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
      if (!Array.isArray(roles)) {
        roles = [roles]
      }
      this.setRoles(roles);
    }
  }

  setDomainUser(): void {
    let domainUser = localStorage.getItem(constants.domainUser);
    this._isDomainUser = domainUser === 'true';
  }

  setRoles(roles: string[]): void {
    this._isAdmin = roles.filter(r => r == constants.adminRole).length ? true : false
    this._isManager = roles.filter(r => r == constants.managerRole).length ? true : false
    this._isDelegated = roles.filter(r => r == constants.delegateRole).length ? true : false
  }

  clearUserInfo() {
    this._loggedInUserServiceNumber = null;
    this._loggedInEmployeeFullName = null;
    this._isAdmin = false;
    this._isManager = false;
    this._isDelegated = false;
  }

  signOut() {
    localStorage.removeItem(constants.authorization);
    localStorage.removeItem(constants.domainUser);
    this.clearUserInfo();
    this.router.navigate(['/signout']);
  }

  signIn() {
    this.router.navigate(['/authentication']);
  }
}
