import { Component, OnInit, Output, ViewChild } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { EpmUser } from 'src/app/models';
import { formatedDate } from 'src/app/helpers/formatHelper';
import { DataTableDirective } from 'angular-datatables';
import { ViewPlanService } from './view-plan.service';
import { ICompetency, IKeyPerformanceArea, ILearningPlan, IMessage, IPeriod, IReview, IReviewFile, IReviewObjective, ReviewFileType, ReviewStatus, ReviewTypeEnum, messageType, IEmployee } from 'src/app/core/models';
import { SigninService } from 'src/app/authentication/signin/signin.service';
import { IPagedResult } from 'src/app/core/models/paged-result';

@Component({
  templateUrl: 'view-plan.component.html',
  providers: [ViewPlanService]
})
export class ViewPlanComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() _popUpMessage: IMessage = null;
  _periods: IPeriod[] = null;
  _keyPerformanceAreas: IKeyPerformanceArea[];
  _objective: IReviewObjective = null;
  _competencies: ICompetency[] = null;
  _learningPlans: ILearningPlan[] = null;
  _selectedlearningPlan: ILearningPlan = null;
  _plan: IReview = null;
  _loading = false;
  _loadingIndex = null;
  _user: EpmUser = null;
  _uploadedFiles: IReviewFile[] = null;
  _selectedPeriod: IPeriod;
  _dtOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;
  _uploadForm: FormGroup;
  _periodForm: FormGroup;
  _reviewId = 0;
  _reviewStatusId: number;
  _reviewFileTypes = [];
  _totalWeighting = 0;
  _totalMidtermScore = 0;
  _totalMidtermWeightedScore = 0;
  _totalFinalScore = 0;
  _totalFinalWeightedScore = 0;
  _reviewStatusDescription: string;
  _selectedFile: string;
  _selectedFileName: string
  constructor(private _signInService: SigninService
    , private _viewService: ViewPlanService
    , private _fb: FormBuilder) { }

  ngOnInit(): void {
    this._uploadForm = this.initializeUploadForm();
    this._periodForm = this._fb.group({
      period: [null]
    });
    this._reviewFileTypes = this.getReviewFileTypes();
    this._signInService.setUser();
    this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
      if (this._user) this.getAllEmployeeReviewPeriods(user.serviceNumber);
    });
    this.setupDataTable();
  }


  initializeUploadForm(): FormGroup {
    return this._fb.group({
      title: [null, Validators.required],
      reviewFileTypeId: [null, Validators.required],
      filePath: [null, Validators.required]
    });
  }

  getReviewFileTypes() {
    let fileTypes = [];
    fileTypes.push({
      reviewFileTypeId: ReviewFileType.Evidence,
      description: this.getFileTypeDesription(ReviewFileType.Evidence)
    });
    return fileTypes;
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
    this._viewService.getReviewObjective(reviewId)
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


  getAllEmployeeReviewPeriods(serviceNumber: string) {
    this._periods = null;
    this.startLoading(0);
    this._viewService.getAllEmployeeReviewPeriods(serviceNumber)
      .subscribe({
        next: this.onEmployeeReviewPeriods.bind(this),
        error: this.onEmployeeReviewPeriodsError.bind(this)
      });
  }

  onEmployeeReviewPeriods(periods: IPeriod[]): void {
    this.stopLoading();
    this._periods = periods;
    if (this._periods == null || this._periods.length == 0) {
      this.setMessage(messageType.error, 'You currently do not have any plans captured.');
    }
  }

  onEmployeeReviewPeriodsError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  clearFileUpload() {
    this._uploadForm.reset();
    this._uploadForm.controls.reviewFileTypeId.setValue(null);
  }

  clearMessages() {
    this._message = null;
    this._popUpMessage = null;
  }

  get f() { return this._uploadForm.controls; }

  get s() { return this._periodForm.controls; }

  onPeriodChange() {
    this._selectedPeriod = this.s.period.value;
    if (this._selectedPeriod) this.getReview(this._selectedPeriod.periodId);
  }

  getReview(selectedPeriodId: number): void {
    if (!this._user) return;
    this._message = null;
    this._viewService.getReview(this._user.serviceNumber, selectedPeriodId)
      .subscribe({
        next: this.onReview.bind(this),
        error: this.onReviewError.bind(this)
      });
  }

  onReview(review: IReview): void {
    this.stopLoading();
    this._plan = review;
    this._reviewStatusId = this._plan.reviewStatusId;
    this._reviewId = this._plan.reviewId;
    this.setReviewStatusdescription(this._reviewStatusId);
    this.getReviewObjectives(this._reviewId);
    this.getKeyPerfomanceAreas(this._reviewId);
    this.getCompetencies(this._reviewId);
    this.getLearningPlans(this._reviewId);
    this.refreshFiles();
  }

  onReviewError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
    if (error.statusCode == 404) {
      this.setMessage(messageType.error, "Review could not be found.");
    }
    this._reviewId = 0;
    this._keyPerformanceAreas = null;
    this._objective = null;
    this._competencies = null;
    this._learningPlans = null;
    this._selectedlearningPlan = null;
    this._reviewStatusId = null;
    this._reviewStatusDescription = null;
    this._uploadedFiles = null;
    this._plan = null;
  }

  setReviewStatusdescription(reviewStatusId: ReviewStatus) {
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

  onFileSelect(input) {
    this._popUpMessage = null;
    if (input.files && input.files[0]) {
      if (input.files[0].size > 5200000) {
        this.setPopUpMessage(messageType.error, 'The file size limit of 5MB has been exceeded.');
        this._uploadForm.controls.filePath.setValue(null);
        return;
      }
      var reader = new FileReader();
      let file = input.files[0];
      this._selectedFileName = file.name;

      reader.onload = (e: any) => {
        this._selectedFile = e.target.result.split(',')[1];
      }
      reader.readAsDataURL(input.files[0]);
    }
  }

  get canShowAddFile(): boolean {
    if (this._plan
      && !this._plan.isLocked
      && this._plan.reviewStatusId > ReviewStatus.PendingApproval
      && this._plan.reviewStatusId < ReviewStatus.PendingManagerModerationSignature
      && this._user
      && this._selectedPeriod
      && this._selectedPeriod.active) return true;
    return false;
  }

  get canUploadFile(): boolean {
    if (this._uploadForm
      && this._uploadForm.valid
      && this.f.reviewFileTypeId.value == ReviewFileType.Evidence
      && this._plan
      && !this._plan.isLocked
      && this._plan.reviewStatusId < ReviewStatus.PendingManagerModerationSignature
      && this._user
      && this._selectedPeriod
      && this._selectedPeriod.active
      && this._selectedFile
      && this._selectedFileName) return true;
    return false;
  }

  saveFile() {
    this._popUpMessage = null;
    let reviewFile = <IReviewFile>{
      reviewId: this._reviewId,
      reviewFileTypeId: this.f.reviewFileTypeId.value,
      fileBase64: this._selectedFile,
      title: this.f.title.value,
      fileName: this._selectedFileName
    };
    this.startLoading(-1);
    this._viewService.saveFile(reviewFile)
      .subscribe({
        next: this.onFileUploaded.bind(this),
        error: this.onFileUploadError.bind(this)
      });
  }

  onFileUploaded(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'File uploaded successfully.');
    document.getElementById('btnToggleFileSave').click();
    this.clearFileUpload();
    this.refreshFiles();
  }

  onFileUploadError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  canDelete(reviewFileTypeId: ReviewFileType): boolean {
    return this._plan
      && !this._plan.isLocked
      && this._plan.reviewStatusId < ReviewStatus.PendingModeration
      && this._user
      && this._selectedPeriod
      && this._selectedPeriod.active
      && reviewFileTypeId == ReviewFileType.Evidence;
  }

  deleteFile(reviewFileId: number, fileIndex: number) {
    this._message = null;
    if (!confirm('Are you sure you want to delete file?')) return;
    this.startLoading(fileIndex);
    this._viewService.deleteFile(reviewFileId)
      .subscribe({
        next: this.onFileDeleted.bind(this),
        error: this.onFileDeleteError.bind(this)
      });
  }

  onFileDeleted(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'File deleted.');
    this.refreshFiles();
  }

  onFileDeleteError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getKeyPerfomanceAreas(reviewId: number): void {
    this._keyPerformanceAreas = null;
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
        if (!this._plan) {
          this.subscribeToFiles(null, callback);
          return;
        }
        this.startLoading(0)
        this._viewService.getUploadedFiles(this._plan.reviewId, params.start, params.length)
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

  downloadFile(reviewFileId: number) {
    let url = this._viewService.getDownloadLink(reviewFileId);
    window.open(url, '_blank');
  }

  getFormattedFile(reviewFile: IReviewFile) {
    if (!reviewFile) return;
    this._viewService.getEmployee(reviewFile.addedBy).subscribe((employee: IEmployee) => {
      reviewFile.addedBy = `${employee.firstName} ${employee.surname}`;
      reviewFile.dateAdded = formatedDate(new Date(reviewFile.dateAdded));
      reviewFile.fileTypeDescription = this.getFileTypeDesription(reviewFile.reviewFileTypeId);
    }
    );
  }

  getFileTypeDesription(reviewFileTypeId: ReviewFileType) {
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
    let url = this._viewService.getPrintLink(this._plan.reviewId);
    window.open(url, '_blank');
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

  startLoading(index: number): void {
    this._loading = true;
    this._loadingIndex = index;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }
}
