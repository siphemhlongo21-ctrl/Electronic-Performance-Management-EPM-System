import { Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { DataTableDirective } from 'angular-datatables';
import { BehaviorSubject } from 'rxjs';
import { IMessage, IReview, IReviewFile, messageType, ReviewFileType, ReviewStage, ReviewStatus } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { UploadService } from './upload.service';

@Component({
  selector: 'sd-upload',
  templateUrl: './upload.component.html',
  styleUrls: ['./upload.component.css'],
  providers: [UploadService]
})
export class UploadComponent implements OnInit {
  @Output() message = new EventEmitter<IMessage>();
  @Output() _message: IMessage = null;
  @Input() canUpdateSubject = new BehaviorSubject<boolean>(false);
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  @Input() reviewStage: ReviewStage = ReviewStage.PlanCreation;
  @Output() files = new EventEmitter<IReviewFile[]>();
  _review: IReview = null;
  _canUpdate = false;
  _uploadForm: FormGroup;
  _uploadedFiles: IReviewFile[];
  _reviewFileTypes = [];
  _selectedFileName: string = null;
  _selectedFile: string;
  _loading = false;
  _loadingIndex = null;
  _dtOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;
  constructor(private _fb: FormBuilder
    , private _uploadService: UploadService) { }

  ngOnInit() {
    this._uploadForm = this.initializeForm();
    this.setupDataTable();
    this._reviewFileTypes = this.getReviewFileTypes();
    this.reviewSubject.subscribe((review: IReview) => this.onSubscribeToReview(review));
    this.canUpdateSubject.subscribe((canUpdate: boolean) => this._canUpdate = canUpdate);
  }

  onSubscribeToReview(review: IReview): void {
    this._review = review;
    this.refreshFiles();
  }

  initializeForm(): FormGroup {
    return this._fb.group({
      title: [null, Validators.required],
      reviewFileTypeId: [0, Validators.required],
      filePath: [null, Validators.required]
    });
  }

  get f() { return this._uploadForm.controls; }

  get canUpload(): boolean {
    if (this._canUpdate
      && this.reviewStage < ReviewStage.Moderation
      && this._review
      && this._review.reviewStatusId < ReviewStatus.PendingModerationSignature
      ||
      this._review
      && this._review.reviewStatusId > ReviewStatus.PendingFinalSignature
      && this._review.reviewStatusId < ReviewStatus.PendingManagerModerationSignature
      && this.reviewStage < ReviewStage.Moderation
    ) return true;
    return false;
  }
  clearFileUpload() {
    this._uploadForm.reset();
  }

  saveFile() {
    this._message = null;
    let reviewFile = <IReviewFile>{
      reviewId: this._review.reviewId,
      reviewFileTypeId: this.f.reviewFileTypeId.value,
      fileBase64: this._selectedFile,
      title: this.f.title.value,
      fileName: this._selectedFileName,
    };
    this.startLoading(-2);
    this._uploadService.uploadFile(reviewFile)
      .subscribe({
        next: this.onFileSaved.bind(this),
        error: this.onFileSaveError.bind(this)
      });
  }

  onFileSaved(): void {
    this.stopLoading();
    this._uploadForm.reset();
    this.setUploadMessage(messageType.success, 'File uploaded.');
    this.refreshFiles();
  }

  onFileSaveError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  formatDate(date: Date): string {
    var day = date.getDate().toString().length == 2 ? date.getDate().toString() : '0' + date.getDate();
    var monthIndex = date.getMonth() + 1;
    var month = monthIndex.toString().length == 2 ? monthIndex.toString() : '0' + monthIndex;
    var year = date.getFullYear();
    return day + "-" + month + "-" + year;
  }

  onFileSelect(input) {
    this._message = null;
    if (input.files && input.files[0]) {
      if (input.files[0].size > 5200000) {
        this.setUploadMessage(messageType.error, 'The file size limit of 5MB has been exceeded.');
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
        this.startLoading(-1)
        this._uploadService.getUploadedFiles(this._review.reviewId, params.start, params.length)
          .subscribe((view: IPagedResult) => this.subscribeToFiles(view, callback)
            , (error: IMessage) => {
              this.stopLoading();
              this.message.emit(error);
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
    this.files.emit(this._uploadedFiles);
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

  deleteFile(reviewFileId: number, fileIndex: number) {
    this.message.emit(null);
    if (!confirm('Are you sure you want to delete file?')) return;
    this.startLoading(fileIndex);
    this._uploadService.deleteFile(reviewFileId)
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

  downloadFile(reviewFileId: number, fileName: string, fileIndex: number): void {
    this.startLoading(fileIndex);
    this._uploadService.downloadFile(reviewFileId)
      .subscribe((data: ArrayBuffer) => {
        this.stopLoading();
        let blob = new Blob([data], { type: "application/octet-stream" });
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
      }, (error: IMessage) => {
        this.stopLoading();
        this.message.emit(error);
      });
  }

  getReviewFileTypes() {
    let fileTypes = [];
    fileTypes.push({
      reviewFileTypeId: ReviewFileType.CoachingReport,
      description: this.getFileTypeDesription(ReviewFileType.CoachingReport)
    });
    fileTypes.push({
      reviewFileTypeId: ReviewFileType.Evidence,
      description: this.getFileTypeDesription(ReviewFileType.Evidence)
    });
    return fileTypes;
  }

  getFileTypeDesription(reviewFileType: ReviewFileType): string {
    let description = ''
    switch (reviewFileType) {
      case ReviewFileType.CoachingReport:
        description = 'Coaching Report';
        break;
      case ReviewFileType.Evidence:
        description = 'Evidence';
        break;
    }
    return description;
  }

  clearMessages(): void {
    this._message = null;
  }

  setMessage(messageType: messageType, message: string): void {
    let msg = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
    this.message.emit(msg);
  }

  setUploadMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }
}
