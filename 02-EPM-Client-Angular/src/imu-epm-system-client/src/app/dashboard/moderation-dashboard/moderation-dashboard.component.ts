import { Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { DataTableDirective } from 'angular-datatables';
import { BehaviorSubject } from 'rxjs';
import { IMessage } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { Employee, EpmUser, Period } from 'src/app/models';
import { DashboardService } from '../dashborad.service';

@Component({
  selector: 'dashboard-moderation',
  templateUrl: './moderation-dashboard.component.html',
  styleUrls: ['./moderation-dashboard.component.css'],
  providers: [DashboardService]
})
export class ModerationDashboardComponent implements OnInit {
  @Output() message = new EventEmitter<IMessage>();
  @Input() userSubject = new BehaviorSubject<EpmUser>(null);
  @Input() periodSubject = new BehaviorSubject<Period>(null);
  _user: EpmUser = null;
  _period: Period = null;
  _dtEmployeesPendingModerationOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;
  _dtPendingModerationOptions: DataTables.Settings = {};
  _numberOfEmployeedPendingModeration = 0;
  _employeesPendingModeration: Employee[];
  _pendingModerationLoading = false;
  constructor(private _dashboardService: DashboardService) { }

  ngOnInit() {
    this.setUpEmployeePendingModerationDataTable();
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
    });
  }

  subscribeToPeriod(): void {
    this.periodSubject.subscribe((period: Period) => {
      this._period = period;
    });
  }

  setUpEmployeePendingModerationDataTable(): void {
    this._dtEmployeesPendingModerationOptions = {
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
          this.subscribeToEmployeesPendingModeration(null, callback);
          return;
        }
        this._pendingModerationLoading = true;
        this._dashboardService.getEmployeesPendingModeration(this._user.serviceNumber, this._period.periodId, params.start, params.length)
          .subscribe((view: IPagedResult) => this.subscribeToEmployeesPendingModeration(view, callback)
            , (error: IMessage) => {
              this._pendingModerationLoading = false;
              this.message.emit(error);
              this.subscribeToEmployeesPendingModeration(null, callback);
            });
      },
      responsive: true,
      columns: [{ data: 'fullName', searchable: false, orderable: false }
        , { data: 'reviewStatus', searchable: false, orderable: false }
        , { data: 'employmentStatus', searchable: false, orderable: false }]
    };
  }

  subscribeToEmployeesPendingModeration(view: IPagedResult, callback: any): void {
    this._pendingModerationLoading = false;
    this._employeesPendingModeration = view != null ? <Employee[]>view.data : null;
    this._numberOfEmployeedPendingModeration = view != null ? view.totalResults : 0;
    if (this._employeesPendingModeration) {
      this._employeesPendingModeration.forEach((employee: Employee) => {
        employee.fullName = `${employee.firstName} ${employee.surname}`;
      });
    }
    callback({
      recordsTotal: view != null ? view.filteredResults : 0,
      recordsFiltered: view != null ? view.totalResults : 0,
      data: [],
      error: null
    });
  }


  refreshEmployeesPendingModeration(): void {
    if (!this._dtElement || typeof this._dtElement == typeof undefined) return;
    this._dtElement.dtInstance.then((dtInstance: DataTables.Api) => {
      dtInstance.ajax.reload();
    });
  }
}
