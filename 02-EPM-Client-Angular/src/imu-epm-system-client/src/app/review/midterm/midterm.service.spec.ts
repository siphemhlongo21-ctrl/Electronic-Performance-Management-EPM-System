import { TestBed } from '@angular/core/testing';

import { MidtermService } from './midterm.service';

describe('MidtermService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: MidtermService = TestBed.get(MidtermService);
    expect(service).toBeTruthy();
  });
});
