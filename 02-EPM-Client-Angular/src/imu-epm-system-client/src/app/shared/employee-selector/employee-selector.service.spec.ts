import { TestBed } from '@angular/core/testing';

import { EmployeeSelectorService } from './employee-selector.service';

describe('EmployeeSelectorService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: EmployeeSelectorService = TestBed.get(EmployeeSelectorService);
    expect(service).toBeTruthy();
  });
});
