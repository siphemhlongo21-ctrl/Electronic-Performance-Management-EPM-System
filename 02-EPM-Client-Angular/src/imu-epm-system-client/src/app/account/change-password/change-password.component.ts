import { Component, Output, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormControl } from '@angular/forms';
import { messageType, EpmUser } from 'src/app/models';
import { IMessage } from 'src/app/core/models';
import { ChangePasswordService } from './change-password.service';
import { SigninService } from 'src/app/authentication/signin/signin.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-change-password',
  templateUrl: 'change-password.component.html',
  providers: [ChangePasswordService]
})
export class ChangePasswordComponent implements OnInit, OnDestroy {
  @Output() _message: IMessage = null;
  _passwordForm: FormGroup;
  _passwordLoading = false;
  _user: EpmUser = null;
  _userSubscription: Subscription;
  constructor(private formBuilder: FormBuilder
    , private _service: ChangePasswordService
    , private _signInService: SigninService) { }

  ngOnInit(): void {
    this._signInService.setUser();
    this._userSubscription = this._signInService.$user.subscribe((user: EpmUser) => this._user = user);
    this._passwordForm = this.initializeForm();
  }

  ngOnDestroy(): void {
    if (this._userSubscription) this._userSubscription.unsubscribe();
  }

  initializeForm(): FormGroup {
    return this.formBuilder.group({
      oldPassword: new FormControl(null, Validators.required),
      newPassword: new FormControl(null, Validators.required)
    });
  }

  get f() { return this._passwordForm.controls; }

  changePassword() {
    if (this._passwordForm.invalid) return;
    if (this._user == null) return;
    this._passwordLoading = true;
    this._service.changePassword(this._user.serviceNumber, this.f.oldPassword.value, this.f.newPassword.value)
      .subscribe(() => this.onSuccessfullyChangedpassword()
        , (error: IMessage) => {
          this._passwordLoading = false;
          this._message = error;
        });
  }

  onSuccessfullyChangedpassword(): void {
    this._passwordLoading = false;
    this._passwordForm.reset();
    this._message = <IMessage>{
      messageType: messageType.Success,
      message: 'Your password has been changed.',
      multiple: false
    };
  }
}
