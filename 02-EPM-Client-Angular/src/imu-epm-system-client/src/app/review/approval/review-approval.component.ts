import { Component, OnInit, Output, ViewChild } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormGroup, Validators, FormBuilder } from '@angular/forms';
import { EpmUser } from 'src/app/models';
import { reviewType } from 'src/app/models/enums';
import { formatedDate } from 'src/app/helpers/formatHelper'
import { ReviewApprovalService } from './review-approval.service';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IMessage, IPlanCompleteResult, IReview, IReviewApproval, IReviewFile, IReviewObjective, messageType, ReviewFileType, ReviewStatus, ReviewTypeEnum } from 'src/app/core/models';
import { DataTableDirective } from 'angular-datatables';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { SigninService } from 'src/app/authentication/signin/signin.service';


@Component({
  templateUrl: 'review-approval.component.html',
  providers: [ReviewApprovalService]
})

export class ReviewApprovalComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() _popUpMessage: IMessage = null;
  _loading = false;
  _loadingIndex = null;
  _keyPerformanceAreas: IKeyPerformanceArea[] = null;
  _objective: IReviewObjective = null;
  _competencies: ICompetency[] = null;
  _learningPlans: ILearningPlan[] = null;
  _selectedlearningPlan: ILearningPlan = null;
  _review: IReview = null;
  _approvalFormGroup: FormGroup;
  private _reviewParam = 'reviewId';
  private _reviewTypeParam = 'reviewType';
  _dtOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;
  _reviewType = ReviewTypeEnum.MidtermReview;
  private _user: EpmUser = null;
  private _planComplete = false;
  _uploadedFiles: IReviewFile[] = null;
  _totalWeighting = 0;
  _totalMidtermScore = 0;
  _totalMidtermWeightedScore = 0;
  _totalFinalScore = 0;
  _totalFinalWeightedScore = 0;
  constructor(private _approvalService: ReviewApprovalService
    , private _signInService: SigninService
    , private route: ActivatedRoute
    , private _fb: FormBuilder
  ) { }

  ngOnInit() {
    this._approvalFormGroup = this.initializeApprovalForm();
    this.setupDataTable();
    this._signInService.setUser();
    this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
      if (this._user) this.subscribeToRouteParameters();
    });
  }

  subscribeToRouteParameters(): void {
    this.route.params.subscribe(params => {
      this._reviewType = reviewType.midTermReview;
      if (params[this._reviewParam] && params[this._reviewParam] != typeof undefined) {
        this.getReview(params[this._reviewParam]);
      }
      if (params[this._reviewTypeParam] && params[this._reviewTypeParam] != typeof undefined) this._reviewType = params[this._reviewTypeParam];
    });
  }

  initializeApprovalForm(): FormGroup {
    return this._fb.group({
      rejectionComment: [null, Validators.required]
    });
  }

  checkIfPlanIsComplete(reviewId: number, reviewType: ReviewTypeEnum): void {
    this._planComplete = false;
    this.startLoading(0);
    this._approvalService.completeReview(reviewId, reviewType)
      .subscribe({
        next: this.onPlanComplete.bind(this),
        error: this.onPlanCompleteError.bind(this)
      });
  }

  onPlanComplete(result: IPlanCompleteResult): void {
    this.stopLoading();
    this._planComplete = result.complete
    if (!result.complete) {
      this.setMessages(messageType.error, result.issues);
    }
  }

  onPlanCompleteError(error: IMessage): void {
    this.stopLoading();
    this._planComplete = false;
    this._message = error;
  }

  get canRejectPlan(): boolean {
    if (this._review
      && this._approvalFormGroup.valid) return true;
    return false;
  }

  rejectPlan() {
    this._message = null;
    let reviewApproval = <IReviewApproval>{
      reviewId: this._review.reviewId,
      approverServiceNumber: this._user.serviceNumber,
      approved: false,
      comment: this.f.rejectionComment.value,
      reviewStatusId: this._review.reviewStatusId
    };
    this.startLoading(1);
    this._approvalService.rejectPlan(reviewApproval)
      .subscribe({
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

  getReview(reviewId: number): void {
    this.clearPlan();
    this.startLoading(0);
    this._approvalService.getReview(reviewId)
      .subscribe({
        next: this.onReviewRetrieved.bind(this),
        error: this.onReviewRetrievalError.bind(this)
      });
  }

  onReviewRetrieved(review: IReview): void {
    this.stopLoading();
    this.clearPlan();
    this._review = review;
    if (this._review.serviceNumber != this._user.serviceNumber) {
      this.setMessage(messageType.error, 'You are not authorized to view plan.');
      return;
    }
    this.checkIfPlanIsComplete(this._review.reviewId, this._reviewType);
    this.getReviewObjectives(this._review.reviewId);
    this.getKeyPerfomanceAreas(this._review.reviewId);
    this.refreshFiles();
    this.getCompetencies(this._review.reviewId);
    this.getLearningPlans(this._review.reviewId);
  }

  onReviewRetrievalError(error: IMessage): void {
    this.stopLoading();
    this.clearPlan();
    if (error.statusCode == 404) {
      this.setMessage(messageType.error, 'Review could not be found.');
      return;
    }
    this._message = error;
  }

  get planLocked(): boolean {
    return this._review && this._review.isLocked;
  }

  get canBeApproved(): boolean {
    if (!this._planComplete) return false;
    if (this._review && !this._review.isLocked && this._review.reviewStatusId == ReviewStatus.PendingMidTermSignature
      || this._review && !this._review.isLocked && this._review.reviewStatusId == ReviewStatus.PendingFinalSignature
      || this._review && !this._review.isLocked && this._review.reviewStatusId == ReviewStatus.PendingModerationSignature) return true;
    return false;
  }

  get showPrint(): boolean {
    if (!this._planComplete) return false;
    return this._review != null;
  }

  clearPlan() {
    this._keyPerformanceAreas = null;
    this._objective = null;
    this._competencies = null;
    this._learningPlans = null;
    this._selectedlearningPlan = null;
    this._uploadedFiles = null;
    this._review = null;
    this._totalFinalScore = 0;
    this._totalMidtermScore = 0;
    this._totalWeighting = 0;
  }

  closeRejectionPopUp(): void {
    this._approvalFormGroup.reset();
    this._popUpMessage = null;
  }

  signOffPlan(): void {
    this._message = null;
    let approval = {
      reviewId: this._review.reviewId,
      serviceNumber: this._user.serviceNumber
    };
    this.startLoading(2);
    this._approvalService.approvePlan(approval)
      .subscribe({
        next: this.onReviewSignedOff.bind(this),
        error: this.onReviewSignOffError.bind(this)
      });
  }

  onReviewSignedOff(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Review signed.');
    this._planComplete = false;
    this.getReview(this._review.reviewId);
  }

  onReviewSignOffError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
    this._planComplete = false;
    this.getReview(this._review.reviewId);
  }

  get f() { return this._approvalFormGroup.controls; }

  getKeyPerfomanceAreas(reviewId: number) {
    this.startLoading(0);
    this._approvalService.getKeyPerformanceAreas(reviewId)
      .subscribe({
        next: this.onRetrivedKPAs.bind(this),
        error: this.onRetriveKPAError.bind(this)
      });
  }

  onRetrivedKPAs(kpas: IKeyPerformanceArea[]): void {
    this.stopLoading();
    this.clearTotals();
    this._keyPerformanceAreas = kpas;
    this._keyPerformanceAreas.forEach(kpa => {
      kpa.reviewIndicators.forEach(kpi => {
        if (kpi.midTermWeightedScore) this._totalMidtermScore += kpi.midTermWeightedScore;
        if (kpi.finalWeightedScore) this._totalFinalScore += kpi.finalWeightedScore;
      });
      this._totalWeighting += kpa.weighting;
    });
    this._totalMidtermScore = Math.round(this._totalMidtermScore * 100) / 100;
    this._totalFinalScore = Math.round(this._totalFinalScore * 100) / 100;
  }

  clearTotals(): void {
    this._totalWeighting = 0;
    this._totalMidtermScore = 0;
    this._totalFinalScore = 0;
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
    this._approvalService.getReviewObjectives(reviewId)
      .subscribe({
        next: this.onObjectivesFound.bind(this),
        error: this.onObjectivesNotFound.bind(this)
      });
  }

  onObjectivesFound(objective: IReviewObjective): void {
    this._objective = objective
  }

  onObjectivesNotFound(error: IMessage): void {
    this._objective = null;
    if (error.statusCode == 404) return;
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
    this._selectedlearningPlan.startDate = formatedDate(new Date(this._selectedlearningPlan.startDate));
    this._selectedlearningPlan.endDate = formatedDate(new Date(this._selectedlearningPlan.endDate));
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
        if (!this._review) {
          this.subscribeToFiles(null, callback);
          return;
        }
        this.startLoading(0)
        this._approvalService.getUploadedFiles(this._review.reviewId, params.start, params.length)
          .subscribe((view: IPagedResult) => this.subscribeToFiles(view, callback)
            , (error: IMessage) => {
              this.stopLoading();
              this._message = error;
              this.subscribeToFiles(null, callback);
            });
      },
      responsive: true,
      columns: [{ data: 'fullName', searchable: false, orderable: false }]
    };
  }

  subscribeToFiles(view: IPagedResult, callback: any): void {
    this.stopLoading();
    this._uploadedFiles = view != null ? <IReviewFile[]>view.data : null;
    if (this._uploadedFiles) {
      this._uploadedFiles.forEach(f => {
        f.fileTypeDescription = this.getFileTypeDesription(f.reviewFileTypeId);
      });
    }
    callback({
      recordsTotal: view != null ? view.totalResults : 0,
      recordsFiltered: view != null ? view.filteredResults : 0,
      data: [],
      error: null
    });
  }

  refreshFiles(): void {
    if (!this._dtElement || typeof this._dtElement == typeof undefined || !this._dtElement.dtInstance) return;
    this._dtElement.dtInstance.then((dtInstance: DataTables.Api) => {
      dtInstance.ajax.reload();
    });
  }

  downloadFile(reviewFileId: number): void {
    let url = this._approvalService.getDownloadLink(reviewFileId);
    window.open(url, '_blank');
  }

  getFormattedFile(reviewFile: IReviewFile) {
    if (!reviewFile) return;
    this._approvalService.getEmployee(reviewFile.addedBy).subscribe((employee: IEmployee) => {
      reviewFile.addedBy = `${employee.firstName} ${employee.surname}`;
      reviewFile.dateAdded = formatedDate(new Date(reviewFile.dateAdded));
      reviewFile.fileTypeDescription = this.getFileTypeDesription(reviewFile.reviewFileTypeId);
    }
    );
  }

  getFileTypeDesription(reviewFileTypeId: number) {
    let description = ''
    switch (reviewFileTypeId) {
      case ReviewFileType.CoachingReport:
        description = 'Coaching Report';
        break;
      case ReviewFileType.Evidence:
        description = 'Evidence';
        break;
    }
    return description;
  }

  printPlan(): void {
    let url = this._approvalService.getPrintLink(this._review.reviewId);
    window.open(url, '_blank');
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

  setMessages(messageType: messageType, messages: string[]): void {
    this._message = <IMessage>{
      messageType: messageType,
      messages: messages,
      multiple: true
    };
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }
}
