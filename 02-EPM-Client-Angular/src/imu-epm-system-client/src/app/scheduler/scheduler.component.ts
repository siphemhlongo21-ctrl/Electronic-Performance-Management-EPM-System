import { Component, OnInit, EventEmitter, Output, Inject, LOCALE_ID } from '@angular/core';
import { subDays, addDays, isSameDay, isSameMonth, getDay, lastDayOfMonth, getDate, startOfMonth, isAfter, isBefore, addMonths, subMonths } from 'date-fns';
import { EpmUser } from '../models';
import { FormBuilder, FormGroup, FormControl, Validators, AbstractControl } from '@angular/forms';
import { environment } from 'src/environments';
import { scheduleFormattedDate } from '../helpers/formatHelper';
import { IMyDpOptions } from 'mydatepicker';
import { DatePipe } from '@angular/common';
import * as $ from 'jquery';
import { SchedulerService } from './scheduler.service';
import { SigninService } from '../authentication/signin/signin.service';
import { ICalendarDay, IEmployee, IMessage, ISchedule, messageType } from '../core/models';
import { BehaviorSubject } from 'rxjs';

@Component({
  selector: 'app-custom-scheduler',
  templateUrl: 'scheduler.component.html',
  styleUrls: ['scheduler.component.css'],
  providers: [SchedulerService]
})

export class MeetingSchedulerComponent implements OnInit {
  days = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
  _today = new Date();
  _selectedDay = new Date();
  _firstWeekDays: ICalendarDay[] = null;
  _secondWeekDays: ICalendarDay[] = null;
  _thirdWeekDays: ICalendarDay[] = null;
  _fourthWeekDays: ICalendarDay[] = null;
  _fifthWeekDays: ICalendarDay[] = null;
  _sixthWeekDays: ICalendarDay[] = null;
  _rowTotal = 0;
  _isManager = false;
  _schedules: ISchedule[];
  _scheduleForm: FormGroup;
  _startPeriods: string[];
  _endPeriods: string[];
  _scheduleSaving = false;
  _searchedEmployee: IEmployee;
  _meetingBeingViewed: ISchedule;
  _fileDownloading = false;
  _loading = false;
  _loadingIndex = null;
  @Output() _message: IMessage = null;
  @Output() _mainMessage: IMessage = null;
  @Output() autoSearchSubject = new BehaviorSubject<string>(null);
  @Output() clearEmployeeSubject = new BehaviorSubject<boolean>(false);
  public myDatePickerOptions: IMyDpOptions = {
    // other options...
    dateFormat: 'yyyy-mm-dd',
    showTodayBtn: true,
    firstDayOfWeek: 'su',
    markCurrentDay: true
  };
  _user: EpmUser = null;
  constructor(@Inject(LOCALE_ID) private locale: string
    , private _signInService: SigninService
    , private _fb: FormBuilder
    , private _schedulerService: SchedulerService) {

  }

  ngOnInit(): void {
    this._signInService.setUser();
    this._signInService.$user.subscribe((user: EpmUser) => {
      this._user = user;
      if (this._user) {
        this._isManager = this._user.isManager;
        this.getMyMeetings(this._user.serviceNumber);
      }
    });
    this._scheduleForm = this.initializeScheduleForm();
    this.setStartPeriods();
    this.setEndPeriods();
  }

  initializeScheduleForm(): FormGroup {
    return this._fb.group({
      meetingDate: new FormControl(null, Validators.required),
      start: new FormControl('0', Validators.required),
      end: new FormControl('0', Validators.required),
      title: new FormControl(null, Validators.required),
      notification: new FormControl(null, Validators.required),
      location: new FormControl(null, Validators.required),
      dateScheduled: new FormControl(null),
      scheduleId: new FormControl(0)
    });
  }

  dayClicked(event: any, calendarDay: ICalendarDay) {
    this.setDate(scheduleFormattedDate(calendarDay.date), this.f.meetingDate);
    let target = event.target;
    this.removeElement();
    if (calendarDay.schedules == null) return;
    this.displaySchedules(target, calendarDay.schedules);
  }

  displaySchedules(target: any, schedules: ISchedule[]) {
    if (schedules == null) return;

    let scheduleDiv = document.createElement('div');
    scheduleDiv.setAttribute('class', 'row fc-schedule bg-primary');
    let unOrderedlistElement = document.createElement('ul');
    schedules.forEach(schedule => {
      let listElement = document.createElement('li');
      this.addMeetingInfo(schedule, listElement);
      this.addActions(schedule, listElement);
      unOrderedlistElement.appendChild(listElement);
    });
    scheduleDiv.appendChild(unOrderedlistElement);
    $(target).closest('.row .seven-cols').after(scheduleDiv);
  }


