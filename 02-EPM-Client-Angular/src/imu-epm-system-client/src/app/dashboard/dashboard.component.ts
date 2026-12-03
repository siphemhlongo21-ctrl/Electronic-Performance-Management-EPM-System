import { Component, OnInit, ViewChild, Output } from '@angular/core';
import { Period, EmployeeReview, EpmUser } from '../models';
import { BehaviorSubject } from 'rxjs';
import { DataTableDirective } from 'angular-datatables';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { RolesService } from '../core/services/role.service';
import { SigninService } from '../authentication/signin/signin.service';
import { IMessage } from '../core/models';
import { DashboardService } from './dashborad.service';


@Component({
  selector: 'app-dashboard',
  templateUrl: 'dashboard.component.html',
  styleUrls: ['dashboard.component.css'],
  providers: [DashboardService]
})

export class DashboardComponent implements OnInit {
  @Output() _message: IMessage = null;
  _user: EpmUser = null;
  _dtEmployeesPendingModerationOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElements: DataTableDirective[];
  @Output() userSubject = new BehaviorSubject<EpmUser>(null);
  @Output() periodSubject = new BehaviorSubject<Period>(null);
  _activePeriod: Period;
  _activePeriods: Period[];
  _isCurrentFinYear: boolean = null;
  isManager = false;
  _financialYearForm: FormGroup;
  _loading = false;
  constructor(private _signInService: SigninService
    , private _dashboardService: DashboardService
    , private _roleService: RolesService
    , private fb: FormBuilder) { }

  ngOnInit(): void {
    this._financialYearForm = this.initializePeriodForm();
    this.subscribeToUser();
  }

  ngAfterViewInit(): void {
    this.getActivePeriods();
  }

  initializePeriodForm(): FormGroup {
    return this.fb.group({
      period: new FormControl(null)
    });
  }

  subscribeToUser(): void {
    this._signInService.setUser();
    this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
      this.userSubject.next(this._user);
      this.isManager = false;
      if (!this._user) return;
      this.isManager = this._roleService.isManager;
      if (!this.isManager) this.getMyDelegators(this._user.serviceNumber);
    });
  }

  onPeriodChange() {
    this._activePeriod = this._financialYearForm.controls.period.value;
    this.periodSubject.next(this._activePeriod);
    let otherPeriods = this._activePeriods.filter(p => p.periodId != this._activePeriod.periodId);
    this._isCurrentFinYear = true;
    if (otherPeriods && otherPeriods.length > 0) {
      let otherPeriod = otherPeriods[0];
      let selectedFinYearEnd = new Date(this._activePeriod.finalReviewEndDate);
      let otherPeriodEnd = new Date(otherPeriod.finalReviewEndDate);
      this._isCurrentFinYear = selectedFinYearEnd > otherPeriodEnd;
    }
  }

  get activePeriod():boolean{
    return this._activePeriod && this._activePeriod.active;
  }

  getActivePeriods() {
    this._loading = true;
    this._dashboardService.getAllPeriods()
      .subscribe((periods: Period[]) => this.onFoundActivePeriods(periods)
        , (error: IMessage) => {
          this._loading = false;
          this._message = error;
        });
  }

  onFoundActivePeriods(periods: Period[]): void {
    this._loading = false;
    this._activePeriods = periods;
    if (this._activePeriods && this._activePeriods.length) {
      this._financialYearForm.controls.period.setValue(this._activePeriods[0]);
      this._activePeriod = this._activePeriods[0];
      this.periodSubject.next(this._activePeriod);
      this._isCurrentFinYear = true;
    }
  }

  getMyDelegators(serviceNumber: string): void {
    this._dashboardService.getMyDelegators(serviceNumber)
      .subscribe((response: { result: EmployeeReview[] }) => {
        if (response.result != null && response.result.length > 0) this.isManager = true;
      });
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }
}
