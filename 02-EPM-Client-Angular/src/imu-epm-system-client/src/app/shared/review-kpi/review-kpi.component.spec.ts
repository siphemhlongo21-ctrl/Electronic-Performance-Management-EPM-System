import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReviewKpiComponent } from './review-kpi.component';

describe('ReviewKpiComponent', () => {
  let component: ReviewKpiComponent;
  let fixture: ComponentFixture<ReviewKpiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReviewKpiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReviewKpiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
