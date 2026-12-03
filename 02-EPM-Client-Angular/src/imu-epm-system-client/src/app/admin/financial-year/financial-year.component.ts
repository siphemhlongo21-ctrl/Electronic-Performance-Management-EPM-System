import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { FormGroup, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { IMyDpOptions } from 'mydatepicker';
import { IMessage, IPeriod, messageType } from 'src/app/core/models';
import { FinancialYearService } from './financial-year.service';

@Component({
  templateUrl: 'financial-year.component.html',
  providers: [FinancialYearService]
})
export class FinancialYearComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() _popUpMessage: IMessage = null;
  _financialYears: IPeriod[];
  _loading = false;
  _loadingIndex = null;
  _dateForm: FormGroup;
  _selectedFinancialYear: IPeriod = null;
  _nextFinacialYear: string;
  public myDatePickerOptions: IMyDpOptions = {
    dateFormat: 'yyyy-mm-dd',
    showTodayBtn: true,
    firstDayOfWeek: 'su',
    editableDateField: false,
    markCurrentDay: true
  };
  constructor(private _fb: FormBuilder
    , private _financialYearService: FinancialYearService) { }

  ngOnInit(): void {
    this._dateForm = this.initializeFinancialYearForm();
    this.getFinancialYears();
    this.setNextFinancialYear();
  }

  initializeFinancialYearForm(): FormGroup {
    return this._fb.group({
      nextfinancialYear: [null, Validators.required],
      planCreationStartDate: [null, Validators.required],
      planCreationEndDate: [null, Validators.required],
      midtermStartDate: [null, Validators.required],
      midtermEndDate: [null, Validators.required],
      finalStartDate: [null, Validators.required],
      finalEndDate: [null, Validators.required],
      active: [false, Validators.required],
      dateAdded: [null]
    });
  }

  saveFinancialYear() {
    this._popUpMessage = null;
    if (this.validReviewPhaseDuration(this.f.planCreationStartDate.value.formatted, this.f.planCreationEndDate.value.formatted, 'Plan creation end date should not be before start date.') == false) return;
    if (this.validReviewPhaseDuration(this.f.midtermStartDate.value.formatted, this.f.midtermEndDate.value.formatted, 'Midterm end date should not be before start date.') == false) return;
    if (this.validReviewPhaseDuration(this.f.finalStartDate.value.formatted, this.f.finalEndDate.value.formatted, 'Final end date should not be before start date.') == false) return;
    let period = <IPeriod>{
      periodId: this._selectedFinancialYear ? this._selectedFinancialYear.periodId : 0,
      period: this.f.nextfinancialYear.value,
      active: this.f.active.value,
      planCreationStartDate: this.f.planCreationStartDate.value.formatted,
      planCreationEndDate: this.f.planCreationEndDate.value.formatted,
      midTermReviewStartDate: this.f.midtermStartDate.value.formatted,
      midTermReviewEndDate: this.f.midtermEndDate.value.formatted,
      finalReviewStartDate: this.f.finalStartDate.value.formatted,
      finalReviewEndDate: this.f.finalEndDate.value.formatted
    };
    this.startLoading(1);
    this._financialYearService.saveFinancialYear(period)
      .subscribe({
        next: this.onFinancialYearSaved.bind(this),
        error: this.onFinancialYearSaveError.bind(this)
      });
  }

  onFinancialYearSaved(): void {
    this.stopLoading();
    this.setPopUpMessage(messageType.success, 'Financial year saved.');
    this.resetForm();
    this.getFinancialYears();
  }

  onFinancialYearSaveError(error: IMessage) {
    this.stopLoading();
    this._popUpMessage = error;
  }

  editFinancialYear(period: IPeriod): void {
    this._selectedFinancialYear = period;
    this._nextFinacialYear = period.period;
    this.f.nextfinancialYear.setValue(period.period);
    this.setDate(period.planCreationStartDate, this.f.planCreationStartDate);
    this.setDate(period.planCreationEndDate, this.f.planCreationEndDate);
    this.setDate(period.midTermReviewStartDate, this.f.midtermStartDate);
    this.setDate(period.midTermReviewEndDate, this.f.midtermEndDate);
    this.setDate(period.finalReviewStartDate, this.f.finalStartDate);
    this.setDate(period.finalReviewEndDate, this.f.finalEndDate);
    this.f.active.setValue(period.active);
    this.f.active.enable();
    this.f.dateAdded.setValue(period.dateAdded);
  }

  onNextFinancialYearChange(nextfinancialYear: string) {
    this.f.nextfinancialYear.setValue(nextfinancialYear);
    if (nextfinancialYear == null) {
      this.f.nextfinancialYear.setErrors({ required: true });
    }
  }

  closeModal() {
    this._popUpMessage = null;
    this._selectedFinancialYear = null;
    this.resetForm();
  }

  resetForm() {
    this.setNextFinancialYear();
    this._dateForm.reset();
    this.f.nextfinancialYear.setValue(null);
  }

  get f() { return this._dateForm.controls; }

  validReviewPhaseDuration(startDate: string, endDate: string, errorMessage: string): boolean {
    let start = new Date(startDate);
    let end = new Date(endDate);
    if (start > end) {
      this.setPopUpMessage(messageType.error, errorMessage);
      return false;
    }
    return true
  }

  setNextFinancialYear() {
    this._nextFinacialYear = `${new Date().getFullYear()}/${new Date().getFullYear() + 1}`;
  }

  onNewFinancialYear() {
    this.f.active.setValue(true);
    this.f.active.disable();
  }

  setDate(date: string, control: AbstractControl) {
    if (!date) return;
    let year = parseInt(date.substring(0, 4));
    let month = parseInt(date.substring(7, 5));
    let day = parseInt(date.substring(10, 8));
    let formattedMonth = month.toString().length == 1 ? "0" + month : month.toString();
    let formattedDay = day.toString().length == 1 ? "0" + day : day.toString();
    control.patchValue({
      date: {
        year: year,
        month: month,
        day: day
      },
      formatted: `${year}-${formattedMonth}-${formattedDay}`
    });

  }

  getFinancialYears(): void {
    this.startLoading(0);
    this._financialYearService.getFinancialYears()
      .subscribe({
        next: this.onFinancialYears.bind(this),
        error: this.onFinancialYearsError.bind(this)
      });
  }

  onFinancialYears(periods: IPeriod[]): void {
    this.stopLoading();
    this._financialYears = periods;
  }

  onFinancialYearsError(error: IMessage): void {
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

  setPopUpMessage(messageType: messageType, message: string): void {
    this._popUpMessage = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }
}
