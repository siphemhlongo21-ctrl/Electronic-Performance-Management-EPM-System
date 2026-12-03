import { TestBed } from '@angular/core/testing';

import { ReviewObjectivesService } from './review-objectives.service';

describe('ReviewObjectivesService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: ReviewObjectivesService = TestBed.get(ReviewObjectivesService);
    expect(service).toBeTruthy();
  });
});
