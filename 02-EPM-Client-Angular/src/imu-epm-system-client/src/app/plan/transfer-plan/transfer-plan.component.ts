import { Component, OnInit, Input, OnDestroy, Output} from '@angular/core';
import { FormBuilder, FormGroup, FormArray, Validators, FormControl } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { IEmployee, IMessage, IPeriod, IReview, messageType } from 'src/app/core/models';
import { TransferPlanService } from './transfer-plan.service';

@Component({
  selector: 'plan-transfer-plan',
  templateUrl: 'transfer-plan.component.html',
  providers: [TransferPlanService]
})

export class TransferPlanComponent implements OnDestroy, OnInit {
  @Output() _message: IMessage = null;
  @Output() clearSubject = new BehaviorSubject<boolean>(true);
  @Input() managerSubject = new BehaviorSubject<IEmployee>(null);
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  _review: IReview = null;
  _manager: IEmployee = null;
  _periods: IPeriod[] = null;
  _period: IPeriod = null;
  _loading = false;
  _loadingIndex = null;
  _employees: IEmployee[] = null;
  _financialYearForm: FormGroup;
  _transferForm: FormGroup;
  _canTransfer = false;
  _showSearch = false;
  constructor(private _fb: FormBuilder
    , private _transferService: TransferPlanService
  ) { }

  ngOnInit() {
    this._transferForm = this.initializeTransferForm();
    this._financialYearForm = this.initializeFinancialForm();
    this.managerSubject.subscribe({ next: this.onSubscribeToManager.bind(this) });
    this.reviewSubject.subscribe((review: IReview) => this._review = review);
    this.getActivePeriods();
    this.f.employeeArray.valueChanges.subscribe({ next: this.onSubscribeToValueChanges.bind(this) });

  }

  get f() { return this._transferForm.controls; }
  get fn() { return this._financialYearForm.controls; }

  initializeFinancialForm(): FormGroup {
    return this._fb.group({ period: new FormControl(null, Validators.required) });
  }

  initializeTransferForm(): FormGroup {
    return this._fb.group({
      employeeArray: this._fb.array([])
    });
  }

  onSubscribeToValueChanges(values: any): void {
    let groups = <any[]>values;
    this._canTransfer = false;
    if (!groups) return;
    if (groups.filter(group => group.selected == true).length > 0) this._canTransfer = true;
  }

  transferPlan() {
    let employeeArray = <FormArray>this.f.employeeArray;
    let employeeGroups = <FormGroup[]>employeeArray.controls;
    let selectedServiceNumbers = <string[]>employeeGroups.filter(g => g.controls.selected.value == true).map(g => { return g.controls.serviceNumber.value; });
    this._transferService.transferPlan(this._review.reviewId, selectedServiceNumbers, this._period.periodId, this._manager.serviceNumber)
      .subscribe({
        next: this.onSubscribeToPlanTransfer.bind(this),
        error: this.onSubscribeToPlanTransferError.bind(this)
      });
  }

  onSubscribeToPlanTransfer(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Plan(s) transfered.');
  }

  onSubscribeToPlanTransferError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getSubordinates(managerServiceNumber: string): void {
    this.startLoading(0);
    this._transferForm.reset();
    this._transferService.getAllEmployees(managerServiceNumber)
      .subscribe({
        next: this.onSubscribeToSubordinates.bind(this),
        error: this.onSubscribeToSubordinatesError.bind(this)
      });
  }

  onSubscribeToSubordinates(employees: IEmployee[]): void {
    this.stopLoading();
    employees.forEach(e => this.addRowToTransfers(e, false, false));
  }

  onSubscribeToSubordinatesError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  addRowToTransfers(employee: IEmployee, checked: boolean, beginning: boolean) {
    if (employee == null) return;
    let employeeArray = <FormArray>this._transferForm.controls.employeeArray;
    let group = this.toTransferGroup(employee, checked);
    if (beginning == true) {
      employeeArray.insert(0, group);
    } else {
      employeeArray.push(group);
    }
  }

  toTransferGroup(employee: IEmployee, checked: boolean): FormGroup {
    employee.fullName = `${employee.firstName} ${employee.surname}`;
    return this._fb.group({
      selected: [checked, Validators.required],
      serviceNumber: [employee.serviceNumber, Validators.required],
      managerServiceNumber: [employee.managerServiceNumber, Validators.required],
      fullname: [employee.fullName.toUpperCase()],
      department: [employee.department],
      taskGrade: [employee.taskGrade]
    });
  }

  getActivePeriods() {
    this.startLoading(0);
    this._transferService.getActivePeriods()
      .subscribe({
        next: this.onActivePeriodsRetrieved.bind(this),
        error: this.onActivePeriodRetrievalError.bind(this)
      });
  }

  onActivePeriodsRetrieved(periods: IPeriod[]): void {
    this.stopLoading();
    this._periods = periods
  }

  onActivePeriodRetrievalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  onPeriodChanged() {
    this._period = this.fn.period.value;
  }

  onSubscribeToManager(manager: IEmployee): void {
    this._manager = manager;
    if (!this._manager) return;
    this._manager.fullName = `${this._manager.firstName} ${this._manager.surname}`;
    this.getSubordinates(this._manager.serviceNumber);
  }

  onSubscribeToReview(review: IReview): void {
    this._review = review;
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

  startLoading(loadingIndex: number): void {
    this._loading = true;
    this._loadingIndex = loadingIndex;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }

  addOrReposition(employee: IEmployee) {
    if (employee == null) return;
    let arrayControl = <FormArray>this.f.employeeArray;
    let employeeGroups = <FormGroup[]>arrayControl.controls;
    let index = 0;
    employeeGroups.filter(g => {
      if (g.controls.serviceNumber.value == employee.serviceNumber) {
        employeeGroups.splice(index, 1);
        return g;
      }
      index = index + 1;
      return null;
    });
    this.addRowToTransfers(employee, true, true);
    this._canTransfer = true;
    this.clearSubject.next(true);
    this._showSearch = false;

  }

  openSearch(): void {
    this.clearSubject.next(true);
    this._showSearch = true;
  }

  ngOnDestroy() {

  }
}
