import { Component, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Params } from '@angular/router';
import { BehaviorSubject, PartialObserver } from 'rxjs';
import { SigninService } from 'src/app/authentication/signin/signin.service';
import { ExceptionType, ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IMessage, IPeriod, IReview, IReviewException, IReviewFile, IReviewObjective, messageType, ReviewFileType, ReviewStage, ReviewStatus } from 'src/app/core/models';
import { EpmUser } from 'src/app/models';
import { ReviewService } from '../review.service';
import { ModerationService } from './moderation.service';

@Component({
  selector: 'app-moderation',
  templateUrl: './moderation.component.html',
  styleUrls: ['./moderation.component.css'],
  providers: [ReviewService, ModerationService]
})
export class ModerationComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() _popUpMessage: IMessage = null;
  @Output() managerSubject = new BehaviorSubject<IEmployee>(null);
  @Output() periodSubject = new BehaviorSubject<IPeriod>(null);
  @Output() employeeSubject = new BehaviorSubject<IEmployee>(null);
  @Output() reviewSubject = new BehaviorSubject<IReview>(null);
  @Output() canUpdateSubject = new BehaviorSubject<boolean>(false);
  @Output() exceptionsSubject = new BehaviorSubject<IReviewException[]>(null);
  @Output() reviewStage: ReviewStage = ReviewStage.Moderation;
  private _user: EpmUser = null;
  private _employee: IEmployee = null;
  @Output() _moderator: IEmployee = null;
  private _period: IPeriod = null;
  private _kpas: IKeyPerformanceArea[] = null;
  _review: IReview = null;
  private _files: IReviewFile[] = null;
  _evidenceForm: FormGroup;
  _loading = false;
  _loadingIndex = null;
  _approvalSent = false;
  private reviewParam = 'reviewId';
  _paramExist = false;
  private _exceptions: IReviewException[] = null;
  constructor(private _reviewService: ReviewService
    , private _moderationService: ModerationService
    , private _signInService: SigninService
    , private _fb: FormBuilder
    , private _route: ActivatedRoute) { }

  ngOnInit() {
    this._evidenceForm = this.initializeEvidenceForm();
    this._signInService.setUser();
    this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
    });
    this.subscribeToParameters();
  }

  subscribeToParameters(): void {
    this._route.params.subscribe((params: PartialObserver<Params>) => {
      if (params[this.reviewParam] && typeof params[this.reviewParam] != undefined) this.getReview(params[this.reviewParam]);
    });
  }

  initializeEvidenceForm(): FormGroup {
    return this._fb.group({
      request: [null, Validators.required]
    });
  }

  get f() { return this._evidenceForm.controls; }

  get planComplete(): boolean {
    if (!this._employee) return false;
    if (this._review != null
      && !this._review.isLocked
      && this._files
      && this._files.filter(f => f.reviewFileTypeId == ReviewFileType.Evidence).length > 0
      && this._reviewService.kpasInOrder(this._kpas)) return true;
    return false;
  }

  get today(): Date {
    let today = new Date();
    today.setHours(0, 0, 0, 0);
    return today;
  }

  get canUpdatePlan(): boolean {
    if (this._period != null
      && this._period.active == true
      && this._review != null && this._review.isLocked == false
      && this._review.reviewStatusId < ReviewStatus.PendingModerationSignature
      && new Date(this._period.finalReviewStartDate) <= this.today && new Date(this._period.finalReviewEndDate) >= this.today
      ||
      this._period != null
      && this._period.active == true
      && this._review != null && this._review.isLocked == false
      && this._review.reviewStatusId < ReviewStatus.PendingModerationSignature
      && this._exceptions != null && this._exceptions.filter(e => e.reviewExceptionTypeId == ExceptionType.AllowFinalReview).length > 0
    ) {
      this.canUpdateSubject.next(true);
      return true;
    }
    this.canUpdateSubject.next(false);
    return false;
  }

  get canRequestEvidence(): boolean {
    if (this.planComplete
      && this.canUpdatePlan
      && this._review.reviewStatusId > ReviewStatus.PendingFinalSignature
      && this._review.reviewStatusId < ReviewStatus.PendingModerationSignature) return true;
    return false;
  }

  get canSendForSignature(): boolean {
    if (this.planComplete
      && this._review.reviewStatusId < ReviewStatus.PendingModerationSignature
      && this._review.reviewStatusId > ReviewStatus.PendingFinalSignature
      && this.canUpdatePlan) return true;
    return false;
  }

  sendForSignature(): void {
    if (!confirm('Are you sure you want to send review for manager/supervisor sign off?')) return;
    this.startLoading(1);
    this._moderationService.sendForSignature(this._review.reviewId)
      .subscribe({
        next: this.onSentForSignature.bind(this),
        error: this.onSendForSignatureError.bind(this)
      });
  }

  onSentForSignature(): void {
    this.stopLoading();
    this._approvalSent = true;
    this.setMessage(messageType.success, 'Review sent for manager/supervisor signature.');
  }

  onSendForSignatureError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  requestEvidence(): void {
    this.startLoading(2);
    this._moderationService.requestEvidence(this._review.reviewId, this.f.request.value)
      .subscribe({
        next: this.onRequestEvidenceSuccess.bind(this),
        error: this.onRequestEvidenceError.bind(this)
      });
  }

  onRequestEvidenceSuccess(): void {
    this.stopLoading();
    this._evidenceForm.reset();
    this.setPopUpMessage(messageType.success, 'Request sent.');
  }

  onRequestEvidenceError(error: IMessage): void {
    this.stopLoading();
    this._popUpMessage = error;
  }

  closeRequestPopUp(): void {
    this._evidenceForm.reset();
    this._popUpMessage = null;
  }

  onPeriod(period: IPeriod): void {
    this._period = period;
    this.periodSubject.next(period);
    this.getPlan(ReviewStage.Moderation);
  }

  getReview(reviewId: number): void {
    this.startLoading(0);
    this._reviewService.getReview(reviewId)
      .subscribe({
        next: this.onReviewFound.bind(this),
        error: this.onReviewError.bind(this)
      });
  }

  onReviewFound(review: IReview): void {
    this.stopLoading();
    this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
      if (!this._user) return;
      this._paramExist = true;
      this.getPeriod(review.periodId);
      this.getEmployee(review.serviceNumber);
    });
  }

  onReviewError(error: IMessage): void {
    this.stopLoading();
    if (error.statusCode == 404) {
      this.setMessage(messageType.error, 'Review not found.');
      return;
    }
    this._message = error;
  }

  getEmployee(serviceNumber: string): void {
    this.startLoading(0);
    this._reviewService.getEmployee(serviceNumber)
      .subscribe({
        next: this.onEmployee.bind(this),
        error: this.onEmployeeError.bind(this)
      });
  }

  onEmployeeError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getPeriod(periodId: number): void {
    this.startLoading(0);
    this._reviewService.getPeriod(periodId)
      .subscribe({
        next: this.onPeriod.bind(this),
        error: this.onPeriodError.bind(this)
      });
  }

  onPeriodError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getPlan(reviewStage: ReviewStage): void {
    if (!this._employee || !this._period) return;
    this.startLoading(0);
    this._reviewService.getPlan(this._employee.serviceNumber, this._period.periodId, reviewStage)
      .subscribe({
        next: this.onPlanFound.bind(this),
        error: this.onPlanError.bind(this)
      });
  }

  onPlanFound(review: IReview): void {
    this.stopLoading();
    this._review = review;
    this.reviewSubject.next(this._review);
    this.getManagerExceptions();
  }

  onPlanError(error: IMessage): void {
    this.stopLoading();
    if (error.statusCode == 404) {
      this._review = null;
      this.reviewSubject.next(null);
      this.setMessage(messageType.information, 'Review does not exists.');
      return;
    }
  }

  onEmployee(employee: IEmployee): void {
    this._employee = employee;
    this.employeeSubject.next(employee);
    this.getPlan(ReviewStage.Moderation);
  }

  getManagerExceptions(): void {
    if (!this._review) return;
    this.startLoading(0);
    this._reviewService.getManagerExceptions(this._review.managerServiceNumber, this._review.periodId)
      .subscribe({
        next: this.onSubscribeToExceptions.bind(this),
        error: this.onExceptionsError.bind(this)
      });
  }

  onSubscribeToExceptions(exceptions: IReviewException[]): void {
    this.stopLoading();
    this._exceptions = exceptions;
    this.exceptionsSubject.next(this._exceptions);
  }

  onExceptionsError(error: IMessage): void {
    this._exceptions = null;
    this.exceptionsSubject.next(null);
  }

  startLoading(index: number): void {
    this._loading = true;
    this._loadingIndex = index;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }

  printPlan(): void {
    let url = this._reviewService.getPrintPlanUrl(this._review.reviewId);
    window.open(url, '_blank');
  }

  onReview(review: IReview): void {
    this._review = review;
    this.reviewSubject.next(review);
  }

  onUploadedFiles(files: IReviewFile[]): void {
    this._files = files;
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }

  onKpas(kpas: IKeyPerformanceArea[]): void {
    this._kpas = kpas;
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
