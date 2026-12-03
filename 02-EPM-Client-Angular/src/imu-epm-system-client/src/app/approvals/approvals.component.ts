import { Component, OnInit, Output, OnDestroy } from '@angular/core';
import { EpmUser } from '../models';
import { Router } from '@angular/router';
import { FormGroup, FormBuilder, FormControl, Validators } from '@angular/forms';
import { IMessage, IPeriod, IReview, messageType, ReviewStatus, ReviewTypeEnum } from '../core/models';
import { ApprovalService } from './approvals.service';
import { SigninService } from '../authentication/signin/signin.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-approvals',
  templateUrl: 'approvals.component.html',
  providers: [ApprovalService]
})

export class ApprovalsComponent implements OnInit, OnDestroy {
  @Output() _message: IMessage = null;
  _activePeriods: IPeriod[];
  _selectedPeriod: IPeriod;
  _periodForm: FormGroup;
  _loading = false;
  _loadingIndex = null;
  _user: EpmUser = null;
  userSubscription: Subscription;
  constructor(private _signInService: SigninService
    , private router: Router
    , private fb: FormBuilder
    , private _approvalService: ApprovalService) { }

  ngOnInit(): void {
    this._periodForm = this.initializePeriodForm();
    this.getActivePeriods();
    this.userSubscription = this._signInService.$user.subscribe((user: EpmUser) => this._user = user);
    this._signInService.setUser();

  }

  ngOnDestroy(): void {
    if (this.userSubscription) this.userSubscription.unsubscribe();
  }

  onPeriodChange() {
    if (this._periodForm.controls.period.value === null) return;
    this._selectedPeriod = this._periodForm.controls.period.value;
    this.getMyCurrentReview(this._user.serviceNumber, this._selectedPeriod.periodId);
  }

  initializePeriodForm(): FormGroup {
    return this.fb.group({ period: new FormControl(null, Validators.required) });
  }

  getMyCurrentReview(serviceNumber: string, reviewPeriodId: number) {
    this._message = null;
    this.startLoading(0);
    this._approvalService.getMyCurrentReview(serviceNumber, reviewPeriodId)
      .subscribe({
        next: this.onReviewFound.bind(this),
        error: this.onReviewError.bind(this)
      });
  }

  onReviewFound(review: IReview): void {
    this.stopLoading();
    switch (review.reviewStatusId) {
      case ReviewStatus.PendingApproval:
        this.router.navigate([`/plan/${review.reviewId}/approval`]);
        break;
      case ReviewStatus.PendingMidTermSignature:
        this.router.navigate([`/review/${review.reviewId}/signoff/${ReviewTypeEnum.MidtermReview}`]);
        break;
      case ReviewStatus.PendingFinalSignature:
        this.router.navigate([`/review/${review.reviewId}/signoff/${ReviewTypeEnum.FinalReview}`]);
        break;
      case ReviewStatus.PendingModerationSignature:
        this.router.navigate([`/review/${review.reviewId}/signoff/${ReviewTypeEnum.Moderation}`]);
        break;
      default:
        this.setMessage(messageType.error, 'You currently do not have any pending approvals for the selected financial year.');
        break;
    }
  }

  onReviewError(error: IMessage): void {
    this.stopLoading();
    if (error.statusCode = 404) {
      this.setMessage(messageType.error, 'You currently do not have any pending approvals for the selected financial year.');
      return;
    }
    this._message = error;
  }

  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  getActivePeriods() {
    this.startLoading(0);
    this._approvalService.getActivePeriods()
      .subscribe({
        next: this.onPeriodsFound.bind(this),
        error: this.onPeriodsFoundError.bind(this)
      });
  }

  onPeriodsFound(periods: IPeriod[]): void {
    this.stopLoading();
    this._activePeriods = periods;
  }

  onPeriodsFoundError(error: IMessage): void {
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
}