  addActions(schedule: ISchedule, listElement: Element) {
    this.addDownloadIcon(schedule, listElement);
    if (schedule.managerServiceNumber != this._user.serviceNumber) return;
    if (isBefore(schedule.dateFrom, this._today)) return;
    this.addEditIcon(schedule, listElement);
    this.addDeleteIcon(schedule, listElement);
  }

  addDownloadIcon(schedule: ISchedule, listElement: Element) {
    let downloadIcon = document.createElement('i');
    downloadIcon.setAttribute('class', 'fa fa fa-download');
    downloadIcon.setAttribute('style', 'cursor: pointer;');
    downloadIcon.setAttribute('title', 'Download Invitation');
    downloadIcon.onclick = () => {
      this.downloadMeetingCard(schedule);
    }
    listElement.appendChild(downloadIcon);
  }

  addEditIcon(schedule: ISchedule, listElement: Element) {
    let editIcon = document.createElement('i');
    editIcon.setAttribute('class', 'fa fa-fw fa-pencil-square-o');
    editIcon.setAttribute('style', 'cursor: pointer;');
    editIcon.setAttribute('title', 'Edit Meeting');
    editIcon.onclick = () => {
      this.editMeeting(schedule);
    }
    listElement.appendChild(editIcon);
  }

  addDeleteIcon(schedule: ISchedule, listElement: Element) {
    let deleteIcon = document.createElement('i');
    deleteIcon.setAttribute('class', 'fa fa-fw fa-trash text-danger');
    deleteIcon.setAttribute('style', 'cursor: pointer;');
    deleteIcon.setAttribute('title', 'Delete Meeting');
    deleteIcon.onclick = () => {
      this.deleteMeeting(schedule.scheduleId);
    }
    listElement.appendChild(deleteIcon);
  }

  addMeetingInfo(schedule: ISchedule, listElement: Element) {
    let linkButton = document.createElement('button');
    linkButton.setAttribute('class', 'btn btn-link');
    linkButton.setAttribute('style', 'color: #FFF;');
    linkButton.onclick = () => {
      this.viewMeeting(schedule);
    }

    linkButton.innerHTML = `<b>${new DatePipe(this.locale).transform(
      schedule.dateFrom,
      'hh:mm a',
      this.locale
    )}</b> ${schedule.employeeFullName} - ${schedule.title}`;
    listElement.appendChild(linkButton);
  }

  downloadMeetingCard(schedule: ISchedule) {
    let url = `${environment.epmApiBaseUrl}/notifications/schedules/${schedule.scheduleId}/download`;
    var link = document.createElement('a');
    if (typeof link.download === 'string') {
      link.href = url;
      link.setAttribute('download', 'true');
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
    } else {
      window.open(url, '_blank');
    }

  }

  viewMeeting(meeting: ISchedule) {
    if (meeting == null) return;
    this._meetingBeingViewed = meeting;
    document.getElementById('openViewModal').click();
  }


  removeElement() {
    var elements = document.getElementsByClassName('fc-schedule');
    for (var i = 0; i < elements.length; i++) {
      $(elements[i]).remove();
    }
  }

  onDayStartChange(start: string) {
    if (start == '0') {
      this.f.start.setErrors(Validators.required);
      return;
    }
    this.f.start.setValue(start);
  }

  onDayEndChange(end: string) {
    if (end == '0') {
      this.f.end.setErrors(Validators.required);
      return;
    }
    this.f.end.setValue(end);
  }

  setDate(date: string, control: AbstractControl) {
    if (!date) return;
    let year = parseInt(date.substring(0, 4));
    let month = parseInt(date.substring(7, 5));
    let day = parseInt(date.substring(10, 8));
    control.patchValue({
      date: {
        year: year,
        month: month,
        day: day
      },
      formatted: scheduleFormattedDate(new Date(date))
    });

  }

  get canScheduleMeeting(): boolean {
    if (this._searchedEmployee
      && this._user
      && this._user.serviceNumber != this._searchedEmployee.serviceNumber) return true;
    return false;
  }

