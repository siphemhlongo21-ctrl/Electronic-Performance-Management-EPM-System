export class ValidationService implements IValidationService {
  errorConfig = {
   'required': 'Required.',
   'email': 'Invalid email address.',
   'invalidPassword': 'Invalid password. Password must be at least 8 characters long, contain a number and special charecter.',
   'pattern': 'The identity number should be a number with 13 digits long. No spaces in between.',
   'min': 'Below minimum value.',
   'max': 'Exceeds maximum value.',
   'invalid': 'Invalid input.',
   'integer': 'Invalid input.'
 };

 getValidatorErrorMessage = function(validatorName: string, validatorValue?: any) {
   this.errorConfig['minlength'] = `Minimum length ${validatorValue.requiredLength}`;
   return this.errorConfig[validatorName];
 }
}

export interface IValidationService{
 errorConfig: {
   [ propName: string]: string;
 }
 getValidatorErrorMessage(validatorName: string, validatorValue?: any):string;
}
