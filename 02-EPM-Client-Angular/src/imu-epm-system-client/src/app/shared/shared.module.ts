import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ControlMessageComponent } from './control-message/control-message.component';
import { RequiredLabelComponent } from './required-label/required-label.component';
import { EpmMessageComponent } from './message/message.component';
import { EmployeeSelectorComponent } from './employee-selector/employee-selector.component';
import { ReactiveFormsModule } from '@angular/forms';
import { ReviewObjectivesComponent } from './review-objectives/review-objectives.component';
import { ReviewCompetenciesComponent } from './review-competencies/review-competencies.component';
import { ReviewLearningPlanComponent } from './review-learning-plan/review-learning-plan.component';
import { MyDatePickerModule } from 'mydatepicker';
import { ReviewApprovalUploadComponent } from './review-approval-upload/review-approval-upload.component';
import { EmployeeSearchComponent } from './employee-search/employee-search.component';
import { ReviewKpaComponent } from './review-kpa/review-kpa.component';
import { ReviewKpiComponent } from './review-kpi/review-kpi.component';
import { UploadComponent } from './upload/upload.component';
import { DataTablesModule } from 'angular-datatables';
import { EmployeeDetailsComponent } from './employee-details/employee-details.component';
import { ViewObjectivesComponent } from './view-objectives/view-objectives.component';
import { ViewKpaComponent } from './view-kpa/view-kpa.component';

@NgModule({
  declarations: [ControlMessageComponent
    , EpmMessageComponent
    , RequiredLabelComponent
    , EmployeeSelectorComponent
    , ReviewObjectivesComponent
    , ReviewCompetenciesComponent
    , ReviewLearningPlanComponent
    , ReviewApprovalUploadComponent
    , EmployeeSearchComponent
    , ReviewKpaComponent
    , ReviewKpiComponent
    , UploadComponent
    , EmployeeDetailsComponent
    , ViewObjectivesComponent
    , ViewKpaComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MyDatePickerModule,
    DataTablesModule
  ],
  exports: [ControlMessageComponent
    , EpmMessageComponent
    , RequiredLabelComponent
    , EmployeeSelectorComponent
    , ReviewObjectivesComponent
    , ReviewCompetenciesComponent
    , ReviewLearningPlanComponent
    , ReviewApprovalUploadComponent
    , EmployeeSearchComponent
    , ReviewKpaComponent
    , ReviewKpiComponent
    , UploadComponent
    , EmployeeDetailsComponent
    , ViewObjectivesComponent
    , ViewKpaComponent]
})
export class SharedModule { }
