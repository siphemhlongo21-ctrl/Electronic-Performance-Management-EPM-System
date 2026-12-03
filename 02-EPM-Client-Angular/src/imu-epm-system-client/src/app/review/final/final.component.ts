import { Component, OnInit, Output } from '@angular/core';
import { ActivatedRoute, Params } from '@angular/router';
import { BehaviorSubject, PartialObserver } from 'rxjs';
import { SigninService } from 'src/app/authentication/signin/signin.service';
import { ExceptionType, ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IMessage, IPeriod, IReview, IReviewException, IReviewFile, IReviewObjective, messageType, ReviewFileType, ReviewStage, ReviewStatus } from 'src/app/core/models';
import { EpmUser } from 'src/app/models';
import { ReviewService } from '../review.service';
import { FinalService } from './final.service';

@Component({
  selector: 'app-final',
  templateUrl: './final.component.html',
  styleUrls: ['./final.component.css'],
  providers: [ReviewService, FinalService]
})
export class FinalComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() managerSubject = new BehaviorSubject<IEmployee>(null);
  @Output() periodSubject = new BehaviorSubject<IPeriod>(null);
  @Output() employeeSubject = new BehaviorSubject<IEmployee>(null);
  @Output() reviewSubject = new BehaviorSubject<IReview>(null);
  @Output() objectiveSubject = new BehaviorSubject<IReviewObjective>(null);
  @Output() competenciesSubject = new BehaviorSubject<ICompetency[]>(null);
  @Output() learningPlansSubject = new BehaviorSubject<ILearningPlan[]>(null);
  @Output() canUpdateSubject = new BehaviorSubject<boolean>(false);
  @Output() clearModeratorSubject = new BehaviorSubject<boolean>(false);
  @Output() exceptionsSubject = new BehaviorSubject<IReviewException[]>(null);
  @Output() reviewStage: ReviewStage = ReviewStage.FinalReview;
  @Output() _moderatorSearchPrompt: string = 'Enter moderator service number.';
  private _user: EpmUser = null;
  private _employee: IEmployee = null;
  private _selectedModerator: IEmployee = null;
  @Output() _moderator: IEmployee = null;
  private _period: IPeriod = null;
  private _kpas: IKeyPerformanceArea[] = null;
  _review: IReview = null;
  private _objective: IReviewObjective = null;
  private _competencies: ICompetency[] = null;
  private _learningPlans: ILearningPlan[] = null;
  _loading = false;
  _loadingIndex = null;
  _approvalSent = false;
  private reviewParam = 'reviewId';
  _paramExist = false;
  private _exceptions: IReviewException[] = null;
  private _files: IReviewFile[] = null;
  constructor(private _reviewService: ReviewService
    , private _finalService: FinalService
    , private _signInService: SigninService
    , private _route: ActivatedRoute) { }

  ngOnInit() {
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

  get canShowModeratorTab(): boolean {
    if (this._finalService.allKpasScored(this._kpas)
      && this._finalService.evidenceUploaded(this._files)) return true;
    return false;
  }

  get canAssignModerator(): boolean {
    if (this._selectedModerator
      && this._review
      && !this._review.isLocked
      && this._review.reviewStatusId < ReviewStatus.PendingManagerModerationSignature) return true;
    return false;
  }

  get today(): Date {
    let today = new Date();
    today.setHours(0, 0, 0, 0);
    return today;
  }

  get canSendForApproval(): boolean {
    if (this.planComplete
      && this._employee.email != null
      && !this._approvalSent
      && this._review.reviewStatusId < ReviewStatus.PendingModeration
    ) return true;
    return false;
  }

  get planComplete(): boolean {
    if (!this._employee) return false;
    if (this._review != null
      && !this._review.isLocked
      && this._moderator != null
      && this._objective != null
      && this._competencies != null
      && this._competencies.length > 0
      && this._learningPlans != null
      && this._learningPlans.length > 0
      && this._files
      && this._files.filter(f => f.reviewFileTypeId == ReviewFileType.Evidence).length > 0
      && this._finalService.kpasInOrder(this._kpas)) return true;
    return false;
  }

  get showModerationApproval(): boolean {
    if (this._review != null
      && this._review.reviewStatusId > ReviewStatus.PendingManagerModerationSignature) return true;
    return false;
  }

  get showModerationaApprovalButton(): boolean {
    if (this.planComplete
      && this._review.reviewStatusId == ReviewStatus.PendingManagerModerationSignature) return true;
    return false;
  }

  get canUpdatePlan(): boolean {
    if (this._period != null
      && this._period.active == true
      && this._review != null && this._review.isLocked == false
      && this._review.reviewStatusId <= ReviewStatus.PendingModerationSignature
      && new Date(this._period.finalReviewStartDate) <= this.today && new Date(this._period.finalReviewEndDate) >= this.today
      ||
      this._period != null
      && this._period.active == true
      && this._review != null && this._review.isLocked == false
      && this._review.reviewStatusId <= ReviewStatus.PendingModerationSignature
      && this._exceptions != null && this._exceptions.filter(e => e.reviewExceptionTypeId == ExceptionType.AllowFinalReview).length > 0
    ) {
      this.canUpdateSubject.next(true);
      return true;
    }
    this.canUpdateSubject.next(false);
    return false;
  }

  approveModeration(): void {
    if (!confirm('Are you sure you want to accept moderation?')) return;
    this.startLoading(3);
    this._finalService.approveModeration(this._review.reviewId)
      .subscribe({
        next: this.onModerationApproved.bind(this),
        error: this.onModerationApprovalError.bind(this)
      });
  }

  onModerationApproved(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Moderation accepted.');
    this.getPlan(ReviewStage.Moderation);
  }

  onModerationApprovalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  sendPlanForApproval(): void {
    if (!confirm('Are you sure you want to send review for signature?')) return;
    this.startLoading(1);
    this._finalService.sendForSignature(this._review.reviewId)
      .subscribe({
        next: this.onPlanSentForApproval.bind(this),
        error: this.onPlanSentForApprovalError.bind(this)
      });
  }


  onPlanSentForApproval(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Review sent for signature.');
    this._approvalSent = true;
    this._review.reviewStatusId += 1;
    this.reviewSubject.next(this._review);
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
  onEmployee(employee: IEmployee): void {
    this._employee = employee;
    this.employeeSubject.next(employee);
    this.reviewSubject.next(null);
    this.getPlan(ReviewStage.FinalReview);
  }

  onPeriod(period: IPeriod): void {
    this._period = period;
    this.periodSubject.next(period);
    this.reviewSubject.next(null);
    this._employee = null;
    this.employeeSubject.next(null);
    this.getPlan(ReviewStage.FinalReview);
  }

  onModerator(moderator: IEmployee): void {
    if (!moderator) return;
    if (!moderator.isManager) {
      this.setMessage(messageType.error, 'Only employees who are managers/supervisors can be assigned as moderator.');
      return;
    }
    if (moderator.serviceNumber === this._review.managerServiceNumber) {
      this.setMessage(messageType.error, 'The selected person is marked as the employee\'s line manager / supervisor as such cannot be the moderator.');
      return;
    }
    if (this._employee.serviceNumber == moderator.serviceNumber) {
      this.setMessage(messageType.error, 'Employee cannot moderate his/her review.');
      return;
    }
    moderator.fullName = `${moderator.firstName} ${moderator.surname}`;
    this._selectedModerator = moderator;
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
      if (this._user.serviceNumber != review.managerServiceNumber) return;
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
    this._moderator = null;
    this._selectedModerator = null;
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
    this.getModerator(this._review.moderatorServiceNumber);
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

  assignModerator(): void {
    this._review.moderatorServiceNumber = this._selectedModerator.serviceNumber;
    this.startLoading(2);
    this._finalService.assignModerator(this._review)
      .subscribe({
        next: this.onModeratorAssigned.bind(this),
        error: this.onModeratorAssignmentError.bind(this)
      });
  }

  onModeratorAssigned(): void {
    this.stopLoading();
    this._selectedModerator = null;
    this.clearModeratorSubject.next(true);
    this.setMessage(messageType.success, 'Moderator assigned.');
    this.getModerator(this._review.moderatorServiceNumber);
  }

  onModeratorAssignmentError(error: IMessage): void {
    this._message = error;
    this.stopLoading();
  }

  getModerator(serviceNumber: string): void {
    if (!serviceNumber) return;
    this.startLoading(0);
    this._reviewService.getEmployee(serviceNumber)
      .subscribe({
        next: this.onModeratorFound.bind(this),
        error: this.onModeratorRetrievalError.bind(this)
      });
  }

  onModeratorFound(moderator: IEmployee): void {
    this.stopLoading();
    moderator.fullName = `${moderator.firstName} ${moderator.surname}`;
    this._moderator = moderator;
  }

  onModeratorRetrievalError(error: IMessage): void {
    this._message = error;
    this.stopLoading();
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
