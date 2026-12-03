import { Component, OnInit, Output } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { SigninService } from '../authentication/signin/signin.service';
import { ExceptionType, ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IMessage, IPeriod, IReview, IReviewDelegation, IReviewException, IReviewObjective, messageType, ReviewDelegationType, ReviewStage } from '../core/models';
import { EpmUser } from '../models';
import { PlanService } from './plan.service';
@Component({
  templateUrl: './plan.component.html',
  providers: [PlanService]
})
export class PlanComponent implements OnInit {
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
  _user: EpmUser = null;
  private _employee: IEmployee = null;
  private _manager: IEmployee = null;
  private _planManager: IEmployee = null;
  private _delegatee: IReviewDelegation = null;
  private _period: IPeriod = null;
  private _kpas: IKeyPerformanceArea[] = null;
  _review: IReview = null;
  private _objective: IReviewObjective = null;
  private _competencies: ICompetency[] = null;
  private _learningPlans: ILearningPlan[] = null;
  private _planDoesNotExist = false;
  _loading = false;
  _loadingIndex = null;
  _approvalSent = false;
  private _exceptions: IReviewException[] = null;
  constructor(private _planService: PlanService
    , private _signInService: SigninService) { }

  ngOnInit(): void {
    this._signInService.setUser();
  }
  ngAfterViewInit(): void {
    this._signInService.$user.subscribe({
      next: this.subscribeToUser.bind(this)
    });
  }
  subscribeToUser(user: EpmUser): void {
    this._user = user;
  }
  onManager(manager: IEmployee): void {
    this._manager = manager;
    if (this._manager && this._period) this.getDelegatee(this._manager.serviceNumber, this._period.periodId, 1);
    this.managerSubject.next(this._manager);
    this.getManagerExceptions();
  }

  onEmployee(employee: IEmployee): void {
    this._message = null;
    this._employee = employee;
    this.employeeSubject.next(this._employee);
    this.getPlan();
  }

  onPeriod(period: IPeriod): void {
    this._message = null;
    this._period = period;
    if (this._manager && this._period) this.getDelegatee(this._manager.serviceNumber, this._period.periodId, 1);
    this.periodSubject.next(this._period);
    this.getManagerExceptions();
    this.getPlan();
  }

