import { TestBed } from '@angular/core/testing';

import { ModerationService } from './moderation.service';

describe('ModerationService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: ModerationService = TestBed.get(ModerationService);
    expect(service).toBeTruthy();
  });
});
