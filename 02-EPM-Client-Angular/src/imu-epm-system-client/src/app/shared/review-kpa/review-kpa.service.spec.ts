import { TestBed } from '@angular/core/testing';

import { ReviewKpaService } from './review-kpa.service';

describe('ReviewKpaService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: ReviewKpaService = TestBed.get(ReviewKpaService);
    expect(service).toBeTruthy();
  });
});
