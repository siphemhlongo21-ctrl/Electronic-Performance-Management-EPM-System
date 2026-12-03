import { AbstractControl } from '@angular/forms';
import { IMyDate, IMyDateModel } from 'mydatepicker';

export function randomString(length: number): string {
  var result = '';
  var characters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
  var charactersLength = characters.length;
  for (var i = 0; i < length; i++) {
    result += characters.charAt(Math.floor(Math.random() * charactersLength));
  }
  return result;
}

export function setMyDatepickerDate(date: string, control: AbstractControl) {
  if (!date) return;
  let year = parseInt(date.substring(0, 4));
  let month = parseInt(date.substring(7, 5));
  let day = parseInt(date.substring(10, 8));
  let sDay = day.toString().length == 2 ? day.toString() : `0${day}`;
  let sMonth = month.toString().length == 2 ? month.toString() : `0${month}`;

  control.patchValue({
    date: {
      year: year,
      month: month,
      day: day
    },
    formatted: `${sDay}-${sMonth}-${year}`
  });
}

export function setMyDatepickerMonth(formattedMonth: string, control: AbstractControl) {
  if (!formattedMonth) return;
  control.patchValue({
    date: {
      year: parseInt(formattedMonth.substring(3, 7)),
      month: parseInt(formattedMonth.substring(0, 2)),
      day: 2
    },
    formatted: `${formattedMonth.substring(0, 2)}-${formattedMonth.substring(3, 7)}`
  });
}

export function toMyDatepickerDate(date: string): IMyDateModel { //date = yyyy-mm-dd
  if (!date) return;
  let year = parseInt(date.substring(0, 4));
  let month = parseInt(date.substring(5, 7));
  let day = parseInt(date.substring(10, 8));
  let sDay = day.toString().length == 2 ? day.toString() : `0${day}`;
  let sMonth = month.toString().length == 2 ? month.toString() : `0${month}`;
  return <IMyDateModel>{
    date: <IMyDate>{
      year: year,
      month: month,
      day: day
    },
    formatted: `${sDay}-${sMonth}-${year}`
  };
}

export function formattedDateString(date: Date): string {
  if (date === null) return null;
  let dateString = date.toString();
  return dateString.substring(8, 10)
    + '-'
    + dateString.substring(5, 7)
    + '-'
    + dateString.substring(0, 4);

}

export function formattedDateTimeString(date: Date): string {
  if (date === null) return null;
  let dateString = date.toString();
  return dateString.substring(8, 10)
    + '-'
    + dateString.substring(5, 7)
    + '-'
    + dateString.substring(0, 4)
    +' '
    + dateString.substring(11, 16);
}

export function toJsDate(formattedShortDate: string): Date {
  if (formattedShortDate === null) return null;
  formattedShortDate = formattedShortDate.replace(/[^ -~]/g, '');
  if (formattedShortDate.length != 10) return;
  const date = `${formattedShortDate.substring(6, 10)}-${formattedShortDate.substring(3, 5)}-${formattedShortDate.substring(0, 2)}`;
  return new Date(date);
}

export function parseJwt(token) {
  var base64Url = token.split('.')[1];
  var base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
  var jsonPayload = decodeURIComponent(atob(base64).split('').map(function (c) {
    return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
  }).join(''));

  return JSON.parse(jsonPayload);
}


