import { del } from 'selenium-webdriver/http';

export class ReviewDelegation {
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
    constructor(delegationId: number, reviewDelegationTypeId: number, description: string, isActive: boolean) {
        this.delegationId = delegationId;
        this.reviewDelegationTypeId = reviewDelegationTypeId;
        this.description = description;
        this.isActive = isActive;
    }
}