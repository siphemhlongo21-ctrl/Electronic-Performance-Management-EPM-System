export class Review{
    reviewId: number;
    periodId : number;
    serviceNumber: string;
    managerServiceNumber: string;
    moderatorServiceNumber: string;
    reviewStatusId: number;
    addedByServiceNumber: string;
    dateCreated: Date;
    isLocked: boolean;
}