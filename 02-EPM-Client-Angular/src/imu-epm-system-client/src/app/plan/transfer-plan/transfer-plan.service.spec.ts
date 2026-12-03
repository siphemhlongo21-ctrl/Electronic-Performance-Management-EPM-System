import { TestBed } from '@angular/core/testing';

import { TransferPlanService } from './transfer-plan.service';

describe('TransferPlanService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: TransferPlanService = TestBed.get(TransferPlanService);
    expect(service).toBeTruthy();
  });
});
