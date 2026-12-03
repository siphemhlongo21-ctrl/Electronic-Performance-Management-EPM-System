import { Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { DataTableDirective } from 'angular-datatables';
import { BehaviorSubject } from 'rxjs';
import { IMessage } from 'src/app/core/models';
import { IPagedResult } from 'src/app/core/models/paged-result';
import { Employee, EpmUser, Period } from 'src/app/models';
import { DashboardService } from '../dashborad.service';

@Component({
  selector: 'dashboard-no-plan',
  templateUrl: './no-plan-dashboard.component.html',
  styleUrls: ['./no-plan-dashboard.component.css'],
  providers: [DashboardService]
})
export class NoPlanDashboardComponent implements OnInit {
  @Output() message = new EventEmitter<IMessage>();
  @Input() userSubject = new BehaviorSubject<EpmUser>(null);
  @Input() periodSubject = new BehaviorSubject<Period>(null);
  _user: EpmUser = null;
  _period: Period = null;
  _dtEmployeesWithPlanOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;
  _dtEmployeesWithoutPlanOptions: DataTables.Settings = {};
  _employeeWithoutPlansLoading = false;
  _numberOfEmployeesWithoutPlans = 0;
  _employeesWithoutPlans: Employee[];
  constructor(private _dashboardService: DashboardService) { }

  ngOnInit() {
    this.setUpEmployeeWithoutPlansDataTable();
  }

  ngAfterViewInit(): void{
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

  setUpEmployeeWithoutPlansDataTable(): void {
    this._dtEmployeesWithoutPlanOptions = {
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
          this.subscribeToEmployeesWithoutPlans(null, callback);
          return;
        }
        this._employeeWithoutPlansLoading = true;
        this._dashboardService.getEmployeesWithoutPlans(this._user.serviceNumber, this._period.periodId, params.start, params.length)
          .subscribe((view: IPagedResult) => this.subscribeToEmployeesWithoutPlans(view, callback)
            , (error: IMessage) => {
              this._employeeWithoutPlansLoading = false;
              this.message.emit(error);
              this.subscribeToEmployeesWithoutPlans(null, callback);
            });
      },
      responsive: true,
      columns: [{ data: 'fullName', searchable: false, orderable: false }]
    };
  }

  subscribeToEmployeesWithoutPlans(view: IPagedResult, callback: any): void {
    this._employeeWithoutPlansLoading = false;
    this._employeesWithoutPlans = view!= null ? <Employee[]>view.data : null;
    this._numberOfEmployeesWithoutPlans = view != null ? view.totalResults : 0;
    if (this._employeesWithoutPlans) {
      this._employeesWithoutPlans.forEach((employee: Employee) => {
        employee.fullName = `${employee.firstName} ${employee.surname}`;
      });
    }
    callback({
      recordsTotal: view != null ? view.filteredResults : 0,
      recordsFiltered: view!= null ? view.totalResults : 0,
      data: [],
      error: null
    });
  }


  refreshEmployeesWithoutPlans(): void {
    if (!this._dtElement || typeof this._dtElement == typeof undefined) return;
    this._dtElement.dtInstance.then((dtInstance: DataTables.Api) => {
      dtInstance.ajax.reload();
    });
  }
}