  scheduleMeeting() {
    if (this._user.serviceNumber == this._searchedEmployee.serviceNumber) {
      this.setMessage(messageType.error, 'You cannot schedule a meeting with yourself.');
      return;
    }
    let schedule = <ISchedule>{
      scheduleId: this.f.scheduleId.value,
      serviceNumber: this._searchedEmployee.serviceNumber,
      managerServiceNumber: this._user.serviceNumber,
      title: this.f.title.value,
      notification: this.f.notification.value,
      location: this.f.location.value,
      dateFrom: this.f.meetingDate.value.formatted + " " + this.f.start.value,
      dateTo: this.f.meetingDate.value.formatted + " " + this.f.end.value,
      dateScheduled: this.f.dateScheduled.value
    };
    this.startLoading(1);
    this._schedulerService.scheduleMeeting(schedule)
      .subscribe({
        next: this.onMeetingScheduled.bind(this),
        error: this.onMeetingScheduleError.bind(this)
      });
  }

  onMeetingScheduled(): void {
    this.stopLoading();
    this.setMessage(messageType.success, 'Meeting scheduled.');
    this.getMyMeetings(this._user.serviceNumber);
  }

  onMeetingScheduleError(error: IMessage): void {
    this.stopLoading();
    this._message = error;
  }

  editMeeting(schedule: ISchedule) {
    if (schedule == null) return;
    this.autoSearchSubject.next(schedule.serviceNumber);
    this.f.start.setValue(this.getTime(schedule.dateFrom));
    this.f.end.setValue(this.getTime(schedule.dateTo));
    this.f.scheduleId.setValue(schedule.scheduleId);
    this.f.title.setValue(schedule.title);
    this.f.notification.setValue(schedule.notification);
    this.f.location.setValue(schedule.location);
    this.f.dateScheduled.setValue(schedule.dateScheduled);
    this.setDate(scheduleFormattedDate(new Date(schedule.dateFrom)), this.f.meetingDate);
    if (new Date(schedule.dateTo) < new Date()) {
      this._scheduleForm.disable();
    } else {
      this._scheduleForm.enable();
    }

    document.getElementById('openMeetingModal').click();
  }

  getTime(dateTime: string) {
    let date = new Date(dateTime);
    let hour = date.getHours();
    let minutes = date.getMinutes();
    let formatedHour = hour.toString().length == 1 ? `0${hour}` : hour;
    let formattedMinutes = minutes.toString().length == 1 ? `0${minutes}` : minutes;
    return formatedHour + ':' + formattedMinutes;
  }

  deleteMeeting(scheduleId: number) {
    if (!confirm('Are you sure you want to delete meeting?')) return;
    this._schedulerService.deleteMeeting(scheduleId)
      .subscribe({
        next: this.onMeetingDeleted.bind(this),
        error: this.onMeetingDeleteError.bind(this)
      });
  }

  onMeetingDeleted(): void {
    this.getMyMeetings(this._user.serviceNumber);
  }

  onMeetingDeleteError(error: IMessage): void {
    this._message = error;
  }

  onChosenEmployee(employee: IEmployee) {
    this._searchedEmployee = employee;
  }

  setStartPeriods() {
    this._startPeriods = [];
    for (var i = 0; i < 12; i++) {
      let dayStart = 6 + i;
      let start = dayStart.toString().length == 1 ? `0${dayStart}` : dayStart;
      this._startPeriods.push(`${start}:00`);
      this._startPeriods.push(`${start}:30`);
    }
  }

  setEndPeriods() {
    this._endPeriods = [];
    for (var i = 0; i < 13; i++) {
      let dayEnd = 6 + i;
      let end = dayEnd.toString().length == 1 ? `0${dayEnd}` : dayEnd;
      if (dayEnd != 6) this._endPeriods.push(`${end}:00`);
      if (dayEnd != 18) this._endPeriods.push(`${end}:30`);
    }
  }

  getMyMeetings(serviceNumber: string) {
    this.clearCalendar();
    $('.fc-schedule').remove();
    this.startLoading(0);
    this._schedulerService.getMyMeetings(serviceNumber)
      .subscribe({
        next: this.onRetrievingMeetings.bind(this),
        error: this.onRetrievingMeetingsError.bind(this)
      });
  }

  onRetrievingMeetings(schedules: ISchedule[]): void {
    this.stopLoading();
    this._mainMessage = null;
    this._schedules = schedules;
    this.generateCalenderTemplate();
  }

  onRetrievingMeetingsError(error: IMessage): void {
    this.stopLoading();
    this._mainMessage = error;
  }

