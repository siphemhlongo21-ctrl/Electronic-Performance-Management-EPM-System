import { Component, OnInit, Output, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { ReviewFile } from 'src/app/models/reviewFile';
import { formatedDate } from 'src/app/helpers/formatHelper';
import { ICompetency, IEmployee, IKeyPerformanceArea, ILearningPlan, IMessage, IPeriod, IReview, IReviewFile, IReviewObjective, messageType, ReviewFileType, ReviewStatus } from 'src/app/core/models';
import { BehaviorSubject } from 'rxjs';
import { AdminViewPlanService } from './admin-view-plan.service';
import { DataTableDirective } from 'angular-datatables';
import { IPagedResult } from 'src/app/core/models/paged-result';

@Component({
  templateUrl: './admin-view-plan.component.html',
  styleUrls: ['./admin-view-plan.component.css'],
  providers: [AdminViewPlanService]
})
export class AdminViewPlanComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() clearEmployeeSubject = new BehaviorSubject<boolean>(false);
  _loading = false;
  _loadingIndex = null;
  _periods: IPeriod[] = null;
  _selectedPeriod: IPeriod = null;
  _periodForm: FormGroup;
  _searchedEmployee: IEmployee = null;
  _review: IReview = null;
  _objective: IReviewObjective;
  _competencies: ICompetency[];
  _learningPlans: ILearningPlan[];
  _selectedlearningPlan: ILearningPlan = null;
  _manager: IEmployee = null;
  _dtOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;
  _keyPerformanceAreas: IKeyPerformanceArea[];
  _totalWeighting = 0;
  _totalMidtermScore = 0;
  _totalFinalScore = 0;
  _uploadedFiles: IReviewFile[] = null;
  _reviewStatusDescription: string;
  constructor(private _viewService: AdminViewPlanService
    , private _fb: FormBuilder) { }

  ngOnInit() {
    this._periodForm = this._fb.group({
      period: [null]
    });
    this.setupDataTable();
  }

  onChosenEmployee(employee: IEmployee) {
    this.clearPlan();
    this._periods = null;
    this._searchedEmployee = employee;
    this.getAllEmployeeReviewPeriods();
  }

  get s() { return this._periodForm.controls; }

  onPeriodChange() {
    if (this.s.period.value == null) {
      this._selectedPeriod = null;
      return;
    }
    this._selectedPeriod = this.s.period.value;
    this.getReview();
  }

  getManager(managerServiceNumber: string): void {
    this.startLoading(0);
    this._viewService.getManager(managerServiceNumber)
      .subscribe({
        next: this.onSubscribeToManager.bind(this),
        error: this.onSubscribeToManagerError.bind(this)
      });
  }

  onSubscribeToManager(employee: IEmployee): void {
    employee.fullName = `${employee.firstName} ${employee.surname}`;
    this._manager = employee;
  }

  onSubscribeToManagerError(error: IMessage): void {
    if (error.statusCode == 404) {
      this.setMessage(messageType.error, 'Manager not found.');
      return;
    }
    this._message = error;
  }

  getAllEmployeeReviewPeriods() {
    this._periods = null;
    if (this._searchedEmployee == null) return;
    this._viewService.getAllEmployeeReviewPeriods(this._searchedEmployee.serviceNumber)
      .subscribe({
        next: this.onEmployeePeriods.bind(this),
        error: this.onEmployeePeriodError.bind(this)
      });
  }

  onEmployeePeriods(periods: IPeriod[]): void {
    this.stopLoading();
    this._periods = periods;
    if (!this._periods || this._periods.length == 0) {
      this.setMessage(messageType.error, 'Employee does not have any plans created.');
      this.clearPlan();
    }
  }

  onEmployeePeriodError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
    this.clearPlan();
  }

  reset() {
    this.clearPlan();
    this._periods = null;
  }

  getReview() {
    this._message = null;
    if (!this._searchedEmployee || !this._selectedPeriod) return;
    this._viewService.getReview(this._searchedEmployee.serviceNumber, this._selectedPeriod.periodId)
      .subscribe({
        next: this.onReviewRetrieved.bind(this),
        error: this.onReviewRetrievalError.bind(this)
      });
  }

  onReviewRetrieved(review: IReview): void {
    this.stopLoading();
    this._review = review;
    this.getManager(this._review.managerServiceNumber);
    this.setReviewStatusdescription(this._review.reviewStatusId);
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

  clearPlan() {
    this._keyPerformanceAreas = null;
    this._objective = null;
    this._competencies = null;
    this._learningPlans = null;
    this._selectedlearningPlan = null;
    this._reviewStatusDescription = null;
    this._uploadedFiles = null;
    this._review = null;
    this._manager = null;
    this.s.period.setValue(null);
    this._totalFinalScore = 0;
    this._totalMidtermScore = 0;
    this._totalWeighting = 0;
    this._searchedEmployee = null;
  }

  getKeyPerfomanceAreas(reviewId: number) {
    this.startLoading(0);
    this._viewService.getKeyPerformanceAreas(reviewId)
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
    this._viewService.getCompetencies(reviewId)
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
    this._viewService.getReviewObjectives(reviewId)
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
    this._viewService.getLearningPlans(reviewId)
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
        this._viewService.getUploadedFiles(this._review.reviewId, params.start, params.length)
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

  getFormattedFile(reviewFile: ReviewFile) {
    if (!reviewFile) return;
    this._viewService.getEmployee(reviewFile.addedBy).subscribe((employee: IEmployee) => {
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

  downloadFile(reviewFileId: number): void {
    let url = this._viewService.getDownloadLink(reviewFileId);
    window.open(url, '_blank');
  }

  setReviewStatusdescription(reviewStatusId: number) {
    switch (reviewStatusId) {
      case ReviewStatus.Creation:
        this._reviewStatusDescription = "Plan Created";
        break;
      case ReviewStatus.PendingApproval:
        this._reviewStatusDescription = "Awaiting Employee Approval";
        break;
      case ReviewStatus.PendingMidtermReview:
        this._reviewStatusDescription = "Pending Midterm Review";
        break;
      case ReviewStatus.PendingMidTermSignature:
        this._reviewStatusDescription = "Pending Midterm Sign Off";
        break;
      case ReviewStatus.PendingFinalReview:
        this._reviewStatusDescription = "Pending Final Review";
        break;
      case ReviewStatus.PendingFinalSignature:
        this._reviewStatusDescription = "Pending Final Sign Off";
        break;
      case ReviewStatus.PendingModeration:
        this._reviewStatusDescription = "Pending Moderation";
        break;
      case ReviewStatus.PendingManagerModerationSignature:
        this._reviewStatusDescription = "Pending Mananger Moderation Sign Off";
        break;
      case ReviewStatus.PendingModerationSignature:
        this._reviewStatusDescription = "Pending Employee Moderation Sign Off";
        break;
      case ReviewStatus.Complete:
        this._reviewStatusDescription = "Complete";
        break;
      default:
        this._reviewStatusDescription = "Invalid Plan";
        break;
    }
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
