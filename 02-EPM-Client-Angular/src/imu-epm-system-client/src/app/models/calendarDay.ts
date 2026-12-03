import { Schedule } from './schedule';

export class CalendarDay{
    day: number;
    date: Date;
    schedules: Schedule[];
    hasPassed: boolean;
    isToday: boolean;
    constructor(day:number, date:Date, schedules:Schedule[], hasPassed: boolean, isToday: boolean){
        this.day = day;
        this.date = date;
        this.schedules = schedules;
        this.hasPassed =  hasPassed;
        this.isToday = isToday;
    }
}