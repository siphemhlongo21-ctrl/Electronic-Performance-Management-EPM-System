import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { IMyDpOptions } from 'mydatepicker';
import { BehaviorSubject } from 'rxjs';
import { ILearningPlan, IMessage, IReview, messageType, ReviewStatus } from 'src/app/core/models';
import { ReviewLearningPlanService } from './review-learning-plan.service';

@Component({
  selector: 'sd-review-learning-plan',
  templateUrl: './review-learning-plan.component.html',
  styleUrls: ['./review-learning-plan.component.css'],
  providers: [ReviewLearningPlanService]
})
export class ReviewLearningPlanComponent implements OnInit {
  @Output() message = new EventEmitter<IMessage>();
  @Output() learningPlans = new EventEmitter<ILearningPlan[]>();
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  @Input() canUpdateSubject = new BehaviorSubject<boolean>(false);
  _review: IReview = null;
  _learningPlans: ILearningPlan[] = null;
  _learningPlan: ILearningPlan = null;
  _learningPlanForm: FormGroup;
  _loading = false;
  _loadingIndex = null;
  _canUpdate = false;
  public myDatePickerOptions: IMyDpOptions = {
    // other options...
    dateFormat: 'yyyy-mm-dd',
    showTodayBtn: true,
    firstDayOfWeek: 'su',
    markCurrentDay: true,
    editableDateField: false
  };
  constructor(private _learningPlanService: ReviewLearningPlanService
    , private _fb: FormBuilder) { }

  ngOnInit(): void {
    this._learningPlanForm = this.initializeForm();
    this.reviewSubject.subscribe((review: IReview) => this.onSubscribeToReview(review));
    this.canUpdateSubject.subscribe((canUpdate: boolean) => this._canUpdate = canUpdate);
  }

  initializeForm(): FormGroup {
    return this._fb.group({
      skillsPerformance: [null, Validators.required],
      outcomeExpected: [null, Validators.required],
      trainingDevelopment: [null, Validators.required],
      modeOfdelivery: [null, Validators.required],
      startDate: [null, Validators.required],
      endDate: [null, Validators.required],
      opportunityCreated: [null, Validators.required],
      supportPerson: [null, Validators.required]
    });
  }

  get f() { return this._learningPlanForm.controls; }

  get canActionLearningPlan(): boolean {
    if (this._canUpdate
      && this._review
      && this._review.reviewStatusId < ReviewStatus.PendingFinalReview) return true;
    return false;
  }

  onSubscribeToReview(review: IReview): void {
    this._review = review;
    this._learningPlans = null;
    this.learningPlans.emit(null);
    if (this._review) this.getLearningPlans(this._review.reviewId);
  }

  saveLearningPlan(): void {
    if (this._review == null) return;
    if (this.validDuration(this.f.startDate.value.formatted, this.f.endDate.value.formatted) == false) return;
    this.message.emit(null);
    let learningPlan = <ILearningPlan>{
      skillsPerformanceGap: this.f.skillsPerformance.value,
      outcomeExpected: this.f.outcomeExpected.value,
      trainingDevelopmentActivity: this.f.trainingDevelopment.value,
      modeOfDelivery: this.f.modeOfdelivery.value,
      startDate: this.f.startDate.value.formatted,
      endDate: this.f.endDate.value.formatted,
      opportunityCreated: this.f.opportunityCreated.value,
      supportPerson: this.f.supportPerson.value,
      reviewId: this._review.reviewId,
      learningPlanId: this._learningPlan != null ? this._learningPlan.learningPlanId : 0
    }
    this.startSpinner(1);
    this._learningPlanService.save(learningPlan)
      .subscribe({
        next: this.onLearnigPlanSaved.bind(this),
        error: this.onCompetencySaveError.bind(this)
      });
  }

  validDuration(startDate: string, endDate: string): boolean {
    let start = new Date(startDate);
    let end = new Date(endDate);
    let today = new Date();
    today.setHours(0, 0, 0, 0);
    if (start > end) {
      this.setMessage(messageType.error, 'End date should not be before start date.');
      return false;
    }
    return true
  }

  onLearnigPlanSaved(): void {
    this.stopSpinner();
    this.setMessage(messageType.success, 'Learning plan saved.');
    this._learningPlan = null;
    this._learningPlanForm.reset();
    if (this._review) this.getLearningPlans(this._review.reviewId);
  }

  onCompetencySaveError(error: IMessage): void {
    this.stopSpinner();
    this.message.emit(error);
  }

  deleteLearningPlan(learningPlanId: number): void {
    if (!confirm('Are you sure you want to delete learning plan?')) return;
    this.startSpinner(2);
    this._learningPlanService.delete(learningPlanId)
      .subscribe({
        next: this.onLearningPlanDeleted.bind(this),
        error: this.onLearningPlanDeleteError.bind(this)
      });
  }

  onLearningPlanDeleted(): void {
    this.stopSpinner();
    this.setMessage(messageType.success, 'Learning plan deleted.');
    if (this._review) this.getLearningPlans(this._review.reviewId);
  }

  onLearningPlanDeleteError(error: IMessage): void {
    this.stopSpinner();
    this.message.emit(error);
  }

  getLearningPlans(reviewId: number): void {
    this.startSpinner(0);
    this._learningPlanService.getLearningPlans(reviewId)
      .subscribe({
        next: this.onLearningPlansRetrieved.bind(this),
        error: this.onLearningPlansRetrievalError.bind(this)
      });
  }

  onLearningPlansRetrieved(learningPlans: ILearningPlan[]): void {
    this.stopSpinner();
    this._learningPlans = learningPlans;
    this.learningPlans.next(this._learningPlans);
  }

  onLearningPlansRetrievalError(error: IMessage): void {
    this.stopSpinner();
    this.message.emit(error);
  }

  stopSpinner(): void {
    this._loadingIndex = null;
    this._loading = false;
  }

  startSpinner(loadingIndex: number): void {
    this._loadingIndex = loadingIndex;
    this._loading = true;
  }

  editLearningPlan(learningPlan: ILearningPlan): void {
    this._learningPlan = learningPlan;
    this.f.skillsPerformance.setValue(this._learningPlan.skillsPerformanceGap);
    this.f.outcomeExpected.setValue(this._learningPlan.outcomeExpected);
    this.f.trainingDevelopment.setValue(this._learningPlan.trainingDevelopmentActivity);
    this.f.modeOfdelivery.setValue(this._learningPlan.modeOfDelivery);
    this.setDate(this._learningPlan.startDate.toString(), this.f.startDate);
    this.setDate(this._learningPlan.endDate.toString(), this.f.endDate);
    this.f.opportunityCreated.setValue(this._learningPlan.opportunityCreated);
    this.f.supportPerson.setValue(this._learningPlan.supportPerson);
  }

  viewLearningPlan(learningPlan: ILearningPlan): void {
    this._learningPlan = learningPlan;
  }

  clear(): void {
    this._learningPlan = null;
    this._learningPlanForm.reset();
    this.stopSpinner();
  }

  setMessage(messageType: messageType, message: string): void {
    let msg = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
    this.message.emit(msg);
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
}
