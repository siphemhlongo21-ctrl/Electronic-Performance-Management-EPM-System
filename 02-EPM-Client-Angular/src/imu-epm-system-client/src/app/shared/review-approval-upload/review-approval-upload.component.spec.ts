import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReviewApprovalUploadComponent } from './review-approval-upload.component';

describe('ReviewApprovalUploadComponent', () => {
  let component: ReviewApprovalUploadComponent;
  let fixture: ComponentFixture<ReviewApprovalUploadComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReviewApprovalUploadComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReviewApprovalUploadComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
