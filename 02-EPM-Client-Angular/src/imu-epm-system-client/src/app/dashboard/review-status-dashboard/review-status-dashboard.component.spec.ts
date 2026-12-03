import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReviewStatusDashboardComponent } from './review-status-dashboard.component';

describe('ReviewStatusDashboardComponent', () => {
  let component: ReviewStatusDashboardComponent;
  let fixture: ComponentFixture<ReviewStatusDashboardComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReviewStatusDashboardComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReviewStatusDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
