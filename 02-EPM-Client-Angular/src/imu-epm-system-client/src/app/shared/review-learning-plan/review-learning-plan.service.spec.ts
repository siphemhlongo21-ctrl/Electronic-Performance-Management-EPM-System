import { TestBed } from '@angular/core/testing';

import { ReviewLearningPlanService } from './review-learning-plan.service';

describe('ReviewLearningPlanService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: ReviewLearningPlanService = TestBed.get(ReviewLearningPlanService);
    expect(service).toBeTruthy();
  });
});
