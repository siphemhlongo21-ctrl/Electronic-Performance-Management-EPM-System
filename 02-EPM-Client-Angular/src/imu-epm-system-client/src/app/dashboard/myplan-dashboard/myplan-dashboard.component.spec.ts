import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { MyplanDashboardComponent } from './myplan-dashboard.component';

describe('MyplanDashboardComponent', () => {
  let component: MyplanDashboardComponent;
  let fixture: ComponentFixture<MyplanDashboardComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ MyplanDashboardComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(MyplanDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
