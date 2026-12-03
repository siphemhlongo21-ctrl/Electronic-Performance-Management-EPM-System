import { IKeyPerformanceIndicator } from './key-performance-indicator';

export interface IKeyPerformanceArea {
    reviewKeyPerformanceAreaId: number;
    reviewId: number;
    keyPerformanceArea: string;
    weighting: number;
    midTermScore: number;
    midTermWeightedScore: number;
    finalScore: number;
    finalWeightedScore: number;
    moderatorComment: string;
    managerComment: string;
    addedByServiceNumber: string;
    dateAdded: Date;
    reviewIndicators: IKeyPerformanceIndicator[];
}
