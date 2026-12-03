import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { IKeyPerformanceArea, IKeyPerformanceIndicator, IMessage, messageType, ReviewStage } from 'src/app/core/models';
import { ReviewKpiService } from './review-kpi.service';

@Component({
  selector: 'sd-review-kpi',
  templateUrl: './review-kpi.component.html',
  styleUrls: ['./review-kpi.component.css']
})
export class ReviewKpiComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() message = new EventEmitter<IMessage>();
  @Input() kpaSubject = new BehaviorSubject<IKeyPerformanceArea>(null);
  @Input() reviewStage: ReviewStage = ReviewStage.PlanCreation;
  _kpa: IKeyPerformanceArea = null;
  _kpis: IKeyPerformanceIndicator[] = null;
  _kpi: IKeyPerformanceIndicator = null;
  _loading = false;
  _loadingIndex = null;
  _kpiForm: FormGroup;
  _kpiFormArray : FormArray;
  constructor(private _kpiService: ReviewKpiService
    , private _fb: FormBuilder) { }

  ngOnInit() {
    this._kpiFormArray = this.initializeKpiFormArray();
  }

  initializeKpiFormArray():FormArray{
    return this._fb.array([]);
  }




  initializeKpiForm(reviewStage: ReviewStage): FormGroup {
    switch (reviewStage) {
      case ReviewStage.Midterm:
        return this._fb.group({
          indicatorId: [null],
          indicator: [null, Validators.required],
          weighting: [null, [Validators.required, Validators.min(1), Validators.max(90)]],
          midTermScore: [null],
          midTermWeightedScore: [null]
        });
      case ReviewStage.FinalReview:
      case ReviewStage.Moderation:
        return this._fb.group({
          indicatorId: [null],
          indicator: [null, Validators.required],
          weighting: [null, [Validators.required, Validators.min(1), Validators.max(90)]],
          midTermScore: [null],
          midTermWeightedScore: [null],
          finalScore: [null],
          finalWeightedScore: [null],
        });
      default:
        return this._fb.group({
          indicatorId: [null],
          indicator: [null, Validators.required],
          weighting: [null, [Validators.required, Validators.min(1), Validators.max(90)]],
        });
    }
  }

  get f() { return this._kpiForm.controls; }

  editKpi(kpi: IKeyPerformanceIndicator): void {

  }

  deleteKpi(reviewIndicatorId: number, index: number): void {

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
