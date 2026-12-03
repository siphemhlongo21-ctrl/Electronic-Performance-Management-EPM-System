export class ApiResponse{
    version: string;
    statusCode: number;
    errorMessages: string[];
    result: any;
    timeStamp: Date;
    size: number;
};