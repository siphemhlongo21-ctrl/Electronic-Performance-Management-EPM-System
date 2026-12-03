import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { ICompetency, IMessage, IReview, messageType, ReviewStatus } from 'src/app/core/models';
import { ReviewCompetenciesService } from './review-competencies.service';

@Component({
  selector: 'sd-review-competencies',
  templateUrl: './review-competencies.component.html',
  styleUrls: ['./review-competencies.component.css'],
  providers: [ReviewCompetenciesService]
})
export class ReviewCompetenciesComponent implements OnInit {
  @Output() message = new EventEmitter<IMessage>();
  @Output() competencies = new EventEmitter<ICompetency[]>();
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  @Input() canUpdateSubject = new BehaviorSubject<boolean>(false);
  _review: IReview = null;
  _competencies: ICompetency[] = null;
  _competency: ICompetency = null;
  _competencyForm: FormGroup;
  _loading = false;
  _loadingIndex = null;
  _canUpdate = false;
  constructor(private _competencyService: ReviewCompetenciesService
    , private _fb: FormBuilder) { }

  ngOnInit(): void {
    this._competencyForm = this.initializeForm();
    this.reviewSubject.subscribe({ next: this.onSubscribeToReview.bind(this) });
    this.canUpdateSubject.subscribe((canUpdate: boolean) => this._canUpdate = canUpdate);
  }

  initializeForm(): FormGroup {
    return this._fb.group({
      reviewCompetency: [null, Validators.required],
      performanceStandard: [null, Validators.required],
      remark: [null, Validators.required]
    });
  }

  get f() { return this._competencyForm.controls; }

  get canActionCompetencies(): boolean {
    if (this._canUpdate
      && this._review
      && this._review.reviewStatusId < ReviewStatus.PendingFinalReview) return true;
    return false;
  }
  onSubscribeToReview(review: IReview): void {
    this._review = review;
    this._competencies = null;
    this.competencies.emit(null);
    if (this._review) this.getCompetencies(this._review.reviewId);
  }

  saveCompetency(): void {
    if (this._review == null) return;
    this.message.emit(null);
    let competency = <ICompetency>{
      competencyId: this._competency != null ? this._competency.competencyId : 0,
      reviewId: this._review.reviewId,
      performanceStandard: this.f.performanceStandard.value,
      reviewCompetency: this.f.reviewCompetency.value,
      remark: this.f.remark.value
    }
    this.startSpinner(1);
    this._competencyService.saveCompetency(competency)
      .subscribe({
        next: this.onCompetencySaved.bind(this),
        error: this.onCompetencySaveError.bind(this)
      });
  }

  onCompetencySaved(): void {
    this.stopSpinner();
    this.setMessage(messageType.success, 'Competency saved.');
    this._competency = null;
    this._competencyForm.reset();
    if (this._review) this.getCompetencies(this._review.reviewId);
  }

  onCompetencySaveError(error: IMessage): void {
    this.stopSpinner();
    this.message.emit(error);
  }

  deleteCompetency(competencyId: number): void {
    if (!confirm('Are you sure you want to delete competency?')) return;
    this.startSpinner(2);
    this._competencyService.deleteCompetency(competencyId)
      .subscribe({
        next: this.onCompetencyDeleted.bind(this),
        error: this.onCompetencyDeleteError.bind(this)
      });
  }

  onCompetencyDeleted(): void {
    this.stopSpinner();
    this.setMessage(messageType.success, 'Competency deleted.');
    if (this._review) this.getCompetencies(this._review.reviewId);
  }

  onCompetencyDeleteError(error: IMessage): void {
    this.stopSpinner();
    this.message.emit(error);
  }

  getCompetencies(reviewId: number): void {
    this.startSpinner(0);
    this._competencyService.getCompetencies(reviewId)
      .subscribe({
        next: this.onCompetenciesRetrieved.bind(this),
        error: this.onCompetenciesRetrievalError.bind(this)
      });
  }

  onCompetenciesRetrieved(competencies: ICompetency[]): void {
    this.stopSpinner();
    this._competencies = competencies;
    this.competencies.next(this._competencies);
  }

  onCompetenciesRetrievalError(error: IMessage): void {
    this.stopSpinner();
    this.message.emit(error);
  }

  stopSpinner(): void {
    this._loadingIndex = null;
    this._loading = false;
  }

  startSpinner(loadingIndex: number): void {
    this._loadingIndex = loadingIndex;
    this._loading = true;
  }

  editCompetency(competency: ICompetency): void {
    this._competency = competency;
    this.f.reviewCompetency.setValue(this._competency.reviewCompetency);
    this.f.performanceStandard.setValue(this._competency.performanceStandard);
    this.f.remark.setValue(this._competency.remark);
  }

  viewCompetency(competency: ICompetency): void {
    this._competency = competency;
  }

  clear(): void {
    this._competency = null;
    this._competencyForm.reset();
    this.stopSpinner();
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
