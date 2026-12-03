import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { ApprovalStage, IMessage, IPeriod, IPlanApprovalFile, IReview, messageType } from 'src/app/core/models';
import { ReviewStatus } from '../../core/models';
import { ReviewApprovalUploadService } from './review-approval-upload.service';

@Component({
  selector: 'sd-review-approval-upload',
  templateUrl: './review-approval-upload.component.html',
  styleUrls: ['./review-approval-upload.component.css'],
  providers: [ReviewApprovalUploadService]
})
export class ReviewApprovalUploadComponent implements OnInit {
  @Output() message = new EventEmitter<IMessage>();
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  @Input() canUpdateSubject = new BehaviorSubject<boolean>(false);
  @Input() periodSubject = new BehaviorSubject<IPeriod>(null);
  @Input() approvalStageId: ApprovalStage = ApprovalStage.PlanCreation;
  @Output() approved = new EventEmitter<boolean>();
  _review: IReview = null;
  _uploadForm: FormGroup;
  _approvalFile: IPlanApprovalFile = null;
  _loading = false;
  _loadingIndex = null;
  _selectedFile: string = null;
  _selectedFileName: string = null;
  _canUpdate = false;
  _enableReplace = false;
  _period: IPeriod = null;
  constructor(private _fb: FormBuilder
    , private _uploadService: ReviewApprovalUploadService) { }

  ngOnInit() {
    this._uploadForm = this.initializeForm();
    this.reviewSubject.subscribe((review: IReview) => this.onSubscribeToReview(review));
    this.canUpdateSubject.subscribe((canUpdate: boolean) => this._canUpdate = canUpdate);
    this.periodSubject.subscribe((period: IPeriod) => this._period = period);
  }

  initializeForm(): FormGroup {
    return this._fb.group({
      filePath: [null, Validators.required]
    });
  }

  get canUpload(): boolean {
    if (this._review != null && this._review.reviewStatusId)
      return false;
  }

  get f() { return this._uploadForm.controls; }

  onSubscribeToReview(review: IReview): void {
    this._review = review;
    this.getUploadedFile(this._review.reviewId);
  }

  replace(): void {
    let file = <IPlanApprovalFile>{
      planApprovalFileId: this._approvalFile.planApprovalFileId,
      reviewId: this._review.reviewId,
      fileBase64: this._selectedFile,
      fileName: this._selectedFileName,
      planApprovalStageId: this.approvalStageId
    };
    this.startLoading(3);
    this.message.emit(null);
    this._uploadService.replaceFile(file)
      .subscribe({
        next: this.onFileReplaced.bind(this),
        error: this.onFileReplacementError.bind(this)
      });
  }

  onFileReplaced(): void {
    this.stopLoading();
    if (this._review) this.getUploadedFile(this._review.reviewId);
  }

  onFileReplacementError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  upload(): void {
    let file = <IPlanApprovalFile>{
      reviewId: this._review.reviewId,
      fileBase64: this._selectedFile,
      fileName: this._selectedFileName,
      planApprovalStageId: this.approvalStageId
    };
    this.startLoading(1);
    this.message.emit(null);
    this._uploadService.uploadFile(file)
      .subscribe({
        next: this.onUploadSuccess.bind(this),
        error: this.onUploadError.bind(this)
      });
  }

  onUploadSuccess(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Approval uploaded.');
    if (this._review) this.getUploadedFile(this._review.reviewId);
    this.approved.emit(true);
  }

  onUploadError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  download(reviewId: number, fileName: string): void {
    this.startLoading(2);
    this._uploadService.downloadFile(reviewId, this.approvalStageId)
      .subscribe({
        next: this.onDownloadingFile.bind(this, fileName),
        error: this.onDownloadingFileError.bind(this)
      });
  }

  onDownloadingFile(file: ArrayBuffer, fileName: string): void {
    this.stopLoading();
    let blob = new Blob([file], { type: "application/octet-stream" });
    if (navigator.msSaveBlob) {
      // IE 10+
      navigator.msSaveBlob(blob, fileName);
    } else {
      const link = document.createElement('a');
      // Browsers that support HTML5 download attribute
      if (link.download !== undefined) {
        const url = URL.createObjectURL(blob);
        link.setAttribute('href', url);
        link.setAttribute('download', fileName);
        link.style.visibility = 'hidden';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
      }
    }
  }

  onDownloadingFileError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  onFileSelect(input) {
    if (input.files && input.files[0]) {
      var reader = new FileReader();
      let file = input.files[0];
      this._selectedFileName = file.name;

      reader.onload = (e: any) => {
        this._selectedFile = e.target.result.split(',')[1];
      }
      reader.readAsDataURL(input.files[0]);
    }
  }

  getUploadedFile(reviewId: number): void {
    this._approvalFile = null;
    this.startLoading(0);
    this._uploadService.getUploadedFile(reviewId, this.approvalStageId)
      .subscribe({
        next: this.onRetrievingApprovalFile.bind(this),
        error: this.onRetrievingApprovalFileError.bind(this)
      });
  }

  onRetrievingApprovalFile(file: IPlanApprovalFile): void {
    this.stopLoading();
    this._approvalFile = file;
    this.f.filePath.reset();
    this.enableReplacement();
  }

  onRetrievingApprovalFileError(error: IMessage): void {
    this.stopLoading();
    this._enableReplace = false;
    if (error.statusCode != 404) this.message.emit(error);
  }

  enableReplacement(): void {
    if (!this._review || !this._period) return;
    this.startLoading(0);
    this._enableReplace = false;
    this._uploadService.getCurrentPlan(this._review.serviceNumber, this._period.periodId)
      .subscribe({
        next: this.onEnableReplace.bind(this),
        error: this.onEnableReplaceError.bind(this)
      });
  }

  onEnableReplace(review: IReview): void {
    switch (this.approvalStageId) {
      case ApprovalStage.PlanCreation:
        if (review.reviewStatusId > ReviewStatus.PendingApproval && review.reviewStatusId < ReviewStatus.PendingFinalReview) this._enableReplace = true;
        break;
      case ApprovalStage.Midterm:
        if (review.reviewStatusId > ReviewStatus.PendingMidTermSignature && review.reviewStatusId < ReviewStatus.PendingModeration) this._enableReplace = true;
        break;
      case ApprovalStage.FinalReview:
        if (review.reviewStatusId > ReviewStatus.PendingFinalSignature && review.reviewStatusId < ReviewStatus.Complete) this._enableReplace = true;
        break;
      case ApprovalStage.Moderation:
        if (this._period.active) this._enableReplace = true;
        if (!this._approvalFile) this._enableReplace = false;
        break;
      default:
        this._enableReplace = false;
        break;
    }
    this.stopLoading();
  }

  onEnableReplaceError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  startLoading(loadingIndex: number): void {
    this._loading = true;
    this._loadingIndex = loadingIndex;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }

  setMessage(messageType: messageType, message: string): void {
    let msg = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
    this.message.emit(msg);
  }
}
