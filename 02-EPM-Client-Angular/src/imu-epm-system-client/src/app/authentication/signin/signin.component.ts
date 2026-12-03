import { Component, OnDestroy, OnInit, Output } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import {  IMessage } from 'src/app/core/models';
import { constants } from 'src/app/models';
import { SigninService } from './signin.service';

@Component({
  selector: 'app-signin',
  templateUrl: './signin.component.html',
  styleUrls: ['./signin.component.css'],
  providers: [ SigninService]
})
export class SigninComponent implements OnInit, OnDestroy {
  @Output() _message: IMessage = null;
  _id: string;
  _signInForm: FormGroup;
  _parameterSubscription: Subscription;
  _signingIn = false;
  constructor(private route: ActivatedRoute
    , private formBuilder: FormBuilder
    , private signinService: SigninService
    , private _router: Router ) { }

  ngOnInit() {
    localStorage.removeItem(constants.authorization);
    this._parameterSubscription = this.route.queryParams
      .subscribe(queryParams => {
        if (queryParams['id']) {
          this._id = queryParams['id'];
        }
      });

    this._signInForm = this.formBuilder.group({
      serviceNumber: new FormControl(null, [Validators.required]),
      password: new FormControl(null, [Validators.required])
    });

  }
  ngOnDestroy(): void {
    if (this._parameterSubscription) this._parameterSubscription.unsubscribe();
  }

  get f() { return this._signInForm.controls; }

  signIn() {
    this._signingIn = true;
    this.signinService.authenticate(this.f.serviceNumber.value, this.f.password.value, this._id)
      .subscribe(() => {
        localStorage.setItem(constants.domainUser, 'false');
        this.signinService.retrieveAccessToken(this._id);
      }, (error: IMessage) =>{
         this._message =  error;
         this._signingIn = false;
         if(error.message){
           var expired = error.message.indexOf('expired') !== -1 ;
           if(expired === true)this._router.navigate(['/account/expiredpassword']);
         }
       });
  }
}
