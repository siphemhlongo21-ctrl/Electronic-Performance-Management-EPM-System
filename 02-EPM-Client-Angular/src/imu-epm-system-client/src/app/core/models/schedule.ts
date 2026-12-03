export interface ISchedule{
  scheduleId: number;
  serviceNumber: string;
  employeeFullName: string;
  managerServiceNumber: string;
  managerFullName: string;
  reviewPeriodId: number;
  title: string;
  notification: string;
  location: string;
  dateFrom: string;
  dateTo: string;
  dateScheduled: string;
}
