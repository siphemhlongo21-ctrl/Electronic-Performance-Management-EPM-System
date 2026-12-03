import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";
import { RouterModule, Routes } from "@angular/router";
import { EpmAuthGuard } from "../core/guards/epm-auth.guard";
import { DashboardComponent } from "./dashboard.component";
import { ModerationDashboardComponent } from "./moderation-dashboard/moderation-dashboard.component";
import { MyplanDashboardComponent } from "./myplan-dashboard/myplan-dashboard.component";
import { NoPlanDashboardComponent } from "./no-plan-dashboard/no-plan-dashboard.component";
import { ReviewStatusDashboardComponent } from "./review-status-dashboard/review-status-dashboard.component";

const routes: Routes = [
  { path: '', component: DashboardComponent, canActivate: [EpmAuthGuard]  }
];

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class DashboardRoutingModule {
  static components = [DashboardComponent
    , MyplanDashboardComponent
    , ReviewStatusDashboardComponent
    , NoPlanDashboardComponent
    , ModerationDashboardComponent
  ];
}
