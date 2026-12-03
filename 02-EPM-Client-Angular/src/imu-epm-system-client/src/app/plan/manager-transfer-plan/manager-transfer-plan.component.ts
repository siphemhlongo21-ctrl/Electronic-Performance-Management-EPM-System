import { Component, OnInit, Output } from "@angular/core";
import { FormBuilder, FormGroup, Validators } from "@angular/forms";
import { BehaviorSubject } from "rxjs";
import { SigninService } from "../../authentication/signin/signin.service";
import { IEmployee, IMessage, IPeriod, IReview, messageType, ReviewDelegationType } from "../../core/models";
import { EpmUser } from "../../models";
import { ManagerTransferPlanService } from "./manager-transfer-plan.service";

@Component({
  templateUrl: './manager-transfer-plan.component.html',
  providers: [ManagerTransferPlanService]
})

export class ManagerTransferPlanComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() reviewSubject = new BehaviorSubject<IReview>(null);
  @Output() _employee: IEmployee = null;
  @Output() clearManagerSubject = new BehaviorSubject<boolean>(false);
  _selectedPeriod: IPeriod = null;
  _periods: IPeriod[] = null;
  _employees: IEmployee[] = null;
  _loading = false;
  _loadingIndex = null;
  _reviewForm: FormGroup;
  _review: IReview = null;
  _user: EpmUser = null;
  _selectedManager: IEmployee = null;
  _assigningManager: IEmployee = null;
  _assigningManagers: IEmployee[] = null;
  _managerSearchPrompt = 'Enter service number of the manager you are assigning the plan to.';
  constructor(private _service: ManagerTransferPlanService
    , private _signInService: SigninService
    , private _fb: FormBuilder) { }

  ngOnInit(): void {
    this._reviewForm = this.initializeReviewForm();
    this._signInService.setUser();
    this.getAllActivePeriods();
  }

  ngAfterViewInit(): void {
    this._signInService.$user.subscribe({
      next: this.subscribeToUser.bind(this)
    });

  }

  subscribeToUser(user: EpmUser): void {
    this._user = user;
    if (this._user) this.getLoggedInEmployee(this._user.serviceNumber);
  }

  initializeReviewForm(): FormGroup {
    return this._fb.group({
      period: [null, Validators.required],
      employee: [null, Validators.required],
      assigningManager: [null, Validators.required]
    });
  }

  get f() { return this._reviewForm.controls; }

  getAllActivePeriods() {
    this._periods = null;
    this.startLoading(0);
    this._service.getActivePeriods()
      .subscribe({
        next: this.onActivePeriods.bind(this),
        error: this.onActivePeriodsError.bind(this)
      });
  }

  onActivePeriods(periods: IPeriod[]): void {
    this.stopLoading();
    this._periods = periods;
  }

  onActivePeriodsError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  onFinancialYearSelected() {
    this.reviewSubject.next(null);
    this._selectedPeriod = this.f.period.value;
    this._employees = null;
    this._employee = null;
    this._review = null;
    if (this._user && this._selectedPeriod) this.getEmployeesWithExistingPlanForFinancialYear(this._assigningManager.serviceNumber, this._selectedPeriod.periodId);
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
    this._assigningManagers = [];
    if (employee.isManager) {
      employee.fullName = `${employee.firstName} ${employee.surname}`;
      this._assigningManagers.push(employee);
      this.f.assigningManager.setValue(employee);
      this.onAssigningManagerSelected();
    }
    this.getMyDelegators(employee.serviceNumber);
  }
  onAssigningManagerSelected(): void {
    this._assigningManager = this.f.assigningManager.value;
  }
  getMyDelegators(serviceNumber: string): void {
    this.startLoading(0);
    this._service.getMyDelegators(serviceNumber, ReviewDelegationType.AssignPlan)
      .subscribe({
        next: this.onDelegatorsFound.bind(this),
        error: this.onDelegatorsFoundError.bind(this)
      });
  }
  onDelegatorsFound(managers: IEmployee[]): void {
    this.stopLoading();
    this._assigningManagers = this._assigningManagers.concat(managers);
    this._assigningManagers.forEach(m => m.fullName = `${m.firstName} ${m.surname}`);
    if (this._assigningManagers.length > 0) {
      this.f.assigningManager.setValue(this._assigningManagers[0]);
      this.onAssigningManagerSelected();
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

  getEmployeesWithExistingPlanForFinancialYear(managerServiceNumber: string, reviewPeriodId: number): void {
    this.startLoading(0);
    this._service.getAllEmployeesWithReviewsForFinancialYear(managerServiceNumber, reviewPeriodId)
      .subscribe({
        next: this.onEmployees.bind(this),
        error: this.onEmployeesFetchError.bind(this)
      });
  }

  onEmployees(employees: IEmployee[]): void {
    this.stopLoading();
    this._employees = employees;
    this._employees.forEach(e => e.fullName = `${e.firstName} ${e.surname}`);
  }

  onEmployeesFetchError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  onEmployeeSelected(): void {
    this._employee = this.f.employee.value;
    this.reviewSubject.next(null);

    if (this._employee && this._selectedPeriod) this.getReview(this._employee.serviceNumber, this._selectedPeriod.periodId);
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
    this.reviewSubject.next(review);
    this._review = review;
  }

  onReviewError(error: IMessage): void {
    this.stopLoading();
    this._review = null;
    if (error.statusCode == 404) error.message = 'Could not find plan for the selected employee.';
    this._message = error;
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
  get canTransferPlan(): boolean {
    if (this._review
      && this._selectedManager) return true;
    return false;
  }

  assignPlanToManager() {
    this._message = null;
    if (!confirm('Are you sure you want to assign the plan to another manager/supervisor?')) return;
    this.startLoading(1);
    this._service.assignPlanToManager(this._review.reviewId, this._selectedManager.serviceNumber, this._assigningManager.serviceNumber)
      .subscribe({
        next: this.onPlanAssigned.bind(this),
        error: this.onPlansTransferError.bind(this)
      });
  }

  onPlanAssigned(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Plan assigned to manager.');
    this._employee = null;
    this._selectedManager = null;
    this._review = null;
    this.reviewSubject.next(null);
    this.f.employee.setValue(null);
    this.onEmployeeSelected();
    this.onFinancialYearSelected();
    this.clearManagerSubject.next(true);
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

  onMessage(message: IMessage): void {
    this._message = message;
  }
}
