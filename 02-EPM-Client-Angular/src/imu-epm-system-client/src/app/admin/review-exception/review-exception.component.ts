import { Component, OnInit, Output, EventEmitter, ViewChild, OnDestroy } from '@angular/core';
import { FormGroup, FormBuilder, FormControl, Validators } from '@angular/forms';
import { IMyDpOptions } from 'mydatepicker';
import { formatedDate } from 'src/app/helpers/formatHelper';
import { DataTableDirective } from 'angular-datatables';
import { BehaviorSubject, Subject } from 'rxjs';
import { ReviewExceptionService } from './review-eception.service';
import { IEmployee, IMessage, IPeriod, IReviewException, IReviewExceptionType, IReviewExceptionView, messageType } from 'src/app/core/models';

@Component({
  templateUrl: 'review-exception.component.html',
  providers: [ReviewExceptionService]
})

export class ReviewExceptionComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() clearEmployeeSubject = new BehaviorSubject<boolean>(false);
  _loading = false;
  _loadingIndex = null;
  _periods: IPeriod[] = null;
  _exceptions: IReviewException[] = null;
  _foundEmployee: IEmployee = null;
  _dateForm: FormGroup;
  _exceptionTypes: IReviewExceptionType[] = null;


  _dtOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;

  public myDatePickerOptions: IMyDpOptions = {
    // other options...
    dateFormat: 'yyyy-mm-dd',
    showTodayBtn: true,
    firstDayOfWeek: 'su',
    markCurrentDay: true
  };
  constructor(private _exceptionService: ReviewExceptionService
    , private _fb: FormBuilder) { }

  ngOnInit() {
    this._dateForm = this.initializeDateForm();
    this.getPeriods();
    this.getExceptionTypes();
    this.setupDataTable();
  }

  initializeDateForm(): FormGroup {
    return this._fb.group({
      startDate: new FormControl(null, Validators.required),
      endDate: new FormControl(null, Validators.required),
      period: new FormControl(0, Validators.required),
      exceptionType: new FormControl(0, Validators.required)
    });
  }

  rerender(): void {
    if (!this._dtElement || typeof this._dtElement == typeof undefined || !this._dtElement.dtInstance) return;
    this._dtElement.dtInstance.then((dtInstance: DataTables.Api) => {
      dtInstance.ajax.reload();
    });
  }

  getExceptionTypes(): void {
    this.startLoading(0);
    this._exceptionService.getExceptionTypes()
      .subscribe({
        next: this.onExceptionTypesRetrieved.bind(this),
        error: this.onxceptionTypesRetrievalError.bind(this)
      });
  }

  onExceptionTypesRetrieved(types: IReviewExceptionType[]): void {
    this.stopLoading();
    this._exceptionTypes = types;
  }

  onxceptionTypesRetrievalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }
  addException() {
    if (this.validDuration(this.f.startDate.value.formatted, this.f.endDate.value.formatted) == false) return;
    let reviewException = <IReviewException>{
      reviewPeriodId: this.f.period.value,
      reviewExceptionTypeId: this.f.exceptionType.value,
      exceptionStartDate: this.f.startDate.value.formatted,
      exceptionEndDate: this.f.endDate.value.formatted,
      exceptionServiceNumber: this._foundEmployee.serviceNumber
    };
    this.startLoading(-1);
    this._exceptionService.addException(reviewException)
      .subscribe({
        next: this.onExceptionAdded.bind(this),
        error: this.onExceptionAddError.bind(this)
      });
  }

  onExceptionAdded(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Exception added.');
    this.resetForm();
    this.rerender();
  }

  onExceptionAddError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  resetForm() {
    this.f.period.setValue(0);
    this.f.exceptionType.setValue(0);
    this.f.startDate.setValue(null);
    this.f.endDate.setValue(null);
    this.clearEmployeeSubject.next(true);
    this._foundEmployee = null;
  }

  setupDataTable(): void {
    this._dtOptions = {
      pageLength: 10,
      pagingType: 'simple',
      searching: false,
      paging: true,
      serverSide: true,
      ordering: false,
      displayStart: 0,
      language: {
        infoFiltered: ''
      },
      ajax: (params: any, callback) => {
        this.startLoading(0)
        this._exceptionService.getExceptions(params.start, params.length)
          .subscribe((view: IReviewExceptionView) => this.onReviewExceptions(view, callback)
            , (error: IMessage) => {
              this.stopLoading();
              this._message = error;
              this.onReviewExceptions(null, callback);
            });
      },
      responsive: true,
      columns: [{ data: 'fullName', searchable: false, orderable: false }]
    };
  }

  onReviewExceptions(view: IReviewExceptionView, callback: any): void {
    this.stopLoading();
    this._exceptions = view ? view.data : [];
    this._exceptions.forEach(exception => {
      exception.exceptionStartDate = formatedDate(new Date(exception.exceptionStartDate));
      exception.exceptionEndDate = formatedDate(new Date(exception.exceptionEndDate));
    });
    callback({
      recordsTotal: view != null ? view.filteredResults : 0,
      recordsFiltered: view != null ? view.totalResults : 0,
      data: [],
      error: null
    });
  }

  onReviewExceptionRetrievalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  deleteException(reviewException: IReviewException, index: number) {
    if (confirm('Are you sure you want to delete exception?') == false) return;
    this.startLoading(index);
    this._exceptionService.deleteException(reviewException)
      .subscribe({
        next: this.onExceptionDeleted.bind(this),
        error: this.onExceptionDeleteError.bind(this)
      });
  }

  onExceptionDeleted(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Exception deleted.');
    this.rerender();
  }

  onExceptionDeleteError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getPeriods(): void {
    this.startLoading(0);
    this._exceptionService.getPeriods()
      .subscribe({
        next: this.onPeriodsRetrieved.bind(this),
        error: this.onPeriodRetrievalError.bind(this)
      });
  }

  onPeriodsRetrieved(periods: IPeriod[]): void {
    this.stopLoading();
    this._periods = periods;
  }

  onPeriodRetrievalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  onPeriodChange(periodId: number) {
    this.f.period.setValue(periodId);
    if (periodId == 0) {
      this.f.period.setErrors({ required: true })
    }
  }

  onReviewExceptionTypeChange(exceptionType: number) {
    this.f.exceptionType.setValue(exceptionType);
    if (exceptionType == 0) {
      this.f.exceptionType.setErrors({ required: true });
    }
  }
  get f() { return this._dateForm.controls; }

  onFoundEmployee(employee: IEmployee) {
    this._foundEmployee = employee;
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
