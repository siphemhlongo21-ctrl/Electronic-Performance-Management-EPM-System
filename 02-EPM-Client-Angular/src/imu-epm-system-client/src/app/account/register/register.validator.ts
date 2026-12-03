import { FormGroup, AbstractControl } from '@angular/forms';


export class RegisterValidator {

    static areEqual(control: AbstractControl) {
        let password = control.get('password').value;
        let confirmationPassword = control.get('confirmPassword').value;

        console.log(password);
        console.log(confirmationPassword);

        if (confirmationPassword <= 0) {
            return null;
        }

        if (password !== confirmationPassword) {
            control.get('confirmPassword').setErrors({ areEqual: true });
        } else {
            return null;
        }
    }
}
export function Checked(control: AbstractControl) {
    return () => {
       
        if (control.errors && !control.errors.checked) {
            return;
        }

        if(control.value !== true){
            control.setErrors({ checked: true })
        }else{
            control.setErrors(null);
        }
    }
}

export function MustMatch(controlName: string, matchingControlName: string) {
    return (formGroup: FormGroup) => {
        const control = formGroup.controls[controlName];
        const matchingControl = formGroup.controls[matchingControlName];

        if (matchingControl.errors && !matchingControl.errors.mustMatch) {
            // return if another validator has already found an error on the matchingControl
            return;
        }

        // set error on matchingControl if validation fails
        if (control.value !== matchingControl.value) {
            matchingControl.setErrors({ mustMatch: true });
        } else {
            matchingControl.setErrors(null);
        }
    }
}