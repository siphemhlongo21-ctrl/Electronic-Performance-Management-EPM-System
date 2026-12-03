import { Component, Output, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormControl } from '@angular/forms';
import { messageType } from 'src/app/models';
import { IMessage } from 'src/app/core/models';
import { ExpiredPasswordService } from './expired-password.service';

@Component({
  selector: 'app-change-exprired-password',
  templateUrl: 'expired-password.component.html',
  providers: [ExpiredPasswordService]
})
export class ExpiredPasswordComponent implements OnInit {
  @Output() _message: IMessage = null;
  _passwordForm: FormGroup;
  _passwordLoading = false;
  constructor(private formBuilder: FormBuilder
    , private _service: ExpiredPasswordService) { }

  ngOnInit(): void {
    this._passwordForm = this.initializeForm();
  }

  initializeForm(): FormGroup {
    return this.formBuilder.group({
      serviceNumber: new FormControl(null, Validators.required),
      oldPassword: new FormControl(null, Validators.required),
      newPassword: new FormControl(null, Validators.required)
    });
  }

  get f() { return this._passwordForm.controls; }

  changePassword() {
    if (this._passwordForm.invalid) return;
    this._passwordLoading = true;
    this._service.changePassword(this.f.serviceNumber.value, this.f.oldPassword.value, this.f.newPassword.value)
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
      message: 'Your password has been changed. Please sign in with your new password.',
      multiple: false
    };
  }
}
