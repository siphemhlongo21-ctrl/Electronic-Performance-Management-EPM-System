import { TestBed } from '@angular/core/testing';

import { ReviewCompetenciesService } from './review-competencies.service';

describe('ReviewCompetenciesService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: ReviewCompetenciesService = TestBed.get(ReviewCompetenciesService);
    expect(service).toBeTruthy();
  });
});
