import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReviewKpaComponent } from './review-kpa.component';

describe('ReviewKpaComponent', () => {
  let component: ReviewKpaComponent;
  let fixture: ComponentFixture<ReviewKpaComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReviewKpaComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReviewKpaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
