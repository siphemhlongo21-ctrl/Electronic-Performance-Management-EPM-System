import { Component, OnInit, Output } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { SigninService } from 'src/app/authentication/signin/signin.service';
import { ExceptionType, ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IMessage, IPeriod, IReview, IReviewException, IReviewFile, IReviewObjective, messageType, ReviewFileType, ReviewStage } from 'src/app/core/models';
import { EpmUser } from 'src/app/models';
import { ReviewService } from '../review.service';
import { MidtermService } from './midterm.service';

@Component({
  selector: 'app-midterm',
  templateUrl: './midterm.component.html',
  styleUrls: ['./midterm.component.css'],
  providers: [ReviewService, MidtermService]
})
export class MidtermComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() managerSubject = new BehaviorSubject<IEmployee>(null);
  @Output() periodSubject = new BehaviorSubject<IPeriod>(null);
  @Output() employeeSubject = new BehaviorSubject<IEmployee>(null);
  @Output() reviewSubject = new BehaviorSubject<IReview>(null);
  @Output() objectiveSubject = new BehaviorSubject<IReviewObjective>(null);
  @Output() competenciesSubject = new BehaviorSubject<ICompetency[]>(null);
  @Output() learningPlansSubject = new BehaviorSubject<ILearningPlan[]>(null);
  @Output() canUpdateSubject = new BehaviorSubject<boolean>(false);
  @Output() exceptionsSubject = new BehaviorSubject<IReviewException[]>(null);
  @Output() reviewStage: ReviewStage = ReviewStage.Midterm;
  private _employee: IEmployee = null;
  private _period: IPeriod = null;
  private _kpas: IKeyPerformanceArea[] = null;
  _review: IReview = null;
  private _objective: IReviewObjective = null;
  private _competencies: ICompetency[] = null;
  private _learningPlans: ILearningPlan[] = null;
  _loading = false;
  _loadingIndex = null;
  _approvalSent = false;
  private _exceptions: IReviewException[] = null;
  private _files: IReviewFile[] = null;
  constructor(private _reviewService: ReviewService
    , private _midtermService: MidtermService) { }

  ngOnInit() {
  }

  get today(): Date {
    let today = new Date();
    today.setHours(0, 0, 0, 0);
    return today;
  }

  get planComplete(): boolean {
    if (!this._employee) return false;
    if (this._reviewService.coachingReportRequired(this._employee.taskGrade)) {
      if (this._review != null
        && this._objective != null
        && this._competencies != null
        && this._competencies.length > 0
        && this._learningPlans != null
        && this._learningPlans.length > 0
        && this._files
        && this._files.filter(f => f.reviewFileTypeId == ReviewFileType.CoachingReport).length > 0
        && this._reviewService.kpasInOrder(this._kpas)) return true;
    } else {
      if (this._review != null
        && this._objective != null
        && this._competencies != null
        && this._competencies.length > 0
        && this._learningPlans != null
        && this._learningPlans.length > 0
        && this._reviewService.kpasInOrder(this._kpas)) return true;
    }
    return false;
  }

  get canUpdatePlan(): boolean {
    if (this._period != null
      && this._period.active == true
      && this._review != null && this._review.isLocked == false
      && new Date(this._period.midTermReviewStartDate) <= this.today && new Date(this._period.midTermReviewEndDate) >= this.today
      ||
      this._period != null
      && this._period.active == true
      && this._employee != null
      && this._review != null && this._review.isLocked == false
      && new Date(this._employee.dateEngaged) > new Date(this._period.midTermReviewEndDate)
      ||
      this._period != null
      && this._period.active == true
      && this._review != null && this._review.isLocked == false
      && this._exceptions != null && this._exceptions.filter(e => e.reviewExceptionTypeId == ExceptionType.AllowMidTermReview).length > 0
    ) {
      this.canUpdateSubject.next(true);
      return true;
    }
    this.canUpdateSubject.next(false);
    return false;
  }

  get coachingReportRequired(): boolean {
    if (!this._employee) return false;
    return this._reviewService.coachingReportRequired(this._employee.taskGrade);
  }

  sendPlanForApproval(): void {
    if (!confirm('Are you sure you have completed the review?')) return;
    this.startLoading(1);
    this._midtermService.sendPlanForApproval(this._review.reviewId)
      .subscribe({
        next: this.onPlanSentForApproval.bind(this),
        error: this.onPlanSentForApprovalError.bind(this)
      });
  }

  onPlanSentForApproval(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Review sent for approval.');
    this._approvalSent = true;
  }

  onPlanSentForApprovalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  printPlan(): void {
    let url = this._reviewService.getPrintPlanUrl(this._review.reviewId);
    window.open(url, '_blank');
  }

  onApproved(approved: boolean): void {
    if (!approved) return;
    this.getPlan();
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
  onEmployee(employee: IEmployee): void {
    this._employee = employee;
    this.employeeSubject.next(employee);
    this.reviewSubject.next(null);
    this.getPlan();
  }

  onPeriod(period: IPeriod): void {
    this._period = period;
    this.periodSubject.next(period);
    this.reviewSubject.next(null);
    this._employee = null;
    this.employeeSubject.next(null);
    this.getPlan();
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

  onObjective(objective: IReviewObjective): void {
    this._objective = objective;
    this.objectiveSubject.next(this._objective);
  }

  onCompetencies(competencies: ICompetency[]): void {
    this._competencies = competencies;
    this.competenciesSubject.next(this._competencies);
  }

  onLearningPlans(learningPlans: ILearningPlan[]): void {
    this._learningPlans = learningPlans;
    this.learningPlansSubject.next(this._learningPlans);
  }

  onKpas(kpas: IKeyPerformanceArea[]): void {
    this._kpas = kpas;
  }

  getPlan(): void {
    if (!this._employee || !this._period) return;
    this.startLoading(0);
    this._reviewService.getPlan(this._employee.serviceNumber, this._period.periodId, ReviewStage.Midterm)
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

  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  startLoading(index: number): void {
    this._loading = true;
    this._loadingIndex = index;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }
}
