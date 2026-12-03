import { Component, Input, OnInit } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { IMessage, IReview, IReviewObjective } from 'src/app/core/models';
import { ViewObjectivesService } from './view-objectives.service';

@Component({
  selector: 'sd-view-objectives',
  templateUrl: './view-objectives.component.html',
  providers: [ViewObjectivesService]
})

export class ViewObjectivesComponent implements OnInit {
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  _objectives: IReviewObjective = null;
  _review: IReview = null;
  _loading = false;
  constructor(private _service: ViewObjectivesService) {

  }

  ngOnInit(): void {
    this.reviewSubject.subscribe((review: IReview) => this.subscribeToReview(review));
  }

  subscribeToReview(review: IReview): void {
    this._review = review;
    if (!review) {
      this._objectives = null;
      return;
    }
    this.getReviewObjectives(review.reviewId);
  }

  getReviewObjectives(reviewId: number) {
    this.startLoading(0);
    this._service.getReviewObjectives(reviewId)
      .subscribe({
        next: this.onObjectivesFound.bind(this),
        error: this.onObjectivesError.bind(this)
      });
  }

  onObjectivesFound(objective: IReviewObjective): void {
    this.stopLoading();
    this._objectives = objective
  }

  onObjectivesError(error: IMessage): void {
    this.stopLoading();
    this._objectives = null;
  }

  startLoading(index: number): void {
    this._loading = true;
  }

  stopLoading(): void {
    this._loading = false;
  }
}
