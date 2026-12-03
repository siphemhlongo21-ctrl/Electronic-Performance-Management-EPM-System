import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { IMessage, IPeriod, IReview, IReviewObjective, messageType, ReviewStatus } from 'src/app/core/models';
import { ReviewObjectivesService } from './review-objectives.service';

@Component({
  selector: 'sd-review-objectives',
  templateUrl: './review-objectives.component.html',
  styleUrls: ['./review-objectives.component.css'],
  providers: [ReviewObjectivesService]
})
export class ReviewObjectivesComponent implements OnInit {
  @Output() message = new EventEmitter<IMessage>();
  @Output() objective = new EventEmitter<IReviewObjective>();
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  @Input() periodSubject = new BehaviorSubject<IPeriod>(null);
  @Input() canUpdateSubject = new BehaviorSubject<boolean>(null);
  _canUpdate = false;
  _review: IReview = null;
  _period: IPeriod = null;
  _loading = false;
  _loadingIndex = null;
  _objective: IReviewObjective = null;
  _objectiveForm: FormGroup;
  constructor(private _fb: FormBuilder
    , private _service: ReviewObjectivesService) { }

  ngOnInit() {
    this._objectiveForm = this.initializeForm();
    this.reviewSubject.subscribe((review: IReview) => this.onSubscribeToReview(review));
    this.canUpdateSubject.subscribe((canUpdate: boolean) => this._canUpdate = canUpdate);
  }

  initializeForm(): FormGroup {
    return this._fb.group({
      departmentObjective: [null, Validators.required],
      jobObjective: [null, Validators.required]
    });
  }
  onSubscribeToReview(review: IReview): void {
    this._review = review;
    this._objective = null;
    this.objective.emit(null);
    if (!this._review) return;
    this.getReviewObjectives(this._review.reviewId);
  }

  getReviewObjectives(reviewId: number) {
    this._service.getReviewObjective(reviewId)
      .subscribe({
        next: this.onObjectivesFound.bind(this),
        error: this.onObjectivesNotFound.bind(this)
      });
  }

  onObjectivesFound(objective: IReviewObjective): void {
    this._objective = objective
    this.objective.emit(this._objective);
    this.f.departmentObjective.setValue(this._objective.departmentObjective);
    this.f.jobObjective.setValue(this._objective.jobObjective);
  }


  onObjectivesNotFound(error: IMessage): void {
    this._objective = null;
    this.objective.emit(null);
    if (error.statusCode == 404) {
      this._objectiveForm.reset();
      return;
    }
    this.message.emit(error);
  }

  get f() { return this._objectiveForm.controls; }

  get canActionObjectives(): boolean {
    if (this._canUpdate
      && this._review
      && this._review.reviewStatusId < ReviewStatus.PendingFinalReview) return true;
    return false;
  }
  saveObjective(): void {
    let objective = <IReviewObjective>{
      reviewId: this._review.reviewId,
      reviewObjectiveId: this._objective != null ? this._objective.reviewObjectiveId : 0,
      departmentObjective: this.f.departmentObjective.value,
      jobObjective: this.f.jobObjective.value
    };
    this._loading = true;
    this._loadingIndex = 1;
    this._service.saveObjectives(objective)
      .subscribe({
        next: this.onObjectiveSaved.bind(this),
        error: this.onObjectiveSaveError.bind(this)
      });
  }

  onObjectiveSaved(): void {
    this._loading = false;
    this._loadingIndex = null
    this.setMessage(messageType.success, 'Objectives saved.');
    if (this._review) this.getReviewObjectives(this._review.reviewId);
  }

  onObjectiveSaveError(error: IMessage): void {
    this._loading = false;
    this._loadingIndex = null
    this.message.emit(error);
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
