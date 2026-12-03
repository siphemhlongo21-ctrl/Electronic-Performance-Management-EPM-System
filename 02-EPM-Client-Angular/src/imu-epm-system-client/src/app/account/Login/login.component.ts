import { Component, OnDestroy, OnInit, Output } from '@angular/core';
import { FormGroup, FormBuilder, FormControl, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { SigninService } from 'src/app/authentication/signin/signin.service';
import { Subscription } from 'rxjs';
import { IMessage } from 'src/app/core/models';
import { constants } from 'src/app/models';

@Component({
  selector: "app-login",
  templateUrl: "login.component.html",
  styleUrls: ['login.component.css']
})

export class LoginComponent implements OnInit, OnDestroy {
  @Output() _message: IMessage = null;
  loginForm: FormGroup;
  _loading = false;
  private _id: string = null;
  private _parameterSubscription: Subscription;
  constructor(private formBuilder: FormBuilder,
    private _router: Router,
    private route: ActivatedRoute,
    private _signInService: SigninService) {

  }

  ngOnInit() {
    this.loginForm = this.formBuilder.group({
      serviceNumber: new FormControl(null, Validators.required),
      password: new FormControl(null, Validators.required)
    });

    this._parameterSubscription = this.route.queryParams
      .subscribe(queryParams => {
        if (queryParams['id'] && queryParams['id'] != typeof 'undefined') {
          this._id = queryParams['id'];
        } else {
          this._router.navigate(['/authentication']);
        }
      });
  }

  ngOnDestroy(): void {
    if (this._parameterSubscription) this._parameterSubscription.unsubscribe();
  }

  get f() { return this.loginForm.controls; }

  signIn() {
    this._loading = true;
    this._signInService.authenticate(this.f.serviceNumber.value, this.f.password.value, this._id)
      .subscribe(() => {
        localStorage.setItem(constants.domainUser, 'false');
        this._signInService.retrieveAccessToken(this._id);
      }
        , (error: IMessage) => {
          this._message = error;
          this._loading = false;
          if (error.message) {
            var expired = error.message.indexOf('expired') !== -1;
            if (expired === true) this._router.navigate(['/account/expiredpassword']);
          }
        });
  }
}
