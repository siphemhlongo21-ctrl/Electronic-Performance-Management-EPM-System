import { ReviewIndicator } from './ReviewIndicator';

export class KeyPerformanceArea {
    reviewKeyPerformanceAreaId: number;
    reviewId: number;
    keyPerformanceArea: string;
    weighting: number;
    midTermScore: number;
    midTermWeightedScore: number;
    finalScore: number;
    finalWeightedScore: number;
    moderatorComment: string;
    report: string;
    managerComment: string;
    addedByServiceNumber: string;
    dateAdded: Date;
    reviewIndicators: ReviewIndicator[];
    isEditing = false;
}