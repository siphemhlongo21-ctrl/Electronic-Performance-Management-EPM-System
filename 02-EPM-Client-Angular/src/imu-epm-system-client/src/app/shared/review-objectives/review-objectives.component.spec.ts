import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReviewObjectivesComponent } from './review-objectives.component';

describe('ReviewObjectivesComponent', () => {
  let component: ReviewObjectivesComponent;
  let fixture: ComponentFixture<ReviewObjectivesComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReviewObjectivesComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReviewObjectivesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
