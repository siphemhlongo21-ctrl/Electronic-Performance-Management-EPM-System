export interface IReviewDelegation {
  delegationId: number;
  managerServiceNumber: string;
  delegateeServiceNumber: string;
  addedByServiceNumber: string;
  startDate: string;
  endDate: string;
  reviewPeriodId: number;
  reviewDelegationTypeId: number;
  description: string;
  isActive: boolean;
}
