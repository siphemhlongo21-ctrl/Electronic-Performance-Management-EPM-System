import { ISchedule } from ".";

export interface ICalendarDay{
  day: number;
  date: Date;
  schedules: ISchedule[];
  hasPassed: boolean;
  isToday: boolean;
}