  clearCalendar() {
    this._firstWeekDays = null;
    this._secondWeekDays = null;
    this._thirdWeekDays = null;
    this._fourthWeekDays = null;
    this._fifthWeekDays = null;
    this._sixthWeekDays = null;
    this._mainMessage = null;
  }
  generateCalenderTemplate() {
    let monthStart = startOfMonth(this._selectedDay);
    let calendarStartDate = subDays(monthStart, getDay(monthStart));
    let monthEnd = lastDayOfMonth(this._selectedDay);
    this.setFirstWeek(calendarStartDate, this._schedules);
    this.setSecondWeek(addDays(calendarStartDate, 7), this._schedules);
    this.setThirdWeek(addDays(calendarStartDate, 14), this._schedules);
    this.setFourthWeek(addDays(calendarStartDate, 21), this._schedules);
    this.setFifthWeek(addDays(calendarStartDate, 28), this._schedules);
    this.setSixthWeek(addDays(calendarStartDate, 35), this._schedules);
  }

  setFirstWeek(calendarStartDate: Date, schedules: ISchedule[]) {
    let cellDate = calendarStartDate;
    this._firstWeekDays = [];
    let weekSchedules: ISchedule[];
    let count = 0;
    for (var i = 0; i < 7; i++) {
      if (schedules != null) {
        schedules.sort((a, b) => {
          return new Date(a.dateFrom) < new Date(b.dateFrom) ? -1 : 1;
        });
        schedules.forEach(schedule => {
          if (isSameDay(schedule.dateFrom, cellDate)) {
            if (count == 0) {
              weekSchedules = [];
              count += 1;
            }
            weekSchedules.push(schedule);
          }
        });
      }
      let hasPassed = isSameDay(cellDate, this._today) || isAfter(cellDate, this._today) ? false : true;
      let calendarDay = <ICalendarDay>{
        day: getDate(cellDate),
        date: cellDate,
        schedules: weekSchedules,
        hasPassed: hasPassed,
        isToday: isSameDay(this._today, cellDate)
      }
      this._firstWeekDays.push(calendarDay);
      weekSchedules = null;
      count = 0;
      cellDate = addDays(cellDate, 1);
    }
    this._rowTotal += 1;
  }

  setSecondWeek(weekStartDate: Date, schedules: ISchedule[]) {
    let cellDate = weekStartDate;
    this._secondWeekDays = [];
    let weekSchedules: ISchedule[];
    let count = 0;
    for (var i = 0; i < 7; i++) {
      if (schedules != null) {
        schedules.sort((a, b) => {
          return new Date(a.dateFrom) < new Date(b.dateFrom) ? -1 : 1;
        });
        schedules.forEach(schedule => {
          if (isSameDay(schedule.dateFrom, cellDate)) {
            if (count == 0) {
              weekSchedules = [];
              count += 1;
            }
            weekSchedules.push(schedule);
          }
        });
      }
      let hasPassed = isSameDay(cellDate, this._today) || isAfter(cellDate, this._today) ? false : true;
      let calendarDay = <ICalendarDay>{
        day: getDate(cellDate),
        date: cellDate,
        schedules: weekSchedules,
        hasPassed: hasPassed,
        isToday: isSameDay(this._today, cellDate)
      }
      this._secondWeekDays.push(calendarDay);
      weekSchedules = null;
      count = 0;
      cellDate = addDays(cellDate, 1);
    }
    this._rowTotal += 1;
  }

  setThirdWeek(weekStartDate: Date, schedules: ISchedule[]) {
    let cellDate = weekStartDate;
    this._thirdWeekDays = [];
    let weekSchedules: ISchedule[];
    let count = 0;
    for (var i = 0; i < 7; i++) {
      if (schedules != null) {
        schedules.sort((a, b) => {
          return new Date(a.dateFrom) < new Date(b.dateFrom) ? -1 : 1;
        });
        schedules.forEach(schedule => {
          if (isSameDay(schedule.dateFrom, cellDate)) {
            if (count == 0) {
              weekSchedules = [];
              count += 1;
            }
            weekSchedules.push(schedule);
          }
        });
      }
      let hasPassed = isSameDay(cellDate, this._today) || isAfter(cellDate, this._today) ? false : true;
      let calendarDay = <ICalendarDay>{
        day: getDate(cellDate),
        date: cellDate,
        schedules: weekSchedules,
        hasPassed: hasPassed,
        isToday: isSameDay(this._today, cellDate)
      }
      this._thirdWeekDays.push(calendarDay);
      weekSchedules = null;
      count = 0;
      cellDate = addDays(cellDate, 1);
    }
    this._rowTotal += 1;
  }

