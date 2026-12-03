import { Component, Output, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { IMessage, messageType } from 'src/app/core/models';
import { ForgotPasswordService } from './forgot-password.service';

@Component({
  selector: 'app-forgot-password',
  templateUrl: 'forgot-password.component.html',
  providers: [ForgotPasswordService]
})
export class ForgotPasswordComponent implements OnInit {
  @Output() _message: IMessage = null;
  _passwordForm: FormGroup;
  _passwordLoading = false;
  _loading = false;
  _loadingIndex = null;
  constructor(private _passwordService: ForgotPasswordService
    , private _fb: FormBuilder) { }

  ngOnInit(): void {
    this._passwordForm = this._fb.group({
      serviceNumber: [null, Validators.required],
      email: [null, [Validators.required, Validators.email]]
    });

  }

  get f() { return this._passwordForm.controls; }

  recoverPassword() {
    this.startLoading(1);
    this._passwordService.recoverPassword(this.f.email.value, this.f.serviceNumber.value)
      .subscribe({
        next: this.onPasswordRecovery.bind(this),
        error: this.onPasswordRecoveryError.bind(this)
      });

  }

  onPasswordRecovery(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Your new password has been sent to your email.');
    this.resetForm();
  }

  onPasswordRecoveryError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  resetForm() {
    this.f.email.setValue(null);
    this.f.serviceNumber.setValue(null);
  }

  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  startLoading(index: number): void {
    this._loading = true;
    this._loadingIndex = index;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }
}
