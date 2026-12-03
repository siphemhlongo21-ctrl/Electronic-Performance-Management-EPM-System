import { Component, OnInit, Output, ViewChild, OnDestroy } from '@angular/core';
import { EpmUser } from '../models';
import { BehaviorSubject, Subscription } from 'rxjs';
import { DataTableDirective } from 'angular-datatables';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { IEmployee, IMessage, INotification, messageType } from '../core/models';
import { NotificationService } from './notification.service';
import { SigninService } from '../authentication/signin/signin.service';
import { IPagedResult } from '../core/models/paged-result';

@Component({
  templateUrl: 'notification.component.html',
})
export class NotificationComponent implements OnInit, OnDestroy {
  @Output() _message: IMessage = null;
  @Output() _popUpMessage: IMessage = null;
  @Output() clearEmployeeSubject = new BehaviorSubject<boolean>(false);
  _loading = false;
  _loadingIndex = null;
  _user: EpmUser = null;
  _forwardNotificationForm: FormGroup;
  _foundEmployee: IEmployee = null;
  _notifications: INotification[] = null;
  _numberOfNotifications = 0;
  _dtOptions: DataTables.Settings = {};
  @ViewChild(DataTableDirective)
  _dtElement: DataTableDirective;
  _notificationSubscription: Subscription;
  constructor(private _notificationService: NotificationService
    , private _signInService: SigninService
    , private _fb: FormBuilder) { }

  ngOnInit(): void {
    this.setupDataTable();
    this._signInService.setUser();
    this._notificationSubscription = this._notificationService.$notifications.subscribe(count => {
      this._numberOfNotifications = count;
    });
    this._forwardNotificationForm = this._fb.group({
      notification: [null, Validators.required]
    });
  }

  ngAfterViewInit(): void {
    this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
      this.rerenderNotifications();
      if (this._user) this._notificationService.getNumberOfNotifications(this._user.serviceNumber);
    });
  }

  ngOnDestroy(): void {
    if (this._notificationSubscription) this._notificationSubscription.unsubscribe();
  }

  get f() { return this._forwardNotificationForm.controls; }

  setupDataTable(): void {
    this._dtOptions = {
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
        if (!this._user) {
          this.subscribeToFiles(null, callback);
          return;
        }
        this.startLoading(0)
        this._notificationService.getNotifications(this._user.serviceNumber, params.start, params.length)
          .subscribe((view: IPagedResult) => this.subscribeToFiles(view, callback)
            , (error: IMessage) => {
              this.stopLoading();
              this._message = error;
              this.subscribeToFiles(null, callback);
            });
      },
      responsive: true,
      columns: [{ data: 'fullName', searchable: false, orderable: false }]
    };
  }

  subscribeToFiles(view: IPagedResult, callback: any): void {
    this.stopLoading();
    this._notifications = view != null ? <INotification[]>view.data : null;
    this._numberOfNotifications = view != null ? view.totalResults : 0;
    if (this._user) this._notificationService.getNumberOfNotifications(this._user.serviceNumber);
    callback({
      recordsTotal: view != null ? view.totalResults : 0,
      recordsFiltered: view != null ? view.filteredResults : 0,
      data: [],
      error: null
    });
  }

  rerenderNotifications(): void {
    if (!this._dtElement || typeof this._dtElement == typeof undefined || !this._dtElement.dtInstance) return;
    this._dtElement.dtInstance.then((dtInstance: DataTables.Api) => {
      dtInstance.ajax.reload();
    });
  }


  onFoundEmployee(employee: IEmployee) {
    this._foundEmployee = employee;
    if (this._user && this._user.serviceNumber == this._foundEmployee.serviceNumber) {
      this.setPopUpMessage(messageType.error, 'You cannot forward notification to yourself.');
      this._foundEmployee = null;
    }
    let notification = this.f.notification.value as INotification;
    if (notification && notification.employeeServiceNumber == this._foundEmployee.serviceNumber) {
      this.setPopUpMessage(messageType.error, 'You cannot forward notification to employee.');
      this._foundEmployee = null;
    }
  }

  deleteNewComerNotification(newCommerNotificationId: number, index: number) {
    if (!confirm('Are you sure you want to delete notification?')) return;
    this.startLoading(index);
    this._notificationService.deleteNewComerNotification(newCommerNotificationId)
      .subscribe({
        next: this.onNotificationDeleted.bind(this),
        error: this.onNotificationDeleteError.bind(this)
      });
  }

  onNotificationDeleted(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Notification deleted.');
    this.rerenderNotifications();
    if (this._user) this._notificationService.getNumberOfNotifications(this._user.serviceNumber);
  }

  onNotificationDeleteError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  setForwardingNotification(notification: Notification): void {
    this.clearForwardModal();
    this.f.notification.setValue(notification);
  }

  get canForwardNotification(): boolean {
    if (this._forwardNotificationForm.valid
      && this._foundEmployee
      && this._user
      && this._foundEmployee.serviceNumber != this._user.serviceNumber) return true;
    return false;
  }

  forwardNotification(): void {
    let notification = this.f.notification.value as INotification;
    notification.relayedToServiceNumber = this._foundEmployee.serviceNumber;
    this.startLoading(-1);
    this._notificationService.forwardNotification(notification)
      .subscribe({
        next: this.onNotificationForwarded.bind(this),
        error: this.onNotificationForwardError.bind(this)
      });
  }

  onNotificationForwarded(): void {
    this.stopLoading();
    this.setPopUpMessage(messageType.success, 'Notification forwared.');
    this.clearForwardModal();
    this._notificationService.getNumberOfNotifications(this._user.serviceNumber);
    this.rerenderNotifications();
  }

  onNotificationForwardError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  clearForwardModal(): void {
    this._foundEmployee = null;
    this._forwardNotificationForm.reset();
    this._popUpMessage = null;
    this.clearEmployeeSubject.next(true);
  }

  onMessage(message: IMessage): void {
    this._popUpMessage = message;
  }

  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  setPopUpMessage(messageType: messageType, message: string): void {
    this._popUpMessage = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  startLoading(index: number): void {
    this._loading = true;
    this._loadingIndex = index;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }
}
