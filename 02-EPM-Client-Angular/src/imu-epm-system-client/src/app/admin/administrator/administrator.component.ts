import { Component, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Employee } from 'src/app/models';
import { IEmployee, IMessage, IUserRoleRequest, messageType } from 'src/app/core/models';
import { BehaviorSubject } from 'rxjs';
import { AdministratorService } from './administrator.service';

@Component({
  templateUrl: 'administrator.component.html',
  providers: [AdministratorService]
})
export class AdministratorComponent implements OnInit {
  @Output() _message: IMessage = null;
  @Output() clearEmployeeSubject = new BehaviorSubject<boolean>(false);
  _selectedEmployee: IEmployee = null;
  _loading = false;
  _loadingIndex = null;
  _administrators: IEmployee[];
  _adminForm: FormGroup;
  constructor(private _adminService: AdministratorService) { }

  ngOnInit() {
    this.getAdministrators();
  }

  removeAdmin(serviceNumber: string, index: number) {
    if (confirm('Are you sure you want to remove administrator?') == false) return;
    this.startLoading(index);
    let request = <IUserRoleRequest>{
      userServiceNumber: serviceNumber
    };
    this._adminService.removeAdmin(request)
      .subscribe({
        next: this.onAdminRemoved.bind(this),
        error: this.onRemoveAdminError.bind(this)
      });
  }

  onAdminRemoved(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Administrator removed.');
    this.getAdministrators();
  }

  onRemoveAdminError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  getAdministrators() {
    this.startLoading(0);
    this._adminService.getAdministrators()
      .subscribe({
        next: this.onAdministratorsFound.bind(this),
        error: this.onAdministratorsError.bind(this)
      });
  }

  onAdministratorsFound(administrators: IEmployee[]): void {
    this.stopLoading();
    this._administrators = administrators;
    this._administrators.forEach(emp => {
      emp.fullName = `${emp.firstName} ${emp.surname}`;
    });
  }

  onAdministratorsError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  onFoundEmployee(employee: Employee) {
    this._selectedEmployee = employee;
  }

  get f() { return this._adminForm.controls; }

  get canDeleteAdministrator(): boolean {
    if (this._administrators
      && this._administrators.length > 1) return true;
    return false;
  }

  get canAddUserToAdmin(): boolean {
    return this._selectedEmployee != null;
  }

  addUserToAdmin() {
    this.startLoading(-1);
    let request = <IUserRoleRequest>{
      userServiceNumber: this._selectedEmployee.serviceNumber
    };
    this._adminService.addUserToAdmin(request)
      .subscribe({
        next: this.onUserAddedToAdmin.bind(this),
        error: this.onUserAddToAdminError.bind(this)
      });
  }

  onUserAddedToAdmin(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Administrator added.');
    this._adminForm.reset();
    this._selectedEmployee = null;
    this.getAdministrators();
    this.clearEmployeeSubject.next(true);
  }

  onUserAddToAdminError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  startLoading(index: number): void {
    this._loading = true;
    this._loadingIndex = index;
  }

  stopLoading(): void {
    this._loading = false;
    this._loadingIndex = null;
  }

  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
  }

  onMessage(message: IMessage): void {
    this._message = message;
  }
}