  setFourthWeek(weekStartDate: Date, schedules: ISchedule[]) {
    let cellDate = weekStartDate;
    this._fourthWeekDays = [];
    let weekSchedules: ISchedule[];
    let count = 0;
    for (var i = 0; i < 7; i++) {
      if (schedules != null) {
        schedules.sort((a, b) => {
          return new Date(a.dateFrom) < new Date(b.dateFrom) ? -1 : 1;
        });
        schedules.forEach(schedule => {
          if (isSameDay(schedule.dateFrom, cellDate)) {
            if (count == 0) {
              weekSchedules = [];
              count += 1;
            }
            weekSchedules.push(schedule);
          }
        });
      }
      let hasPassed = isSameDay(cellDate, this._today) || isAfter(cellDate, this._today) ? false : true;
      let calendarDay = <ICalendarDay>{
        day: getDate(cellDate),
        date: cellDate,
        schedules: weekSchedules,
        hasPassed: hasPassed,
        isToday: isSameDay(this._today, cellDate)
      }
      this._fourthWeekDays.push(calendarDay);
      weekSchedules = null;
      count = 0;
      cellDate = addDays(cellDate, 1);
    }
    this._rowTotal += 1;
  }

  setFifthWeek(weekStartDate: Date, schedules: ISchedule[]) {
    if (getDate(weekStartDate) == 0 && !isSameMonth(this._selectedDay, weekStartDate)) return;
    let cellDate = weekStartDate;
    this._fifthWeekDays = [];
    let weekSchedules: ISchedule[];
    let count = 0;
    for (var i = 0; i < 7; i++) {
      if (schedules != null) {
        schedules.sort((a, b) => {
          return new Date(a.dateFrom) < new Date(b.dateFrom) ? -1 : 1;
        });
        schedules.forEach(schedule => {
          if (isSameDay(schedule.dateFrom, cellDate)) {
            if (count == 0) {
              weekSchedules = [];
              count += 1;
            }
            weekSchedules.push(schedule);
          }
        });
      }
      let hasPassed = isSameDay(cellDate, this._today) || isAfter(cellDate, this._today) ? false : true;
      let calendarDay = <ICalendarDay>{
        day: getDate(cellDate),
        date: cellDate,
        schedules: weekSchedules,
        hasPassed: hasPassed,
        isToday: isSameDay(this._today, cellDate)
      }
      this._fifthWeekDays.push(calendarDay);
      weekSchedules = null;
      count = 0;
      cellDate = addDays(cellDate, 1);
    }

  }

  setSixthWeek(weekStartDate: Date, schedules: ISchedule[]) {
    if (getDate(weekStartDate) != 0 && isSameMonth(this._selectedDay, weekStartDate)) {
      let cellDate = weekStartDate;
      this._sixthWeekDays = [];
      let weekSchedules: ISchedule[];
      let count = 0;
      for (var i = 0; i < 7; i++) {
        if (schedules != null) {
          schedules.sort((a, b) => {
            return new Date(a.dateFrom) < new Date(b.dateFrom) ? -1 : 1;
          });
          schedules.forEach(schedule => {
            if (isSameDay(schedule.dateFrom, cellDate)) {
              if (count == 0) {
                weekSchedules = [];
                count += 1;
              }
              weekSchedules.push(schedule);
            }
          });
        }
        let hasPassed = isSameDay(cellDate, this._today) || isAfter(cellDate, this._today) ? false : true;
        let calendarDay = <ICalendarDay>{
          day: getDate(cellDate),
          date: cellDate,
          schedules: weekSchedules,
          hasPassed: hasPassed,
          isToday: isSameDay(this._today, cellDate)
        }
        this._sixthWeekDays.push(calendarDay);
        weekSchedules = null;
        count = 0;
        cellDate = addDays(cellDate, 1);
      }
    }

  }

  previousMonthClicked() {
    this._selectedDay = subMonths(this._selectedDay, 1);
    this.getMyMeetings(this._user.serviceNumber);
  }

  todayClicked() {
    this._today = new Date();
    if (isSameMonth(this._selectedDay, this._today)) return;
    this._selectedDay = this._today;
    this.getMyMeetings(this._user.serviceNumber);
  }

  nextMonthClicked() {
    this._selectedDay = addMonths(this._selectedDay, 1);
    this.getMyMeetings(this._user.serviceNumber);
  }

  get f() { return this._scheduleForm.controls; }

  clearMeetingSchedule() {
    this.clearEmployeeSubject.next(true);
    this._scheduleForm.reset();
    this.f.end.setValue('0');
    this.f.start.setValue('0');
    this._message = null;
    this._searchedEmployee = null;
  }

  setMessage(messageType: messageType, message: string): void {
    this._message = <IMessage>{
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
  onMessage(message: IMessage): void {
    this._message = message;
  }
}
