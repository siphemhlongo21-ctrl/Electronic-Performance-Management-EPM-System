import { Component, EventEmitter, Input, OnInit, Output } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { IKeyPerformanceArea, IReview } from "src/app/core/models";
import { IMessage } from "../message/message";
import { ViewKpaService } from "./view-kpa.service";

@Component({
  selector: 'sd-view-kpa',
  templateUrl: './view-kpa.component.html',
  providers: [ViewKpaService]
})

export class ViewKpaComponent implements OnInit {
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  @Output() message = new EventEmitter<IMessage>();
  _review: IReview = null;
  _keyPerformanceAreas: IKeyPerformanceArea[];
  _totalWeighting = 0;
  _totalMidtermScore = 0;
  _totalFinalScore = 0;
  _loading = false;
  constructor(private _service: ViewKpaService) { }

  ngOnInit(): void {
    this.reviewSubject.subscribe((review: IReview) => this.subscribeToReview(review));
  }

  subscribeToReview(review: IReview): void {
    this._review = review;
    if (!review) {
      this._keyPerformanceAreas = null;
      return;
    }
    this.getKeyPerfomanceAreas(review.reviewId);
  }


  getKeyPerfomanceAreas(reviewId: number) {
    this.startLoading(0);
    this._service.getKeyPerformanceAreas(reviewId)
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
    this.message.next(error);
  }

  startLoading(index: number): void {
    this._loading = true;
  }

  stopLoading(): void {
    this._loading = false;
  }
}
