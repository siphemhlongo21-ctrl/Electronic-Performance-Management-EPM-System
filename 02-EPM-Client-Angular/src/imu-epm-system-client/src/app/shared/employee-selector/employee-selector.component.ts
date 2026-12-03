import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { SigninService } from 'src/app/authentication/signin/signin.service';
import { IEmployee, IMessage, IPeriod, IReview, IReviewException, messageType, ReviewDelegationType, ReviewStage, ReviewTypeEnum } from 'src/app/core/models';
import { EpmUser } from 'src/app/models';
import { EmployeeSelectorService } from './employee-selector.service';

@Component({
  selector: 'sd-employee-selector',
  templateUrl: './employee-selector.component.html',
  styleUrls: ['./employee-selector.component.css'],
  providers: [EmployeeSelectorService]
})
export class EmployeeSelectorComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() _searchMessage: IMessage = null;
  @Output() message = new EventEmitter<IMessage>();
  _managers: IEmployee[] = null;
  _periods: IPeriod[] = null;
  _employees: IEmployee[] = null;
  _user: EpmUser = null;
  _selectorForm: FormGroup;
  _searchForm: FormGroup;
  @Output() manager = new EventEmitter<IEmployee>();
  @Output() period = new EventEmitter<IPeriod>();
  @Output() employee = new EventEmitter<IEmployee>();
  @Output() review = new EventEmitter<IReview>();
  @Input() reviewStage: ReviewStage = ReviewStage.PlanCreation;
  _planCreationStage = ReviewStage.PlanCreation;
  _period: IPeriod = null;
  _manager: IEmployee = null;
  _employee: IEmployee = null;
  _loading = false;
  _loadingIndex = 0;
  _searchByServiceNumber = true;
  _isSearching = false;
  _employeesFound: IEmployee[] = null;
  _exceptions: IReviewException[] = null;
  constructor(private _selectorService: EmployeeSelectorService
    , private _signInService: SigninService
    , private _fb: FormBuilder) { }

  ngOnInit(): void {
    this._searchForm = this.initializeServiceNumberSearchForm();
    this._selectorForm = this.initializeForm();
    this.getAllPeriods();
    this._signInService.setUser();
    this._signInService.$user.subscribe({ next: this.onSubscribeToUser.bind(this) });
  }

  get f() { return this._selectorForm.controls; }
  get s() { return this._searchForm.controls; }

  onSubscribeToUser(user: EpmUser): void {
    this._user = user;
    if (this.reviewStage == ReviewStage.PlanCreation) this.getLoggedInEmployee();
  }

  toggleSearch(searchByServiceNumber: boolean): void {
    if (searchByServiceNumber) {
      this._searchForm = this.initializeServiceNumberSearchForm();
    } else {
      this._searchForm = this.initializeFullnameSearchForm();
    }
    this._searchByServiceNumber = searchByServiceNumber;
    this._employeesFound = null;
  }

  get showEmployeeSearch(): boolean {
    if (this.reviewStage == ReviewStage.PlanCreation) return true;
    return false;
  }

  initializeForm(): FormGroup {
    return this._fb.group({
      manager: [null],
      period: [null, Validators.required],
      employee: [null, Validators.required]
    });
  }

  initializeFullnameSearchForm(): FormGroup {
    return this._fb.group({
      firstName: [null, Validators.required],
      surname: [null, Validators.required]
    });
  }

  initializeServiceNumberSearchForm(): FormGroup {
    return this._fb.group({
      serviceNumber: [null, Validators.required]
    });
  }
  onFinancialYearSelected(): void {
    this._period = this.f.period.value;
    this.period.emit(this._period);
    if (this.reviewStage != ReviewStage.PlanCreation) {
      this.getReviewEmployees(this._user.serviceNumber, this.getReviewType(), this._period.periodId);
    }
  }

  getReviewType(): ReviewTypeEnum {
    switch (this.reviewStage) {
      case ReviewStage.Midterm:
        return ReviewTypeEnum.MidtermReview;
      case ReviewStage.FinalReview:
        return ReviewTypeEnum.FinalReview;
      case ReviewStage.Moderation:
        return ReviewTypeEnum.Moderation;
      default:
        return 0;
    }
  }

  onManagerSelected(): void {
    this.clearAll();
    this._manager = this.f.manager.value;
    this.manager.emit(this._manager);
    this.getAllEmployees(this._manager.serviceNumber);
  }

  clearAll(): void {
    this.review.emit(null);
    this._employee = null;
    this.employee.emit(null);
  }

  onEmployeeSelected(): void {
    this._employee = this.f.employee.value;
    this.employee.emit(this._employee);

  }

  selectEmployee(employee: IEmployee): void {
    this._employee = employee;
    this.employee.emit(this._employee);
    this.closeSearch();
  }

  search(): void {
    this._message = null;
    if (this._searchByServiceNumber) {
      this.searchByServiceNumber();
    } else {
      this.searchByFullname();
    }
  }

  searchByServiceNumber(): void {
    this._isSearching = true;
    this._selectorService.searchByServiceNumber(this.s.serviceNumber.value)
      .subscribe({
        next: this.onSubscribeToSearchByServiceNumber.bind(this),
        error: this.onSubscribeToSearchByServiceNumberError.bind(this)
      });
  }

  onSubscribeToSearchByServiceNumber(employee: IEmployee): void {
    this._isSearching = false;
    employee.fullName = `${employee.firstName} ${employee.surname}`;
    this._employeesFound = [employee];
  }

  onSubscribeToSearchByServiceNumberError(error: IMessage): void {
    this._isSearching = false;
    if (error.statusCode == 404) {
      this.setSearchMessage(messageType.error, 'Employee not found.');
      return;
    }
    this._message = error;
  }

  searchByFullname(): void {
    this._isSearching = true;
    this._selectorService.searchByFullName(this.s.firstName.value, this.s.surname.value)
      .subscribe({
        next: this.onSubscribeToSearchByFullname.bind(this),
        error: this.onSubscribeToSearchByFullnameError.bind(this)
      });
  }

  onSubscribeToSearchByFullname(employees: IEmployee[]): void {
    this._isSearching = false;
    this._employeesFound = employees;
    if (!this._employeesFound || this._employeesFound.length < 1) {
      this.setSearchMessage(messageType.error, 'Employee not found.');
      this._employeesFound = null;
      return;
    }
    this._employeesFound.forEach(e => e.fullName = `${e.firstName} ${e.surname}`)
  }

  onSubscribeToSearchByFullnameError(error: IMessage): void {
    this._isSearching = false;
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

  openSearch(): void {
    this._employeesFound = null;
  }

  closeSearch(): void {
    this._searchByServiceNumber = true;
    this._searchForm = this.initializeServiceNumberSearchForm();
    this._message = null;
  }

  getLoggedInEmployee(): void {
    if (!this._user) return;
    this.startLoading(0);
    this._selectorService.getEmployee(this._user.serviceNumber)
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
    this.getMyDelegators(employee.serviceNumber, ReviewDelegationType.PlanCreation);

  }

  onLoggedInEmployeeFoundError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  getMyDelegators(serviceNumber: string, reviewDelegationType: ReviewDelegationType): void {
    this.startLoading(0);
    this._selectorService.getMyDelegators(serviceNumber, reviewDelegationType)
      .subscribe({
        next: this.onDelegatorsFound.bind(this),
        error: this.onDelegatorsFoundError.bind(this)
      });
  }

  onDelegatorsFound(managers: IEmployee[]): void {
    this.stopLoading();
    this._managers = this._managers.concat(managers);
    this._managers.forEach(m => m.fullName = `${m.firstName} ${m.surname}`);
    if(this._managers.length > 0){
      this.f.manager.setValue(this._managers[0]);
      this.onManagerSelected();
    }
  }

  onDelegatorsFoundError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  emitMessage(message: IMessage): void {
    this.message.emit(message);
  }

  getActivePeriods(): void {
    this._selectorService.getActivePeriods()
      .subscribe({
        next: this.onPeriodsFound.bind(this),
        error: this.emitMessage.bind(this)
      });
  }

  getAllPeriods(): void {
    this.startLoading(0);
    this._selectorService.getAllPeriods()
      .subscribe({
        next: this.onPeriodsFound.bind(this),
        error: this.onPeriodsFoundError.bind(this)
      });
  }

  onPeriodsFound(periods: IPeriod[]): void {
    this.stopLoading();
    this._periods = periods;
  }

  onPeriodsFoundError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  getAllEmployees(managerServiceNumber: string): void {
    this.startLoading(0);
    this._selectorService.getAllEmployees(managerServiceNumber)
      .subscribe({
        next: this.onEmployeesFound.bind(this),
        error: this.emitMessage.bind(this)
      });
  }

  getReviewEmployees(managerServiceNumber: string, reviewType: ReviewTypeEnum, periodId: number): void {
    this.startLoading(0);
    this._selectorService.getReviewEmployees(managerServiceNumber, reviewType, periodId)
      .subscribe({
        next: this.onEmployeesFound.bind(this),
        error: this.onEmployeesFoundError.bind(this)
      });
  }

  onEmployeesFound(employees: IEmployee[]): void {
    this.stopLoading();
    this._employee = null;
    this._employees = employees;
    this._employees.forEach(e => e.fullName = `${e.firstName} ${e.surname}`);
  }

  onEmployeesFoundError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  setMessage(messageType: messageType, message: string): void {
    let msg = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
    this.message.emit(msg);
  }

  setSearchMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }
}
