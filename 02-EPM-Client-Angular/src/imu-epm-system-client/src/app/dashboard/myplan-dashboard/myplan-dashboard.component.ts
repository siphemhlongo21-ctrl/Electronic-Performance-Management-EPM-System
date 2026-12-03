import { Component, Input, OnInit } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { EmployeeReview, EpmUser, Period } from 'src/app/models';
import { DashboardService } from '../dashborad.service';

@Component({
  selector: 'dashboard-myplan',
  templateUrl: './myplan-dashboard.component.html',
  styleUrls: ['./myplan-dashboard.component.css'],
  providers: [DashboardService]
})
export class MyplanDashboardComponent implements OnInit {
  @Input() userSubject = new BehaviorSubject<EpmUser>(null);
  @Input() periodSubject = new BehaviorSubject<Period>(null);
  _user: EpmUser = null;
  _period: Period = null;
  _myPlanLoading = false
  _myReview: EmployeeReview = null;
  constructor(private _dashboardService: DashboardService) { }

  ngOnInit() {
    this.subscribeToUser();
    this.subscribeToPeriod();
  }
  subscribeToUser(): void {
    this.userSubject.subscribe((user: EpmUser) => {
      this._user = user;
      this._myReview = null;
      this.getMyPlan();
    });
  }

  subscribeToPeriod(): void {
    this.periodSubject.subscribe((period: Period) => {
      this._period = period;
      this._myReview = null;
      this.getMyPlan();
    });
  }

  getMyPlan() {
    if (this._user == null || this._period == null) return;
    this._myPlanLoading = true;
    this._dashboardService.getMyPlan(this._user.serviceNumber, this._period.periodId)
      .subscribe((result: EmployeeReview) => this.onMyPlanFoud(result), () => this._myPlanLoading = false);
  }

  onMyPlanFoud(plan: EmployeeReview): void {
    this._myPlanLoading = false;
    this._myReview = plan;
  }
}
