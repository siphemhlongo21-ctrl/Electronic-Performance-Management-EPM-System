import { Component, OnInit, Output} from '@angular/core';
import { FormGroup, FormBuilder, FormControl, Validators, AbstractControl, FormArray } from '@angular/forms';
import { Employee, EpmUser} from '../models';
import { ReviewDelegation } from '../models/Delegation';
import { IMyDpOptions } from 'mydatepicker';
import { IEmployee, IMessage, IPeriod, IReviewDelegation, messageType } from '../core/models';
import { BehaviorSubject } from 'rxjs';
import { DelegationService } from './delegation.service';
import { SigninService } from '../authentication/signin/signin.service';


@Component({
  templateUrl: 'delegation.component.html',
  providers: [DelegationService]
})
export class DelegationComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() clearEmployeeSubject = new BehaviorSubject<boolean>(false);
  _loading = false;
  _loadingIndex = null;
  _selectedPeriod: IPeriod = null;
  _activePeriods: IPeriod[] = null;
  _user: EpmUser = null;
  _delegatiomForm: FormGroup;
  _delegatedEmployee: IEmployee = null;
  _foundEmployee: IEmployee = null;
  _delegation: IReviewDelegation = null;
  _delegations: IReviewDelegation[] = null;
  _searchPrompt = 'Enter service number of person you are delegating';
  _errorMessages: string[];
  _successMessage: string;
  _loggedInServiceNumber: string;
  _searchError = 'Please enter delegatee service number';

  public myDatePickerOptions: IMyDpOptions = {
    // other options...
    dateFormat: 'yyyy-mm-dd',
    showTodayBtn: true,
    firstDayOfWeek: 'su',
    markCurrentDay: true,
    editableDateField: false
  };

  constructor(private _delegationService: DelegationService
    , private _signInService: SigninService
    , private _fb: FormBuilder) { }

  ngOnInit() {
    this._signInService.setUser();
    this._delegatiomForm = this.initializeDelegationForm();
    this.getActivePeriods();
  }

  ngAfterViewInit():void{
    this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
      if(this._user)this.getDelegations();
    });
  }

  initializeDelegationForm(): FormGroup {
    return this._fb.group({
      startDate: [null, Validators.required],
      endDate:  [null, Validators.required],
      period:  [null, Validators.required],
      delegations: this.initializeDelegations()
    });
  }

  initializeDelegations(): FormArray {
    return this._fb.array([
      new FormControl(new ReviewDelegation(0, 1, 'Allow Delegatee To Create Plans', false))
      , new FormControl(new ReviewDelegation(0, 2, 'Allow Delegatee To Do Midterm Reviews', false))
      , new FormControl(new ReviewDelegation(0, 3, 'Allow Delegatee To Do Final Reviews', false))
      , new FormControl(new ReviewDelegation(0, 4, 'Allow delegatee to assign plans to other managers', false))
      , new FormControl(new ReviewDelegation(0, 5, 'Allow delegatee to do plans from previous financial years', false))
    ]);
  }

  onPeriodChange() {
    this._selectedPeriod = this.f.period.value;
  }

  get f() { return this._delegatiomForm.controls; }

  get delegationExists(): boolean {
    return this._delegatedEmployee != null;
  }

  delegateEmployee() {
    this._message = null;
    if (this._foundEmployee == null) return;
    if (!this.isValidDelagation()) return;
    let data = this.getDelegationsData();
    let allNewDelegation = true;
    data.forEach(d => {
      if (d.delegationId > 0) allNewDelegation = false;
    });
    if (allNewDelegation) {
      this.validDuration(this.f.startDate.value.formatted, this.f.endDate.value.formatted);
    } else {
      this.validEndDate(this.f.startDate.value.formatted, this.f.endDate.value.formatted);
    }
    this.startLoading(2);
    this._delegationService.delegateEmployee(data)
      .subscribe({
        next: this.onDelegateEmployee.bind(this),
        error: this.onDelegateEmployeeError.bind(this)
      });
  }

  getDelegationsData(): any {
    let data = [];
    let delegations = <FormArray>this.f.delegations;
    if (!this.hasDelegations(delegations)) {
      this.setMessage(messageType.error, 'At least one delegative option needs to be assigned.');
      return;
    }
    delegations.controls.forEach(control => {
      let controlDelegation = <ReviewDelegation>control.value;
      if (controlDelegation.delegationId > 0 || controlDelegation.delegationId == 0 && controlDelegation.isActive) {
        let delegation = new ReviewDelegation(controlDelegation.delegationId
          , controlDelegation.reviewDelegationTypeId
          , controlDelegation.description
          , controlDelegation.isActive);
        delegation.delegateeServiceNumber = this._foundEmployee.serviceNumber;
        delegation.managerServiceNumber = this._loggedInServiceNumber;
        delegation.addedByServiceNumber = this._loggedInServiceNumber;
        delegation.startDate = this.f.startDate.value.formatted;
        delegation.endDate = this.f.endDate.value.formatted;
        delegation.reviewPeriodId = this._selectedPeriod.periodId;
        data.push(delegation);
      }
    });
    return data;
  }

  isValidDelagation(): boolean {
    if (this._foundEmployee.serviceNumber == this._user.serviceNumber) {
      this.setMessage(messageType.error, 'You cannot delegate to yourself.');
      return false;
    }

    if (this._selectedPeriod == null) {
      this.setMessage(messageType.error, 'Financial year is closed.');
      return false;
    }
    let delegations = <FormArray>this.f.delegations;
    if (!this.hasDelegations(delegations)) {
      this.setMessage(messageType.error, 'At least one delegative option needs to be assigned.');
      return false;
    }

    return true;
  }

  onDelegateEmployee(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Delegation successful.');
    this.getDelegations();
  }

  onDelegateEmployeeError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  hasDelegations(delegationArray: FormArray) {
    let hasDelegation = false;
    delegationArray.controls.forEach(control => {
      let delegation = <ReviewDelegation>control.value;
      if (delegation.isActive) hasDelegation = true;
    });
    return hasDelegation;
  }

  validDuration(startDate: string, endDate: string): boolean {
    let start = new Date(startDate);
    let end = new Date(endDate);
    let today = new Date();
    today.setHours(0, 0, 0, 0);
    if (start < today) {
      this.setMessage(messageType.error, 'Start date should not be before today.');
      return false;
    }
    if (start > end) {
      this.setMessage(messageType.error, 'End date should not be before start date.');
      return false;
    }
    return true
  }

  validEndDate(startDate: string, endDate: string): boolean {
    let start = new Date(startDate);
    let end = new Date(endDate);
    let today = new Date();
    today.setHours(0, 0, 0, 0);
    if (end < today) {
      this.setMessage(messageType.error, 'Start date should not be before today.');
      return false;
    }
    if (start > end) {
      this.setMessage(messageType.error, 'End date should not be before start date.');
      return false;
    }

    return true
  }

  onFoundEmployee(employee: Employee) {
    this._message = null;
    if (employee && (employee.email == null || employee.email == '')) {
      this.setMessage(messageType.error, 'Delegatee does not have an email address');
      this._foundEmployee = null;
      return;
    }
    this._foundEmployee = employee;
    if (this._foundEmployee.serviceNumber == this._user.serviceNumber) {
      this.setMessage(messageType.error, 'You cannot delegate to yourself.');
      this._foundEmployee = null;
    }
  }

  getDelegations() {
    if (!this._user) return;
    this._delegatedEmployee = null;
    this._foundEmployee = null;
    this._delegation = null;
    this._delegatiomForm.reset();
    this.startLoading(0);
    this._delegationService.getDelegations(this._user.serviceNumber)
      .subscribe({
        next: this.onDelegateRetrieved.bind(this),
        error: this.onDelegateRetrievalError.bind(this)
      });
  }

  onDelegateRetrieved(delegations: IReviewDelegation[]): void {
    this.stopLoading();
    this._delegations = delegations;
    this.setDelegations(this._delegations);
    if (this._delegations == null || this._delegations.length == 0) return;
    this.getDelegatedEmployee(this._delegations[0].delegateeServiceNumber);
  }

  onDelegateRetrievalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getDelegatedEmployee(serviceNumber: string): void {
    this.startLoading(0);
    this._delegationService.getDelegatedEmployee(serviceNumber)
      .subscribe({
        next: this.onDelegatedEmployeeRetrieved.bind(this),
        error: this.onDelegatedEmployeeRetrievalError.bind(this)
      });
  }

  onDelegatedEmployeeRetrieved(employee: IEmployee): void {
    this.stopLoading();
    this._delegatedEmployee = employee;
    this._delegatedEmployee.fullName = `${this._delegatedEmployee.firstName} ${this._delegatedEmployee.surname}`;
  }

  onDelegatedEmployeeRetrievalError(error: IMessage): void {
    this.stopLoading();
    if (error.statusCode == 404) {
      this.setMessage(messageType.error, 'Could not find the details of the delegated employee.');
      return;
    }
    this._message = error;
  }

  editDelegations() {
    this._foundEmployee = this._delegatedEmployee;
    if (this._delegations && this._delegations.length > 0) {
      this._delegation = this._delegations[0];
      this.setDate(this._delegation.startDate, this.f.startDate);
      this.setDate(this._delegation.endDate, this.f.endDate);
      this._selectedPeriod = this._activePeriods.filter(p => p.periodId == this._delegation.reviewPeriodId)[0];
      this.f.period.setValue(this._selectedPeriod);
      this.setDelegations(this._delegations);
    }
  }

  setDelegations(delegations: ReviewDelegation[]) {
    this.f.delegations = this.initializeDelegations();
    let controlDelegations = <FormArray>this.f.delegations;
    if (delegations && delegations.length > 0) {
      delegations.forEach(delegation => {
        controlDelegations.controls.forEach(control => {
          let controlDelegation = <ReviewDelegation>control.value;
          if (controlDelegation.reviewDelegationTypeId == delegation.reviewDelegationTypeId) {
            controlDelegation.isActive = delegation.isActive;
            controlDelegation.managerServiceNumber = delegation.managerServiceNumber;
            controlDelegation.delegateeServiceNumber = delegation.delegateeServiceNumber;
            controlDelegation.delegationId = delegation.delegationId;
            controlDelegation.endDate = delegation.endDate;
            controlDelegation.startDate = delegation.startDate;
            controlDelegation.reviewPeriodId = delegation.reviewPeriodId;
            controlDelegation.addedByServiceNumber = controlDelegation.addedByServiceNumber;
          }
        });
      });
    }
  }

  onDelegationChanged(delegation: ReviewDelegation) {
    delegation.isActive = delegation.isActive ? false : true;
    let delegations = <FormArray>this.f.delegations;
    delegations.controls.forEach(control => {
      let controlDelegation = <ReviewDelegation>control.value;
      if (controlDelegation.reviewDelegationTypeId == delegation.reviewDelegationTypeId) {
        controlDelegation.isActive = delegation.isActive;
      }
    });
  }

  resetDelegations() {
    let delegations = <FormArray>this.f.delegations;
    delegations.controls.forEach(control => {
      let controlDelegation = <ReviewDelegation>control.value;
      controlDelegation.isActive = false;
      controlDelegation.reviewPeriodId = 0;
      controlDelegation.delegationId = 0;
    });
  }

  setDate(date: string, control: AbstractControl) {
    if (!date) return;
    let year = parseInt(date.substring(0, 4));
    let month = parseInt(date.substring(7, 5));
    let day = parseInt(date.substring(10, 8));
    control.patchValue({
      date: {
        year: year,
        month: month,
        day: day
      },
      formatted: `${year}-${month}-${day}`
    });

  }

  get canActionDelegate(): boolean {
    return this._delegatedEmployee != null;
  }

  removeDelegate() {
    if (confirm('Are you sure you want to remove delegation?') == false) return;
    this._message = null;
    this.startLoading(1);
    this._delegationService.removeDelegate(this._user.serviceNumber)
      .subscribe({
        next: this.onDelegateRemoved.bind(this),
        error: this.onDelegateRemovalError.bind(this)
      });
  }

  onDelegateRemoved(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Delegate removed.');
    this.getDelegations();
  }

  onDelegateRemovalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getActivePeriods(): void {
    this.startLoading(0);
    this._delegationService.getActivePeriods()
      .subscribe({
        next: this.onPeriodsRetrieved.bind(this),
        error: this.onPeriodRetrievalError.bind(this)
      });
  }

  onPeriodsRetrieved(periods: IPeriod[]): void {
    this.stopLoading();
    this._activePeriods = periods;
  }

  onPeriodRetrievalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  get sf() { return this._delegatiomForm.controls; }

  startLoading(index: number): void {
    this._loading = true;
    this._loadingIndex = index;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }

  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }
}
