import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AdminViewPlanComponent } from './admin-view-plan.component';

describe('AdminViewPlanComponent', () => {
  let component: AdminViewPlanComponent;
  let fixture: ComponentFixture<AdminViewPlanComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AdminViewPlanComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AdminViewPlanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
