import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { ExceptionType, IEmployee, IKeyPerformanceArea, IKeyPerformanceIndicator, IMessage, IPeriod, IReview, IReviewException, messageType, ReviewStage, ReviewStatus } from 'src/app/core/models';
import { integer } from 'src/app/validators/integer.validator';
import { ReviewKpaService } from './review-kpa.service';

@Component({
  selector: 'sd-review-kpa',
  templateUrl: './review-kpa.component.html',
  styleUrls: ['./review-kpa.component.css'],
  providers: [ReviewKpaService]
})
export class ReviewKpaComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() _kpiMessage: IMessage = null;
  @Output() message = new EventEmitter<IMessage>();
  @Output() keyPerformanceAreas = new EventEmitter<IKeyPerformanceArea[]>();
  @Input() reviewSubject = new BehaviorSubject<IReview>(null);
  @Input() employeeSubject = new BehaviorSubject<IEmployee>(null);
  @Input() periodSubject = new BehaviorSubject<IPeriod>(null);
  @Input() canUpdateSubject = new BehaviorSubject<boolean>(false);
  @Input() exceptionsSubject = new BehaviorSubject<IReviewException[]>(null);
  @Input() reviewStage: ReviewStage = ReviewStage.PlanCreation;
  _planCreationStage = ReviewStage.PlanCreation;
  _kpaForm: FormGroup;
  _kpiForm: FormGroup;
  _kpasForm: FormGroup;
  _kpaFormArray: FormArray;
  _kpas: IKeyPerformanceArea[] = null;
  _review: IReview = null;
  _employee : IEmployee = null;
  _loading = false;
  _loadingIndex = null;
  _totalKpaWeighting = 0;
  _totalMtaScore = 0;
  _totalMtaWeigtedScore = 0;
  _totalFinalScore = 0;
  _totalFinalWeightedScore = 0;
  _canUpdate = false;
  _period: IPeriod = null;
  _exceptions: IReviewException[] = null;
  private _kpa: IKeyPerformanceArea = null;
  constructor(private _fb: FormBuilder
    , private _kpaService: ReviewKpaService) { }

  ngOnInit() {
    this._kpasForm = this.initializeKpasForm();
    this._kpaForm = this.initializeKpaForm();
    this._kpiForm = this.initializeKpiForm();
    this.reviewSubject.subscribe({ next: this.onSubscribeToReview.bind(this) });
    this.canUpdateSubject.subscribe((canUpdate: boolean) => this._canUpdate = canUpdate);
    this.periodSubject.subscribe((period: IPeriod) => this._period = period);
    this.employeeSubject.subscribe((employee: IEmployee)=> this._employee = employee);
    this.exceptionsSubject.subscribe((exceptions: IReviewException[]) => this._exceptions = exceptions);
  }

  initializeKpasForm(): FormGroup {
    return this._fb.group({
      kpaArray: this.initializeKpaFormArray()
    });
  }

  initializeKpaFormArray(): FormArray {
    return this._fb.array([]);
  }

  initializeKpaForm(): FormGroup {
    return this._fb.group({
      reviewId: [null],
      performanceAreaId: [null],
      performanceArea: [null, Validators.required],
      weighting: [null, [Validators.required, Validators.min(1), Validators.max(90), integer()]],
      moderatorComment: [null],
      managerComment: [null]
    });
  }

  initializeKpiForm() {
    return this._fb.group({
      reviewIndicatorId: [null],
      performanceAreaId: [null, Validators.required],
      indicator: [null, Validators.required],
      weighting: [null, [Validators.required, Validators.min(1), Validators.max(90), integer()]],
      performanceArea: [null],
      kpaWeighting: [null],
    });
  }

  saveKpas(): void {
    var kpaArray = <FormArray>this._kpasForm.controls.kpaArray;
    let kpaGroups = <FormGroup[]>kpaArray.controls;
    let kpas = this.getKpas(kpaGroups);
    this._kpaService.saveKpas(kpas)
      .subscribe({
        next: this.onKpasSaved.bind(this),
        error: this.onKpasSaveError.bind(this)
      });
  }

  onKpasSaved(): void {
    this.stopLoading();
    this.getKeyPerfomanceAreas(this._review.reviewId);
    this.setMessage(messageType.success, 'KPA(s) saved.');
  }

  onKpasSaveError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  getKpas(kpaGroups: FormGroup[]): IKeyPerformanceArea[] {
    let kpas = [];
    kpaGroups.forEach(gp => {
      let kpa = <IKeyPerformanceArea>{
        reviewId: gp.controls.reviewId.value,
        keyPerformanceArea: gp.controls.kpa.value,
        weighting: gp.controls.weighting.value,
        reviewKeyPerformanceAreaId: gp.controls.performanceAreaId.value,
        managerComment: gp.controls.managerComment.value,
        moderatorComment: gp.controls.moderatorComment.value,
        reviewIndicators: this.getKpis(<FormArray>gp.controls.indicators, gp.controls.performanceAreaId.value)
      };
      kpas.push(kpa);
    });
    return kpas;
  }

  getKpis(kpis: FormArray, keyPerformanceAreaId: number): IKeyPerformanceIndicator[] {
    let indicators = [];
    let kpiGroups = <FormGroup[]>kpis.controls;
    switch (this.reviewStage) {
      case ReviewStage.Midterm:
        kpiGroups.forEach(kg => {
          let kpi = <IKeyPerformanceIndicator>{
            reviewIndicatorId: kg.controls.indicatorId.value,
            reviewKeyPerformanceAreaId: keyPerformanceAreaId,
            indicator: kg.controls.indicator.value,
            weighting: kg.controls.weighting.value,
            midTermScore: kg.controls.midTermScore.value
          };
          indicators.push(kpi);
        });
        break;
      case ReviewStage.FinalReview:
      case ReviewStage.Moderation:
        kpiGroups.forEach(kg => {
          let kpi = <IKeyPerformanceIndicator>{
            reviewIndicatorId: kg.controls.indicatorId.value,
            reviewKeyPerformanceAreaId: keyPerformanceAreaId,
            indicator: kg.controls.indicator.value,
            weighting: kg.controls.weighting.value,
            midTermScore: kg.controls.midTermScore.value,
            finalScore: kg.controls.finalScore.value
          };
          indicators.push(kpi);
        });
        break;
      default:
        kpiGroups.forEach(kg => {
          let kpi = <IKeyPerformanceIndicator>{
            reviewIndicatorId: kg.controls.indicatorId.value,
            reviewKeyPerformanceAreaId: keyPerformanceAreaId,
            indicator: kg.controls.indicator.value,
            weighting: kg.controls.weighting.value
          };
          indicators.push(kpi);
        });
        break;
    }
    return indicators;
  }

  setKpaArray(kpas: IKeyPerformanceArea[]): void {
    this._kpasForm = this.initializeKpasForm();
    this.resetScores();
    let kpaFormArray = <FormArray>this._kpasForm.controls.kpaArray;
    kpas.forEach(kpa => {
      kpaFormArray.push(this.setKpaForm(kpa));
    });
    this._totalMtaWeigtedScore =  Math.round(this._totalMtaWeigtedScore * 100) / 100;
    this._totalFinalWeightedScore =  Math.round(this._totalFinalWeightedScore * 100) / 100;
  }

  resetScores(): void {
    this._totalKpaWeighting = 0;
    this._totalMtaScore = 0;
    this._totalMtaWeigtedScore = 0;
    this._totalFinalScore = 0;
    this._totalFinalWeightedScore = 0;
  }

  setKpaForm(kpa: IKeyPerformanceArea): FormGroup {
    let kpaFormGroup = this._fb.group({
      reviewId: [kpa.reviewId],
      performanceAreaId: [kpa.reviewKeyPerformanceAreaId],
      kpa: [kpa.keyPerformanceArea],
      weighting: [kpa.weighting],
      managerComment: [{ value: kpa.managerComment, disabled: this._review.isLocked || this._canUpdate == false} ],
      moderatorComment: [{ value: kpa.moderatorComment, disabled: this._review.isLocked || this._canUpdate == false }],
      indicators: this._fb.array([]),
      kpiWeightingTotal: [0],
      midtermScore: [0],
      midtermWeightedScore: [0],
      finalScore: [0],
      finalWeightedScore: [0]
    });
    this._totalKpaWeighting += kpa.weighting;
    let kpiArray = <FormArray>kpaFormGroup.controls.indicators;
    if (kpa.reviewIndicators && kpa.reviewIndicators.length > 0) {
      kpa.reviewIndicators.forEach(kpi => {
        kpaFormGroup.controls.kpiWeightingTotal.setValue(kpaFormGroup.controls.kpiWeightingTotal.value + kpi.weighting);
        kpaFormGroup.controls.midtermScore.setValue(kpaFormGroup.controls.midtermScore.value + kpi.midTermScore);
        kpaFormGroup.controls.midtermWeightedScore.setValue(kpaFormGroup.controls.midtermWeightedScore.value + kpi.midTermWeightedScore);
        kpaFormGroup.controls.finalScore.setValue(kpaFormGroup.controls.finalScore.value + kpi.finalScore);
        kpaFormGroup.controls.finalWeightedScore.setValue(kpaFormGroup.controls.finalWeightedScore.value + kpi.finalWeightedScore);
        kpiArray.push(this.setKpiForm(this.reviewStage, kpi));
        this._totalMtaScore += kpi.midTermScore;
        this._totalMtaWeigtedScore += kpi.midTermWeightedScore;
        this._totalFinalScore += kpi.finalScore;
        this._totalFinalWeightedScore += kpi.finalWeightedScore;
      });
      kpaFormGroup.controls.midtermWeightedScore.setValue(Math.round(kpaFormGroup.controls.midtermWeightedScore.value * 100) / 100);
      kpaFormGroup.controls.finalWeightedScore.setValue(Math.round(kpaFormGroup.controls.finalWeightedScore.value * 100) / 100);
    }
    if (this.reviewStage == ReviewStage.Moderation) {
      this.validateFinalScore(kpaFormGroup);
    }
    return kpaFormGroup;
  }

  validateFinalScore(kpaGroup: FormGroup) {
    let kpiArray = <FormArray>kpaGroup.controls.indicators;
    let moderatorControl = kpaGroup.controls.moderatorComment;
    kpiArray.controls.forEach((kpiGroup: FormGroup) => {
      let finalScoreControl = kpiGroup.controls.finalScore;
      finalScoreControl.valueChanges.subscribe(value => {
        let hasValueChanged = false;
        kpiArray.controls.forEach((indicatorGroup: FormGroup) => {
          let finalScore = indicatorGroup.controls.finalScore.value;
          let indicatorId = indicatorGroup.controls.indicatorId.value;
          let kpa = <IKeyPerformanceArea>this._kpas.filter(pa => {
            return pa.reviewKeyPerformanceAreaId == kpaGroup.controls.performanceAreaId.value;
          })[0];

          let indicator = kpa.reviewIndicators.filter(kpi => { return kpi.reviewIndicatorId == indicatorId })[0];
          if (finalScore != indicator.finalScore) hasValueChanged = true;
        });

        if (!hasValueChanged) {
          moderatorControl.clearValidators();
          moderatorControl.setErrors(null);
          return;
        }

        if (moderatorControl.value == null || moderatorControl.value == '') {
          moderatorControl.setValidators(Validators.required);
          moderatorControl.setErrors(Validators.required);
        }
      });
    });

    moderatorControl.valueChanges.subscribe(comment => {
      if (comment) return;
      let hasValueChanged = false;
      kpiArray.controls.forEach((indicatorGroup: FormGroup) => {
        let finalScore = indicatorGroup.controls.finalScore.value;
        let indicatorId = indicatorGroup.controls.indicatorId.value;
        let kpa = <IKeyPerformanceArea>this._kpas.filter(pa => {
          return pa.reviewKeyPerformanceAreaId == kpaGroup.controls.performanceAreaId.value;
        })[0];

        let indicator = kpa.reviewIndicators.filter(kpi => { return kpi.reviewIndicatorId == indicatorId })[0];
        if (finalScore != indicator.finalScore) hasValueChanged = true;
      });

      if (hasValueChanged) {
        moderatorControl.setValidators(Validators.required);
        moderatorControl.setErrors(Validators.required);
        return;
      }
    });
  }

  setKpiForm(reviewStage: ReviewStage, kpi: IKeyPerformanceIndicator): FormGroup {
    switch (reviewStage) {
      case ReviewStage.Midterm:
        return this._fb.group({
          indicatorId: [kpi.reviewIndicatorId],
          indicator: [kpi.indicator, Validators.required],
          weighting: [kpi.weighting, [Validators.required, Validators.min(1), Validators.max(90)]],
          midTermScore: [{ value: kpi.midTermScore, disabled: this._review.isLocked || this._canUpdate == false ? true : false }, [integer(), Validators.min(1), Validators.max(5)]],
          midTermWeightedScore: [kpi.midTermWeightedScore]
        });
      case ReviewStage.FinalReview:
      case ReviewStage.Moderation:
        return this._fb.group({
          indicatorId: [kpi.reviewIndicatorId],
          indicator: [kpi.indicator, Validators.required],
          weighting: [kpi.weighting, [Validators.required, Validators.min(1), Validators.max(90)]],
          midTermScore: [{ value: kpi.midTermScore, disabled: true }],
          midTermWeightedScore: [kpi.midTermWeightedScore],
          finalScore: [{ value: (kpi.finalScore) ? kpi.finalScore : null, disabled: this._review.isLocked || this._canUpdate == false ? true : false }, [Validators.required, integer(), Validators.min(1), Validators.max(5)]],
          finalWeightedScore: [kpi.finalWeightedScore],
        });
      default:
        return this._fb.group({
          indicatorId: [kpi.reviewIndicatorId],
          indicator: [kpi.indicator, Validators.required],
          weighting: [kpi.weighting, [Validators.required, Validators.min(1), Validators.max(90)]]
        });
    }
  }

  get kpas(): FormArray { return <FormArray>this._kpasForm.controls.kpaArray; }

  get fKpa() { return this._kpaForm.controls; }

  get fKpi() { return this._kpiForm.controls; }

  get skpi() {
    let selectedIndicator = <FormGroup>this._kpaForm.get('keyPerformanceIndicator');
    return selectedIndicator.controls;
  }

  get canAddKpa(): boolean {
    if (!this._review
      || this._review.isLocked
      || this._kpas && this._kpas.length == 7
      || this._kpas && this._kpas.length < 7 && this._kpas.filter(k => k.weighting != null).map(k => { return k.weighting; }).reduce((a, b) => { return a + b; }, 0) >= 100)
      return false;
    return true;
  }

  get canShowManagerComment(): boolean {
    if (this.reviewStage > ReviewStage.PlanCreation) return true;
    return false;
  }
  get canShowModeratorComment(): boolean {
    if (this._review
      && this.reviewStage > ReviewStage.Midterm
      && this._review.reviewStatusId > ReviewStatus.PendingFinalSignature) return true;
    return false;
  }

  get canShowMidtermControls(): boolean {
    if (this.reviewStage >= ReviewStage.Midterm) return true;
    return false;
  }

  get canShowFinalReviewControls(): boolean {
    if (this.reviewStage >= ReviewStage.FinalReview) return true;
    return false;
  }

  get canShowSaveButton(): boolean {
    if (!this._review || this._review.isLocked || this.reviewStage == ReviewStage.PlanCreation) return false;
    if (this.reviewStage == ReviewStage.Midterm
      || this.reviewStage == ReviewStage.FinalReview
      && this._review.reviewStatusId < ReviewStatus.PendingModeration
      || this.reviewStage == ReviewStage.Moderation
      && this._review.reviewStatusId < ReviewStatus.PendingModerationSignature) return true;
    return false;
  }

  get canActionKpi(): boolean {
    if (this._canUpdate
      && this._review
      && !this._review.isLocked
      && this._review.reviewStatusId < ReviewStatus.PendingMidTermSignature
      && this._period
      && this._period.active
      && new Date(this._period.planCreationStartDate) <= new Date() && new Date(this._period.planCreationEndDate) >= new Date()
      ||
      this._canUpdate
      && this._review
      && !this._review.isLocked
      && this._review.reviewStatusId < ReviewStatus.PendingFinalReview
      && this._period
      && this._period.active
      && new Date(this._period.midTermReviewStartDate) <= new Date() && new Date(this._period.midTermReviewEndDate) >= new Date()
      ||
      this._canUpdate
      && this._review
      && !this._review.isLocked
      && this._review.reviewStatusId < ReviewStatus.PendingMidTermSignature
      && this._period
      && this._period.active
      && this._exceptions
      && this._exceptions.filter(e => e.reviewExceptionTypeId == ExceptionType.AllowPlanCreationExistingEmployee).length > 0
      ||
      this._canUpdate
      && this._review
      && !this._review.isLocked
      && this._review.reviewStatusId < ReviewStatus.PendingMidtermReview
      && this._period
      && this._period.active
      && this._employee
      && new Date(this._employee.dateEngaged) > new Date(this._period.planCreationEndDate)
      ||
      this._canUpdate
      && this._review
      && !this._review.isLocked
      && this._review.reviewStatusId > ReviewStatus.PendingApproval
      && this._review.reviewStatusId < ReviewStatus.PendingFinalReview
      && this._period
      && this._period.active
      && this._exceptions
      && this._exceptions.filter(e => e.reviewExceptionTypeId == ExceptionType.AllowMidTermReviewAddKpa).length > 0) return true;
    return false;
  }

  onSubscribeToReview(review: IReview): void {
    this._review = review;
    this._kpas = null;
    this._kpasForm = this.initializeKpasForm();
    this.resetScores();
    if (this._review) this.getKeyPerfomanceAreas(this._review.reviewId);
  }

  saveKPA(): void {
    this._message = null;
    let kpa = <IKeyPerformanceArea>{
      reviewKeyPerformanceAreaId: this.fKpa.performanceAreaId.value ? this.fKpa.performanceAreaId.value : 0,
      reviewId: this._review ? this._review.reviewId : 0,
      keyPerformanceArea: this.fKpa.performanceArea.value,
      weighting: this.fKpa.weighting.value
    };
    this.startLoading(-2);
    this._kpaService.saveKpa(kpa)
      .subscribe({
        next: this.onKPASaved.bind(this),
        error: this.onKPASaveError.bind(this)
      });
  }

  canAddKPI(indicators: FormArray): boolean {
    if (!indicators) return false;
    if (indicators.controls.map(i => {
      let group = <FormGroup>i;
      return group.controls.weighting.value
    })
      .reduce((a, b) => { return a + b }, 0) >= 100
    ) return false;
    return true;
  }

  onKPASaved(): void {
    this.stopLoading();
    this._kpa = null;
    this._kpaForm.reset();
    this.setPopUpMessage(messageType.success, 'KPA saved.');
    this.getKeyPerfomanceAreas(this._review.reviewId);
  }

  onKPASaveError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  saveKPI(): void {
    let kpi = <IKeyPerformanceIndicator>{
      reviewIndicatorId: this.fKpi.reviewIndicatorId.value,
      reviewKeyPerformanceAreaId: this.fKpi.performanceAreaId.value,
      indicator: this.fKpi.indicator.value,
      weighting: this.fKpi.weighting.value
    };
    this.startLoading(-3);
    this._kpaService.saveKpi(kpi)
      .subscribe({
        next: this.onKPISaved.bind(this),
        error: this.onKPISaveError.bind(this)
      });
  }

  onKPISaved(): void {
    this.stopLoading();
    this.setKpiPopUpMessage(messageType.success, 'KPI saved.');
    this.fKpi.reviewIndicatorId.reset();
    this.fKpi.indicator.reset();
    this.fKpi.weighting.reset();
    this.getKeyPerfomanceAreas(this._review.reviewId);
  }

  onKPISaveError(error: IMessage): void {
    this.stopLoading();
    this._kpiMessage = error;
  }

  setKpiPopUpMessage(messageType: messageType, message: string): void {
    this._kpiMessage = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  editKpa(kpaForm: FormGroup): void {
    let kpa = kpaForm.controls;
    this.fKpa.performanceAreaId.setValue(kpa.performanceAreaId.value);
    this.fKpa.performanceArea.setValue(kpa.kpa.value);
    this.fKpa.weighting.setValue(kpa.weighting.value);
    this.fKpa.managerComment.setValue(kpa.managerComment.value);
    this.fKpa.moderatorComment.setValue(kpa.moderatorComment.value);
  }

  addKpi(kpaForm: FormGroup): void {
    let kpa = kpaForm.controls;
    this.fKpi.performanceAreaId.setValue(kpa.performanceAreaId.value);
    this.fKpi.performanceArea.setValue(kpa.kpa.value);
    this.fKpi.kpaWeighting.setValue(kpa.weighting.value);
  }

  editKpi(kpaForm: FormGroup, kpiForm: FormGroup): void {
    let kpi = kpiForm.controls;
    let kpa = kpaForm.controls;
    this.fKpi.performanceAreaId.setValue(kpa.performanceAreaId.value);
    this.fKpi.performanceArea.setValue(kpa.kpa.value);
    this.fKpi.kpaWeighting.setValue(kpa.weighting.value);
    this.fKpi.reviewIndicatorId.setValue(kpi.indicatorId.value);
    this.fKpi.indicator.setValue(kpi.indicator.value);
    this.fKpi.weighting.setValue(kpi.weighting.value);
  }

  deletePerformanceArea(reviewKeyPerformanceAreaId: number, index: number): void {
    if (!confirm('Are you sure you want to delete KPA?')) return;
    this.startLoading(index);
    this._kpaService.deletePerformanceArea(reviewKeyPerformanceAreaId)
      .subscribe({
        next: this.onKPADeleted.bind(this),
        error: this.onKPADeleteError.bind(this)
      });
  }

  onKPADeleted(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'KPA deleted.');
    this.getKeyPerfomanceAreas(this._review.reviewId);
  }

  onKPADeleteError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  deleteKpi(reviewIndicatorId: number, index: number): void {
    if (!confirm('Are you sure you want to delete KPI?')) return;
    this.startLoading(index);
    this._kpaService.deletePerformanceIndicator(reviewIndicatorId)
      .subscribe({
        next: this.onKPIDeleted.bind(this),
        error: this.onKPADeleteError.bind(this)
      });
  }

  onKPIDeleted(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'KPI deleted.');
    this.getKeyPerfomanceAreas(this._review.reviewId);
  }

  onKPIDeleteError(error: IMessage): void {
    this.stopLoading();
    this.message.emit(error);
  }

  getKeyPerfomanceAreas(reviewId: number) {
    this.startLoading(-1);
    this._kpaService.getKeyPerfomanceAreas(reviewId)
      .subscribe({
        next: this.onRetrivedKPAs.bind(this),
        error: this.onRetriveKPAError.bind(this)
      });
  }

  onRetrivedKPAs(kpas: IKeyPerformanceArea[]): void {
    this.stopLoading();
    this._kpas = kpas;
    this.keyPerformanceAreas.emit(this._kpas);
    this.setKpaArray(this._kpas);
  }

  onRetriveKPAError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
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

  setPopUpMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }

  onIndicator(indicator: IKeyPerformanceIndicator): void {
    let kpas = this._kpas.filter(k => k.reviewKeyPerformanceAreaId == indicator.reviewKeyPerformanceAreaId);
    let kpa = kpas[0];
    if (!kpa) return;
    kpa.reviewIndicators.push(indicator);
  }

  onIndicatorUpdate(refresh: boolean): void {

  }

  clearPopUp(): void {
    this._kpaForm.reset();
    this._kpa = null;
    this._message = null;
  }

  clearKpiPopUp(): void {
    this._kpiForm.reset();
    this._kpiMessage = null;
  }
}
