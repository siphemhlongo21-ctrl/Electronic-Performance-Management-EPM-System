import { Component, OnDestroy, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { EpmUser } from 'src/app/models';
import { ActivatedRoute } from '@angular/router';
import { PlanApprovalService } from './plan-approval.service';
import { SigninService } from 'src/app/authentication/signin/signin.service';
import { Subscription } from 'rxjs';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IMessage, IReview, IReviewApproval, IReviewObjective, messageType, ReviewStatus } from 'src/app/core/models';

@Component({
  templateUrl: "plan-approval.component.html",
  providers: [PlanApprovalService]
})

export class PlanApprovalComponent implements OnInit, OnDestroy {
  @Output() _message: IMessage = null;
  @Output() _popUpMessage: IMessage = null;
  _user: EpmUser = null;
  userSubscription: Subscription;
  _keyPerformanceAreas: IKeyPerformanceArea[];
  _objective: IReviewObjective;
  _competencies: ICompetency[];
  _learningPlans: ILearningPlan[];
  _selectedlearningPlan: ILearningPlan = null;
  _review: IReview = null;
  _reviewId = 0;
  _loading = false;
  _loadingIndex = null;
  _approvalFormGroup: FormGroup;
  _totalWeighting = 0;
  _hideAction = true;
  _isMyPlan = true;
  _isLocked = false;
  _planFound = false;
  _canBeApproved = true;
  constructor(private _approvalService: PlanApprovalService
    , private _signInService: SigninService
    , private formBuilder: FormBuilder
    , private route: ActivatedRoute) { }

