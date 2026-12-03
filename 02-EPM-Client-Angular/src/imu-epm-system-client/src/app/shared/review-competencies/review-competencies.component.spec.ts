import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReviewCompetenciesComponent } from './review-competencies.component';

describe('ReviewCompetenciesComponent', () => {
  let component: ReviewCompetenciesComponent;
  let fixture: ComponentFixture<ReviewCompetenciesComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReviewCompetenciesComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReviewCompetenciesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
