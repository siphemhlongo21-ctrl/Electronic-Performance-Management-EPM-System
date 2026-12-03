import { TestBed } from '@angular/core/testing';

import { ReviewApprovalUploadService } from './review-approval-upload.service';

describe('ReviewApprovalUploadService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: ReviewApprovalUploadService = TestBed.get(ReviewApprovalUploadService);
    expect(service).toBeTruthy();
  });
});
