import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";
import { RouterModule, Routes } from "@angular/router";
import { EpmAuthGuard } from "../core/guards/epm-auth.guard";
import { ManagerDelegateGuard } from "../core/guards/manager-delegate.guard";
import { PlanApprovalComponent } from "./approval/plan-approval.component";
import { CopyPlanComponent } from "./copy-plan/copy-plan.component";
import { ManagerTransferPlanComponent } from "./manager-transfer-plan/manager-transfer-plan.component";
import { PlanComponent } from "./plan.component";
import { TransferPlanComponent } from "./transfer-plan/transfer-plan.component";

const routes: Routes = [
  { path: '', component: PlanComponent, canActivate: [ManagerDelegateGuard, EpmAuthGuard] }
  , { path: ':planId/approval', component: PlanApprovalComponent, canActivate: [EpmAuthGuard] }
  , { path: 'assignplantomanager', component: ManagerTransferPlanComponent, canActivate: [ManagerDelegateGuard, EpmAuthGuard] }
  , { path: 'copyplan', component: CopyPlanComponent, canActivate: [ManagerDelegateGuard, EpmAuthGuard] }
];

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class PlanRoutingModule {
  static components = [PlanComponent
    , TransferPlanComponent
    , PlanApprovalComponent
    , ManagerTransferPlanComponent
    , CopyPlanComponent
  ];
}
