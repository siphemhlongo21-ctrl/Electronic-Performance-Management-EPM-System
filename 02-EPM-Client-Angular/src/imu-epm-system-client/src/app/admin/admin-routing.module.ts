import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";
import { RouterModule, Routes } from "@angular/router";
import { AdminGuard } from "../core/guards/admin.guard";
import { EpmAuthGuard } from "../core/guards/epm-auth.guard";
import { AdminViewPlanComponent } from "./admin-view-plan/admin-view-plan.component";
import { AdministratorComponent } from "./administrator/administrator.component";
import { FinancialYearComponent } from "./financial-year/financial-year.component";
import { ReviewExceptionComponent } from "./review-exception/review-exception.component";
import { TransferEmployeePlanComponent } from "./transfer-plan/transferPlan.component";
const routes: Routes = [
  { path: 'financialyears', component: FinancialYearComponent, canActivate: [AdminGuard, EpmAuthGuard] },
  { path: 'transferplan', component: TransferEmployeePlanComponent, canActivate: [AdminGuard, EpmAuthGuard] },
  { path: 'administrator', component: AdministratorComponent, canActivate: [AdminGuard, EpmAuthGuard] },
  { path: 'viewplan', component: AdminViewPlanComponent, canActivate: [AdminGuard, EpmAuthGuard] },
  { path: 'exceptions', component: ReviewExceptionComponent, canActivate: [AdminGuard, EpmAuthGuard] },
];

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class AdminRoutingModule {
  static components = [
    FinancialYearComponent,
    TransferEmployeePlanComponent,
    AdministratorComponent,
    AdminViewPlanComponent,
    ReviewExceptionComponent
  ];
}