  ngOnInit() {
    this._approvalFormGroup = this.initializeRejectionForm();
    this.userSubscription = this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
      if (this._user) this.employeeHasEmail(this._user.serviceNumber);
    });
    this._signInService.setUser();
    this.route.params.subscribe(params => {
      if (params["planId"]) {
        this._reviewId = params["planId"];
      } else {
        this._reviewId = 0;
      }
    });
  }


  ngOnDestroy(): void {
    if (this.userSubscription) this.userSubscription.unsubscribe();
  }

  initializeRejectionForm(): FormGroup {
    return this.formBuilder.group({
      rejectionComment: [null, Validators.required]
    });
  }

  startLoading(loadingIndex: number): void {
    this._loading = true;
    this._loadingIndex = loadingIndex;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }

  setPopUpMessage(messageType: messageType, message: string): void {
    this._popUpMessage = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }


  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  employeeHasEmail(serviceNumber: string) {
    this.startLoading(0);
    this._approvalService.getEmployee(serviceNumber)
      .subscribe({
        next: this.onEmployeeHasEmail.bind(this)
      });
  }

  onEmployeeHasEmail(employee: IEmployee): void {
    this.stopLoading();
    if (!employee.email || employee.email == '') {
      this.setMessage(messageType.error, 'Your email address is not captured on DRL. Please request HR Systems team to capture it before you continue.');
      return;
    }
    this.inspectPlan(this._reviewId);
    if (this._reviewId > 0) {
      this.getReviewObjectives(this._reviewId);
      this.getKeyPerfomanceAreas(this._reviewId);
      this.getCompetencies(this._reviewId);
      this.getLearningPlans(this._reviewId);
    }
  }

  get canShowPrint(): boolean {
    if (this._review
      && this._competencies
      && this._competencies.length > 0
      && this._objective
      && this._learningPlans
      && this._learningPlans.length > 0
      && this._keyPerformanceAreas
      && this._keyPerformanceAreas.length > 0) return true;
    return false;
  }

  get canRejectPlan(): boolean {
    if (this._review
      && this._approvalFormGroup.valid) return true;
    return false;
  }

  get planLocked(): boolean {
    return this._review && this._review.isLocked;
  }

  get canBeApproved(): boolean {
    if (this._review && !this._review.isLocked && this._review.reviewStatusId == ReviewStatus.PendingApproval) return true;
    return false;
  }

  rejectPlan() {
    this._message = null;
    let reviewApproval = <IReviewApproval>{
      reviewId: this._review.reviewId,
      approverServiceNumber: this._user.serviceNumber,
      approved: false,
      comment: this.f.rejectionComment.value,
      reviewStatusId: this._review.reviewStatusId,
    };
    this.startLoading(2);
    this._approvalService.rejectPlan(reviewApproval).subscribe({
      next: this.onReviewRejection.bind(this),
      error: this.onReviewRejectionError.bind(this)
    });
  }

  onReviewRejection(): void {
    this.stopLoading();
    this.setPopUpMessage(messageType.success, 'Plan rejected.');
    this.f.rejectionComment.reset();
  }

  onReviewRejectionError(error: IMessage): void {
    this.stopLoading();
    this._popUpMessage = error;
  }

  inspectPlan(reviewId: number) {
    if (!reviewId || reviewId <= 0) {
      this._isMyPlan = false;
      this._hideAction = true;
      return;
    }
    this.startLoading(0);
    this._approvalService.getPlan(reviewId)
      .subscribe({
        next: this.onReviewRetrieved.bind(this),
        error: this.onReviewRetrievalError.bind(this)
      });

  }

  onReviewRetrieved(review: IReview): void {
    this.stopLoading();
    this._review = review;
    this._isLocked = review.isLocked;
    this._planFound = true;
    this._isMyPlan = review.serviceNumber == this._user.serviceNumber ? true : false;
    if (this._isMyPlan && !this._isLocked) {
      this._hideAction = false;
      if (review.reviewStatusId != ReviewStatus.PendingApproval) {
        this._canBeApproved = false;
      }
    }
  }

  onReviewRetrievalError(error: IMessage): void {
    this.stopLoading();
    if (error.statusCode == 404) {
      this._planFound = false;
      this._hideAction = true;
      this.setMessage(messageType.error, 'Plan not found.');
      return;
    }
    this._message = error;
  }

  approvePlan() {
    this._message = null;
    this.startLoading(1);
    this._approvalService.approvePlan(this._review.reviewId).subscribe(
      {
        next: this.onPlanApproved.bind(this),
        error: this.onPlanApprovalError.bind(this)
      });
  }

  onPlanApproved(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Plan approved.');
    this._hideAction = true;
  }

  onPlanApprovalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  get f() { return this._approvalFormGroup.controls; }

  getKeyPerfomanceAreas(reviewId: number) {
    this.startLoading(0);
    this._approvalService.getKeyPerfomanceAreas(reviewId)
      .subscribe({
        next: this.onRetrivedKPAs.bind(this),
        error: this.onRetriveKPAError.bind(this)
      });
  }

  onRetrivedKPAs(kpas: IKeyPerformanceArea[]): void {
    this.stopLoading();
    this._keyPerformanceAreas = kpas;
    this._totalWeighting = 0;
    this._keyPerformanceAreas.forEach(kpa => {
      if (kpa.weighting) {
        this._totalWeighting += kpa.weighting;
      }
    });
  }

  onRetriveKPAError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getCompetencies(reviewId: number): void {
    this.startLoading(0);
    this._approvalService.getCompetencies(reviewId)
      .subscribe({
        next: this.onCompetenciesRetrieved.bind(this),
        error: this.onCompetenciesRetrievalError.bind(this)
      });
  }

  onCompetenciesRetrieved(competencies: ICompetency[]): void {
    this.stopLoading();
    this._competencies = competencies;
  }

  onCompetenciesRetrievalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getReviewObjectives(reviewId: number) {
    this.startLoading(0);
    this._approvalService.getReviewObjective(reviewId)
      .subscribe({
        next: this.onObjectivesFound.bind(this),
        error: this.onObjectivesNotFound.bind(this)
      });
  }

  onObjectivesFound(objective: IReviewObjective): void {
    this.stopLoading();
    this._objective = objective
  }

  onObjectivesNotFound(error: IMessage): void {
    this.stopLoading();
    this._objective = null;
    if (error.statusCode == 404) {
      this.setMessage(messageType.error, 'Objectives not found.');
      return;
    }
    this._message = error;
  }

  getLearningPlans(reviewId: number): void {
    this.startLoading(0);
    this._approvalService.getLearningPlans(reviewId)
      .subscribe({
        next: this.onLearningPlansRetrieved.bind(this),
        error: this.onLearningPlansRetrievalError.bind(this)
      });
  }

  onLearningPlansRetrieved(learningPlans: ILearningPlan[]): void {
    this.stopLoading();
    this._learningPlans = learningPlans;
  }

  onLearningPlansRetrievalError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  viewLearningPlan(learningPlan: ILearningPlan) {
    this._selectedlearningPlan = learningPlan;
  }

  printPlan(): void {
    let url = this._approvalService.getPrintLink(this._reviewId);
    window.open(url, '_blank');
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }

}
