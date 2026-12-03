import { Component, OnInit, Output } from '@angular/core';
import { FormGroup, FormBuilder, FormControl, Validators} from '@angular/forms';
import { MustMatch } from './register.validator';
import { IMessage, messageType } from 'src/app/core/models';
import { RegisterService } from './register.service';

@Component({
  selector: "app-register",
  templateUrl: "register.component.html",
  providers: [RegisterService]
})

export class RegisterComponent implements OnInit {
  @Output() _message: IMessage = null;
  registerForm: FormGroup;
  returnUrl: string;
  _loading = false;
  constructor(private formBuilder: FormBuilder
    , private _registerService: RegisterService) { }

  ngOnInit() {
    this.registerForm = this.initializeForm();
  }

  initializeForm(): FormGroup {
    return this.formBuilder.group({
      serviceNumber: new FormControl('', [Validators.required]),
      email: new FormControl('', [Validators.required, Validators.email]),
      password: new FormControl('', [Validators.required, Validators.minLength(6)]),
      confirmPassword: new FormControl('', Validators.required)
    }, { validator: MustMatch('password', 'confirmPassword') });
  }
  get f() { return this.registerForm.controls; }

  register() {
    if (this.registerForm.invalid) return;
    this._message = null;
    this._loading = true;
    this._registerService.register(this.f.serviceNumber.value
      , this.f.password.value
      , this.f.email.value)
      .subscribe(() => this.onSuccessfullyRegistered()
        , (error: IMessage) => {
          this._loading = false;
          this._message = error;
        });
  }

  onSuccessfullyRegistered(): void {
    this._loading = false;
    this.registerForm.reset();
    this._message = <IMessage>{
      messageType: messageType.success,
      message: 'An email has been sent to you to complete registration.',
      multiple: false
    };
  }
}
