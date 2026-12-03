import { Component, OnInit, Output } from "@angular/core";
import { FormBuilder, FormGroup, Validators } from "@angular/forms";
import { BehaviorSubject } from "rxjs";
import { SigninService } from "src/app/authentication/signin/signin.service";
import { IEmployee, IMessage, IPeriod, IReview, messageType, ReviewDelegationType } from "src/app/core/models";
import { EpmUser } from "src/app/models";
import { CopyPlanService } from "./copy-plan.service";
@Component({
  templateUrl: './copy-plan.component.html',
  providers: [CopyPlanService]
})
export class CopyPlanComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() clearEmployeeSubject = new BehaviorSubject<boolean>(false);
  @Output() clearNewEmployeeSubject = new BehaviorSubject<boolean>(false);
  _manager: IEmployee = null;
  _managers: IEmployee[] = null;
  _previousEmployee: IEmployee = null;
  _selectorForm: FormGroup;
  _review: IReview = null;
  _user: EpmUser = null;
  _loading = false;
  _loadingIndex = null;
  _previousReviewPeriods: IPeriod[] = null;
  _activeReviewPeriods: IPeriod[] = null;
  _currentEmployee: IEmployee = null;
  _employeeSearchPrompt = 'Enter service number of the employee whose plan you are copying.'
  _newEmployeeSearchPrompt = 'Enter service number of the employee you are copying the plan for.'
  constructor(private _fb: FormBuilder
    , private _service: CopyPlanService
    , private _signInService: SigninService) { }
  ngOnInit(): void {
    this._selectorForm = this.initializeSelectorForm();
    this._signInService.setUser();
    this._signInService.$user.subscribe({ next: this.onSubscribeToUser.bind(this) });
  }
  initializeSelectorForm(): FormGroup {
    return this._fb.group({
      manager: [null, Validators.required],
      previousFinancialYear: [null, Validators.required],
      currentFinancialYear: [null, Validators.required]
    });
  }
  onSubscribeToUser(user: EpmUser): void {
    this._user = user;
    if (this._user) this.getLoggedInEmployee(this._user.serviceNumber);
    this.getActivePeriods();
  }
  onManagerSelected(): void {
    this._manager = this.f.manager.value;
  }
  get f() { return this._selectorForm.controls; }
  get canShowPreviousFinacialYearSelector(): boolean {
    if (this._previousEmployee
      && this._previousReviewPeriods
      && this._previousReviewPeriods.length > 0) return true;
    return false;
  }
  get canShowManagerSelector(): boolean {
    if (this._previousEmployee
      && this.f.previousFinancialYear.value) return true;
    return false;
  }
  get canShowCurrentEmployeeSearch(): boolean {
    if (this._previousEmployee
      && this.f.previousFinancialYear.value
      && this._manager) return true;
    return false;
  }
  get canShowActiveFinancialYears(): boolean {
    if (this._previousEmployee
      && this.f.previousFinancialYear.value
      && this._review
      && this._manager
      && this._currentEmployee
      && this._activeReviewPeriods
      && this._activeReviewPeriods.length > 0) return true;
    return false;
  }
  get canShowCopyPlanButton(): boolean {
    if (this._previousEmployee
      && this._selectorForm.valid
      && this._review
      && this._manager
      && this._currentEmployee
      && this._activeReviewPeriods
      && this._activeReviewPeriods.length > 0) return true;
    return false;
  }
  onPreviousFinancialYearChanged() {
    this._review = null;
    let previousFinancialYear = <IPeriod>this.f.previousFinancialYear.value;
    if (this._previousEmployee) this.getReview(this._previousEmployee.serviceNumber, previousFinancialYear.periodId);
  }
  getReview(serviceNumber: string, reviewPeriodId: number): void {
    this.startLoading(0);
    this._service.getReview(serviceNumber, reviewPeriodId)
      .subscribe({
        next: this.onReview.bind(this),
        error: this.onReviewError.bind(this)
      });
  }

  onReview(review: IReview): void {
    this.stopLoading();
    this._review = review;
  }
  onReviewError(error: IMessage): void {
    this.stopLoading();
    this._review = null;
    if (error.statusCode == 404) error.message = 'Could not find plan for the selected employee.';
    this._message = error;
  }
  getLoggedInEmployee(serviceNumber: string): void {
    this.startLoading(0);
    this._service.getEmployee(serviceNumber)
      .subscribe({
        next: this.onLoggedInEmployeeFound.bind(this),
        error: this.onLoggedInEmployeeFoundError.bind(this),
      });
  }
  onLoggedInEmployeeFound(employee: IEmployee): void {
    this.stopLoading();
    this._managers = [];
    if (employee.isManager) {
      employee.fullName = `${employee.firstName} ${employee.surname}`;
      this._managers.push(employee);
      this.f.manager.setValue(employee);
      this.onManagerSelected();
    }
    this.getMyDelegators(employee.serviceNumber);
  }
  getMyDelegators(serviceNumber: string): void {
    this.startLoading(0);
    this._service.getMyDelegators(serviceNumber, ReviewDelegationType.CopyPlan)
      .subscribe({
        next: this.onDelegatorsFound.bind(this),
        error: this.onDelegatorsFoundError.bind(this)
      });
  }
  onDelegatorsFound(managers: IEmployee[]): void {
    this.stopLoading();
    this._managers = this._managers.concat(managers);
    this._managers.forEach(m => m.fullName = `${m.firstName} ${m.surname}`);
    if (this._managers.length > 0) {
      this.f.manager.setValue(this._managers[0]);
      this.onManagerSelected();
    }
  }
  onDelegatorsFoundError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }
  onLoggedInEmployeeFoundError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }
  startLoading(loadingIndex: number): void {
    this._loading = true;
    this._loadingIndex = loadingIndex;
  }
  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }
  onFoundEmployee(employee: IEmployee): void {
    this._previousEmployee = employee;
    this._review = null;
    this.getAllEmployeeReviewPeriods(this._previousEmployee.serviceNumber);
  }
  getAllEmployeeReviewPeriods(serviceNumber: string) {
    this._previousReviewPeriods = null;
    this.startLoading(0);
    this._service.getAllEmployeeReviewPeriods(serviceNumber)
      .subscribe({
        next: this.onEmployeePeriods.bind(this),
        error: this.onEmployeePeriodError.bind(this)
      });
  }
  onEmployeePeriods(periods: IPeriod[]): void {
    this.stopLoading();
    this._previousReviewPeriods = periods;
    if (!this._previousReviewPeriods || this._previousReviewPeriods.length == 0) this.setMessage(messageType.error, 'Employee does not have any plans previously created.');
  }
  onEmployeePeriodError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }
  onCurrentEmployeeFound(employee: IEmployee): void {
    this._currentEmployee = employee;
  }
  getActivePeriods() {
    this.startLoading(0);
    this.f.currentFinancialYear.setValue(null);
    this._service.getActivePeriods()
      .subscribe({
        next: this.onFoundActivePeriods.bind(this),
        error: this.onActivePeriodError.bind(this)
      });
  }
  onFoundActivePeriods(periods: IPeriod[]): void {
    this.stopLoading();
    this._activeReviewPeriods = periods;
    if (this._activeReviewPeriods && this._activeReviewPeriods.length > 0) {
      this.f.currentFinancialYear.setValue(this._activeReviewPeriods[0]);
    } else {
      this.setMessage(messageType.information, 'All financial years are currently closed.');
    }
  }
  onActivePeriodError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }
  copyPlan():void {
    if (!confirm('Are you sure you want to copy plan?')) return;
    let activePeriod = <IPeriod>this.f.currentFinancialYear.value;
    this.startLoading(1);
    this._service.copyPlan(this._review.reviewId, this._currentEmployee.serviceNumber, activePeriod.periodId, this._manager.serviceNumber)
      .subscribe({
        next: this.onSubscribeToPlanCopy.bind(this),
        error: this.onSubscribeToPlanCopyError.bind(this)
      });
  }
  onSubscribeToPlanCopy(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Plan has been copied.');
    this._selectorForm = this.initializeSelectorForm();
    this._previousEmployee = null;
    this._currentEmployee = null;
    this._previousReviewPeriods = null;
    this._review = null;
  }
  onSubscribeToPlanCopyError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }
  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }
}
