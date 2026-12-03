import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { DashboardComponent } from './dashboard.component';
import { DashboardRoutingModule } from './dashboard-routing.module';
import { ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../shared/shared.module';
import { DataTablesModule } from 'angular-datatables';

@NgModule({
  declarations: DashboardRoutingModule.components,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    SharedModule,
    DataTablesModule
  ],
  exports: [ DashboardRoutingModule ]
})
export class DashboardModule{

  constructor() {
  }
}
