export interface IReviewException {
  reviewExceptionId: number;
  exceptionServiceNumber: string;
  fullNameExceptionEmployee: string;
  addedByServiceNumber: string;
  fullNameAddedByPerson: string;
  dateAdded: string;
  exceptionStartDate: string;
  exceptionEndDate: string;
  reviewPeriodId: number;
  period: string;
  reviewExceptionTypeId: number;
  reviewStage: string;
}

export interface IReviewExceptionView {
  totalResults: number;
  filteredResults: number;
  data: IReviewException[]
}

export interface IReviewExceptionType{
  reviewExceptionTypeId: number;
  description: string;
}
