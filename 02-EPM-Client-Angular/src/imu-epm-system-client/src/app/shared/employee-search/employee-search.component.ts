import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { IEmployee, IMessage, messageType } from 'src/app/core/models';
import { EmployeeSearchService } from './employee-search.service';

@Component({
  selector: 'sd-employee-search',
  templateUrl: './employee-search.component.html',
  styleUrls: ['./employee-search.component.css'],
  providers: [EmployeeSearchService]
})
export class EmployeeSearchComponent implements OnInit {
  @Output() message = new EventEmitter<IMessage>();
  @Output() employee = new EventEmitter<IEmployee>();
  @Input() serviceNumberPrompt: string = 'Enter Employee Service Number.';
  @Input() clearSubject = new BehaviorSubject<boolean>(true);
  @Input() autoSearchSubject = new BehaviorSubject<string>(null);
  _isSearching = false;
  _employeesFound: IEmployee[] = null;
  _searchForm: FormGroup;
  _loading = false;
  _searchByServiceNumber = true;
  _autoSearch = false;
  constructor(private _fb: FormBuilder
    , private _searchService: EmployeeSearchService) { }

  ngOnInit() {
    this._searchForm = this.initializeServiceNumberSearchForm();
    this.clearSubject.subscribe((clear: boolean) => this.onClearAll());
    this.autoSearchSubject.subscribe((serviceNumber: string) => {
      if (!serviceNumber) return;
      this.toggleSearch(true);
      this._autoSearch = true;
      this.s.serviceNumber.setValue(serviceNumber);
      this.searchByServiceNumber();
    });
  }

  get s() { return this._searchForm.controls; }

  onClearAll(): void {
    this.toggleSearch(true);
  }

  search(): void {
    this.message.emit(null);
    if (this._searchByServiceNumber) {
      this.searchByServiceNumber();
    } else {
      this.searchByFullname();
    }
  }

  searchByServiceNumber(): void {
    this._isSearching = true;
    this._searchService.searchByServiceNumber(this.s.serviceNumber.value)
      .subscribe({
        next: this.onSubscribeToSearchByServiceNumber.bind(this),
        error: this.onSubscribeToSearchByServiceNumberError.bind(this)
      });
  }

  onSubscribeToSearchByServiceNumber(employee: IEmployee): void {
    this._isSearching = false;
    employee.fullName = `${employee.firstName} ${employee.surname}`;
    this._employeesFound = [employee];
    if(this._autoSearch){
      this._autoSearch = false;
      this.selectEmployee(employee);
    }
  }

  onSubscribeToSearchByServiceNumberError(error: IMessage): void {
    this._isSearching = false;
    if (error.statusCode == 404) {
      this.setSearchMessage(messageType.error, 'Employee not found, please check that the service number entered is correct.');
      return;
    }
    this.message.emit(error);
  }

  searchByFullname(): void {
    this._isSearching = true;
    this._searchService.searchByFullName(this.s.firstName.value, this.s.surname.value)
      .subscribe({
        next: this.onSubscribeToSearchByFullname.bind(this),
        error: this.onSubscribeToSearchByFullnameError.bind(this)
      });
  }

  onSubscribeToSearchByFullname(employees: IEmployee[]): void {
    this._isSearching = false;
    this._employeesFound = employees;
    if (!this._employeesFound || this._employeesFound.length < 1) {
      this.setSearchMessage(messageType.error, 'Employee not found, please check that the full name entered is correct.');
      this._employeesFound = null;
      return;
    }
    this._employeesFound.forEach(e => e.fullName = `${e.firstName} ${e.surname}`)
  }

  onSubscribeToSearchByFullnameError(error: IMessage): void {
    this._isSearching = false;
    this.message.emit(error);
  }

  toggleSearch(searchByServiceNumber: boolean): void {
    if (searchByServiceNumber) {
      this._searchForm = this.initializeServiceNumberSearchForm();
    } else {
      this._searchForm = this.initializeFullnameSearchForm();
    }
    this._searchByServiceNumber = searchByServiceNumber;
    this._employeesFound = null;
  }

  initializeFullnameSearchForm(): FormGroup {
    return this._fb.group({
      firstName: [null, Validators.required],
      surname: [null, Validators.required]
    });
  }

  initializeServiceNumberSearchForm(): FormGroup {
    return this._fb.group({
      serviceNumber: [null, Validators.required]
    });
  }

  selectEmployee(employee: IEmployee): void {
    this.employee.emit(employee);
    this._employeesFound = null;
    this.toggleSearch(true);
  }

  setSearchMessage(messageType: messageType, message: string): void {
    let msg = <IMessage>{
      messageType: messageType,
      message: message,
      multiple: false
    };
    this.message.emit(msg);
  }

}
