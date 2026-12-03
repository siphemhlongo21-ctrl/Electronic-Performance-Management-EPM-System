import { Component, OnInit, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { TransferPlanService } from './transfer-plan.service';
import { IEmployee, IMessage, IPeriod, IReview, messageType } from 'src/app/core/models';
import { BehaviorSubject } from 'rxjs';

@Component({
  templateUrl: 'transferPlan.component.html',
  providers: [TransferPlanService]
})
export class TransferEmployeePlanComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() clearEmployeeSubject = new BehaviorSubject<boolean>(false);
  @Output() clearManagerSubject = new BehaviorSubject<boolean>(false);
  _employeeSearchPrompt = 'Enter service number of employee whose plan you are transfering.';
  _managerSearchPrompt = 'Enter service number of manager you are transfering plan to';
  _loading = false;
  _loadingIndex = null;
  private _review: IReview = null;
  _selectedEmployee: IEmployee = null;
  _selectedManager: IEmployee = null;
  private _selectedPeriod: IPeriod;
  _searchForm: FormGroup;
  _periods: IPeriod[] = null;
  constructor(private _transferService: TransferPlanService
    , private _fb: FormBuilder) { }

  ngOnInit() {
    this._searchForm = this.initializeSearchForm();
  }

  initializeSearchForm(): FormGroup {
    return this._fb.group({
      serviceNumber: [null, Validators.required],
      period: [null, Validators.required],
      managerServiceNumber: [null, Validators.required]
    });
  }

  get sf() { return this._searchForm.controls; }

  onPeriodChange(): void {
    this._selectedPeriod = this.sf.period.value;
    this._selectedManager = null;
    this.sf.managerServiceNumber.setValue(null);
    this.getReview();
  }

  onFoundEmployee(employee: IEmployee) {
    this._selectedEmployee = employee;
    this.getAllEmployeeReviewPeriods();
  }

  onFoundManager(manager: IEmployee) {
    this._message = null;
    if (manager === null) {
      this._selectedManager = null;
      return;
    }
    if (!manager.isManager) {
      this.setMessage(messageType.error, 'The searched employee is not a manager, please contact the HC Recruitment Manager to update the Reporting Lines on the HC System.');
      this._selectedManager = null;
      return;
    }
    this._selectedManager = manager;
  }

  getAllEmployeeReviewPeriods() {
    this._periods = null;
    if (this._selectedEmployee == null) return;
    this._transferService.getAllEmployeeReviewPeriods(this._selectedEmployee.serviceNumber)
      .subscribe({
        next: this.onEmployeePeriods.bind(this),
        error: this.onEmployeePeriodError.bind(this)
      });
  }

  onEmployeePeriods(periods: IPeriod[]): void {
    this.stopLoading();
    this._periods = periods;
    if (this._periods && this._periods.length > 0) {
      this.sf.period.setValue(this._periods[this._periods.length -1]);
      this.onPeriodChange();
    }
    if (!this._periods || this._periods.length == 0) this.setMessage(messageType.error, 'Employee does not have any plans created.');
  }

  onEmployeePeriodError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  get canTransferPlan(): boolean {
    if (this._review
      && this._selectedManager) return true;
    return false;
  }

  transferPlanToManager() {
    this._message = null;
    this.startLoading(1);
    this._transferService.transferPlanToManager(this._review.reviewId, this._selectedManager.serviceNumber)
      .subscribe({
        next: this.onPlanTransfered.bind(this),
        error: this.onPlansTransferError.bind(this)
      });
  }

  onPlanTransfered(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Plan transfered to manager.');
    this._selectedEmployee = null;
    this._selectedManager = null;
    this._review = null;
    this.clearEmployeeSubject.next(true);
    this.clearManagerSubject.next(true);
    this._searchForm.reset();
  }

  onPlansTransferError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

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

  toggleControls() {
    this.sf.period.setValue(0);
    this.sf.period.disable();
    this.sf.managerServiceNumber.setValue(null);
    this._selectedEmployee = null;
    this._selectedManager = null;
  }

  getReview(): void {
    if (!this._selectedEmployee || !this._selectedPeriod) return;
    this.startLoading(0);
    this._transferService.getReview(this._selectedEmployee.serviceNumber, this._selectedPeriod.periodId)
      .subscribe({
        next: this.onPlanFound.bind(this),
        error: this.onPlanError.bind(this)
      });
  }

  onPlanFound(review: IReview): void {
    this.stopLoading();
    this._review = review;
  }

  onPlanError(error: IMessage): void {
    this.stopLoading();
    if (error.statusCode == 404) {
      this._review = null;
      this.setMessage(messageType.information, 'Review does not exists.');
      return;
    }
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }
}