  onReview(review: IReview): void {
    this._message = null;
    this._review = review;
    this.reviewSubject.next(this._review);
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

  onApproved(approved: boolean): void {
    if (!approved) return;
    this.getPlan();
  }

  get canUpdatePlan(): boolean {
    if (this._period != null
      && this._period.active == true
      && this._review != null && this._review.isLocked == false
      && new Date(this._period.planCreationStartDate) <= this.today && new Date(this._period.planCreationEndDate) >= this.today
      ||
      this._period != null
      && this._period.active == true
      && this._employee != null
      && this._review != null && this._review.isLocked == false
      && new Date(this._employee.dateEngaged) > new Date(this._period.planCreationEndDate)
      ||
      this._period != null
      && this._period.active == true
      && this._review != null && this._review.isLocked == false
      && this._exceptions != null && this._exceptions.filter(e => e.reviewExceptionTypeId == ExceptionType.AllowPlanCreationExistingEmployee).length > 0
    ) {
      this.canUpdateSubject.next(true);
      return true;
    }
    this.canUpdateSubject.next(false);
    return false;
  }

  get canCreatePlan(): boolean {
    if (this._employee != null
      && this._manager != null
      && this._period != null
      && this._planDoesNotExist == true
      && this._period.active == true
      && new Date(this._period.planCreationStartDate) <= this.today && new Date(this._period.planCreationEndDate) >= this.today
      && this._review == null
      ||
      this._employee != null
      && this._manager != null
      && this._period != null
      && this._period.active == true
      && this._planDoesNotExist == true
      && new Date(this._employee.dateEngaged) > new Date(this._period.planCreationEndDate)
      && this._review == null
      ||
      this._employee != null
      && this._manager != null
      && this._period != null
      && this._period.active == true
      && this._planDoesNotExist == true
      && this._exceptions != null && this._exceptions.filter(e => e.reviewExceptionTypeId == ExceptionType.AllowPlanCreationExistingEmployee).length > 0
      && this._review == null) return true;
    return false;
  }

  get today(): Date {
    let today = new Date();
    today.setHours(0, 0, 0, 0);
    return today;
  }

  get canTransferPlan(): boolean {
    if (this._review != null
      && this._objective != null
      && this._competencies != null
      && this._competencies.length > 0
      && this._learningPlans != null
      && this._learningPlans.length > 0) return true;
    return false;
  }

  get planComplete(): boolean {
    if (this._employee != null
      && this._review != null
      && this._objective != null
      && this._competencies != null
      && this._competencies.length > 0
      && this._learningPlans != null
      && this._learningPlans.length > 0
      && this.kpasInOrder(this._kpas)) return true;
    return false;
  }

  kpasInOrder(kpas: IKeyPerformanceArea[]): boolean {
    if (!kpas) return false;
    if (kpas.length < 2) return false;
    if (kpas.filter(k => k.weighting != null).map(k => { return k.weighting; }).reduce((a, b) => { return a + b }, 0) != 100) return false;
    for (let kpa of kpas) {
      if (!kpa.reviewIndicators
        || kpa.reviewIndicators.map(i => { return i.weighting }).reduce((a, b) => { return a + b; }, 0) != 100) return false;
    }
    return true;
  }

  sendPlanForApproval(): void {
    if (!confirm('Are you sure you have completed the plan?')) return;
    this._loading = true;
    this._loadingIndex = 1;
    this._planService.sendPlanForApproval(this._review.reviewId)
      .subscribe({
        next: this.onPlanSentForApproval.bind(this),
        error: this.onPlanSentForApprovalError.bind(this)
      });
  }

  onPlanSentForApproval(): void {
    this._loading = false;
    this._loadingIndex = null;
    this.setMessage(messageType.success, 'Plan sent for approval.');
    this._approvalSent = true;
  }

  onPlanSentForApprovalError(error: IMessage): void {
    this._loading = false;
    this._loadingIndex = null;
    this._message = error;
  }

  printPlan(): void {
    let url = this._planService.getPrintPlanUrl(this._review.reviewId);
    window.open(url, '_blank');
  }

  createPlan(): void {
    let plan = <IReview>{
      reviewId: 0,
      serviceNumber: this._employee.serviceNumber,
      managerServiceNumber: this._manager.serviceNumber,
      periodId: this._period.periodId,
    };
    this._message = null;
    this._loading = true;
    this._planService.createPlan(plan)
      .subscribe({
        next: this.onPlanCreated.bind(this),
        error: this.onPlanCreateError.bind(this)
      });
  }

  onPlanCreated(): void {
    this._loading = false;
    this.getPlan();
  }

  onPlanCreateError(error: IMessage): void {
    this._message = error;
    this._loading = false;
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

  getPlan(): void {
    if (!this._employee || !this._period) return;
    this._planDoesNotExist = false;
    this._loading = true;
    this._planManager = null;
    this._planService.getPlan(this._employee.serviceNumber, this._period.periodId, ReviewStage.PlanCreation)
      .subscribe({
        next: this.onPlanFound.bind(this),
        error: this.onPlanError.bind(this)
      });
  }

  onPlanFound(review: IReview): void {
    this._planDoesNotExist = false;
    this._review = review;
    this.getPlanManager(this._review);
  }

  getPlanManager(review: IReview): void {
    this._planService.getPlanManager(review.managerServiceNumber)
      .subscribe({
        next: this.onPlanManagerFound.bind(this),
        error: this.onGetPlanManagerError.bind(this)
      });
  }

  onPlanManagerFound(manager: IEmployee): void {
    this._planManager = manager;
    if (!this.isAuthorizedToViewPlan(this._review)) {
      this.reviewSubject.next(null);
      this.setMessage(messageType.error, `You are not authorized to view this plan.Only ${this._planManager.firstName} ${this._planManager.surname} is authorized to view plan.`);
      this._review = null;
      return;
    }
    this.reviewSubject.next(this._review);
  }
  onGetPlanManagerError(error: IMessage): void {
    if (error.statusCode == 404) error.message = 'The assigned manager for this plan is not found.';
    this._planManager = null;
    this._message = error;
    this._review = null;
    this.reviewSubject.next(null);

  }
  isAuthorizedToViewPlan(review: IReview): boolean {
    if (review.managerServiceNumber == this._manager.serviceNumber) return true;
    if (this._delegatee && this._user && this._user.serviceNumber == this._delegatee.delegateeServiceNumber) return true;
    return false;
  }

  onPlanError(error: IMessage): void {
    this._planDoesNotExist = false;
    if (error.statusCode == 404) {
      this._review = null;
      this._planDoesNotExist = true;
      this.reviewSubject.next(null);
      return;
    }
  }

  getDelegatee(managerServiceNumber: string, reviewPeriodId: number, reviewDelegationTypeId: ReviewDelegationType): void {
    this._planService.getDelegatee(managerServiceNumber, reviewPeriodId, reviewDelegationTypeId)
      .subscribe({
        next: this.onDelegateeRetrieved.bind(this),
        error: this.onGettingDelagateError.bind(this)
      });
  }

  onDelegateeRetrieved(delegatee: IReviewDelegation): void {
    this._delegatee = delegatee;
  }
  onGettingDelagateError(error: IMessage): void {
    this._message = error;
  }

  getManagerExceptions(): void {
    if (!this._manager || !this._period) return;
    this._planService.getManagerExceptions(this._manager.serviceNumber, this._period.periodId)
      .subscribe({
        next: this.onSubscribeToExceptions.bind(this),
        error: this.onExceptionsError.bind(this)
      });
  }

  onSubscribeToExceptions(exceptions: IReviewException[]): void {
    this._exceptions = exceptions;
    this.exceptionsSubject.next(this._exceptions);
  }

  onExceptionsError(error: IMessage): void {
    this._exceptions = null;
    this.exceptionsSubject.next(this._exceptions);
  }

}
