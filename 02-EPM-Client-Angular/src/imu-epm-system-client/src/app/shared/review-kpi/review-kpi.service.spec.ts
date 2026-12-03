import { TestBed } from '@angular/core/testing';

import { ReviewKpiService } from './review-kpi.service';

describe('ReviewKpiService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: ReviewKpiService = TestBed.get(ReviewKpiService);
    expect(service).toBeTruthy();
  });
});
