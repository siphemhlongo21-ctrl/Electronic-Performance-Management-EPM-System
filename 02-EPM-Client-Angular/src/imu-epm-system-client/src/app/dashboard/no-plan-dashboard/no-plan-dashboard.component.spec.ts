import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { NoPlanDashboardComponent } from './no-plan-dashboard.component';

describe('NoPlanDashboardComponent', () => {
  let component: NoPlanDashboardComponent;
  let fixture: ComponentFixture<NoPlanDashboardComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ NoPlanDashboardComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(NoPlanDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
