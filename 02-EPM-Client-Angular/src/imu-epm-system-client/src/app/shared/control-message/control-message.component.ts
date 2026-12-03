import { Component, OnInit, Input } from '@angular/core';
import { FormControl } from '@angular/forms';
import { IValidationService, ValidationService } from './validation.service';

@Component({
  selector: 'sd-control-message',
  templateUrl: './control-message.component.html',
  styleUrls: ['./control-message.component.css']
})
export class ControlMessageComponent implements OnInit {
  @Input() control: FormControl;
  @Input() validationService: IValidationService;
  constructor() {
    if (!this.validationService) { this.validationService = new ValidationService(); }
  }


  get errorMessage() {
    for (let propertyName in this.control.errors) {
      if (this.control.errors.hasOwnProperty(propertyName) && this.control.touched) {
        return this.validationService.getValidatorErrorMessage(propertyName, this.control.errors[propertyName]);
      }
    }

    return null;
  }

  ngOnInit() {
  }

}
