import { Component, EventEmitter, Input, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import { DataTableDirective } from 'angular-datatables';
import { BehaviorSubject } from 'rxjs';
import { IMessage } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { EmployeeReview, EpmUser, Period } from 'src/app/models';
import { DashboardService } from '../dashborad.service';

@Component({
  selector: 'dashboard-status',
  templateUrl: './review-status-dashboard.component.html',
  styleUrls: ['./review-status-dashboard.component.css'],
  providers: [DashboardService]
})
export class ReviewStatusDashboardComponent implements OnInit, OnDestroy {
  @Output() message = new EventEmitter<IMessage>();
  @Input() userSubject = new BehaviorSubject<EpmUser>(null);
  @Input() periodSubject = new BehaviorSubject<Period>(null);
  _user: EpmUser = null;
  _period: Period = null;
  _numberOfEmployeesWithPlans = 0;
  _employeesWithPlansLoading = false;
  _dtEmployeesWithPlanOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;
  _employeesWithPlans: EmployeeReview[];
  constructor(private _dashboardService: DashboardService) { }

  ngOnInit() {
    this.setUpEmployeeWithPlansDataTable();

  }

  ngAfterViewInit(): void {
    this.subscribeToUser();
    this.subscribeToPeriod();
  }

  ngOnDestroy(): void {
    this.userSubject.unsubscribe();
    this.periodSubject.unsubscribe();
  }

  subscribeToUser(): void {
    this.userSubject.subscribe((user: EpmUser) => {
      this._user = user;
      this.refreshEmployeesWithPlans();
    });
  }

  subscribeToPeriod(): void {
    this.periodSubject.subscribe((period: Period) => {
      this._period = period;
      this.refreshEmployeesWithPlans();
    });
  }

  refreshEmployeesWithPlans(): void {
    this._dtElement.dtInstance.then((dtInstance: DataTables.Api) => {
      dtInstance.ajax.reload();
    });
  }

  setUpEmployeeWithPlansDataTable(): void {
    this._dtEmployeesWithPlanOptions = {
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
        if (!this._user || !this._period) {
          this.subscribeToEmployeesWithPlans(null, callback);
          return;
        }
        this._employeesWithPlansLoading = true;
        this._dashboardService.getEmployeesWithPlans(this._user.serviceNumber, this._period.periodId, params.start, params.length)
          .subscribe((view: IPagedResult) => this.subscribeToEmployeesWithPlans(view, callback)
            , (error: IMessage) => {
              this._employeesWithPlansLoading = false;
              this.message.emit(error);
              this.subscribeToEmployeesWithPlans(null, callback);
            });
      },
      responsive: true,
      columns: [{ data: 'fullName', searchable: false, orderable: false }
        , { data: 'reviewStatus', searchable: false, orderable: false }
        , { data: 'employmentStatus', searchable: false, orderable: false }]
    };
  }

  subscribeToEmployeesWithPlans(view: IPagedResult, callback: any): void {
    this._employeesWithPlansLoading = false;
    this._employeesWithPlans = view != null ? <EmployeeReview[]>view.data : null;
    this._numberOfEmployeesWithPlans = view != null ? view.totalResults : 0;
    callback({
      recordsTotal: view != null ? view.filteredResults : 0,
      recordsFiltered: view != null ? view.totalResults : 0,
      data: [],
      error: null
    });
  }
}
