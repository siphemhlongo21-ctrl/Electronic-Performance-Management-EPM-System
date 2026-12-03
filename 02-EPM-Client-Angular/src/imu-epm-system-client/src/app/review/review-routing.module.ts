import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";
import { RouterModule, Routes } from "@angular/router";
import { EpmAuthGuard } from "../core/guards/epm-auth.guard";
import { ManagerDelegateGuard } from "../core/guards/manager-delegate.guard";
import { ReviewApprovalComponent } from "./approval/review-approval.component";
import { FinalComponent } from "./final/final.component";
import { MidtermComponent } from "./midterm/midterm.component";
import { ModerationComponent } from "./moderation/moderation.component";

const routes: Routes = [
  { path: 'midterm', component: MidtermComponent, canActivate: [ManagerDelegateGuard, EpmAuthGuard] },
  { path: 'final', component: FinalComponent, canActivate: [ManagerDelegateGuard, EpmAuthGuard] },
  { path: 'moderation', component: ModerationComponent, canActivate: [ManagerDelegateGuard, EpmAuthGuard] },
  { path: ':reviewId/moderation', component: ModerationComponent, canActivate: [ManagerDelegateGuard, EpmAuthGuard] },
  { path: ':reviewId/final', component: FinalComponent, canActivate: [ManagerDelegateGuard, EpmAuthGuard] },
  { path: ':reviewId/signoff/:reviewType', component: ReviewApprovalComponent, canActivate: [EpmAuthGuard] },
];

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class ReviewRoutingModule {
  static components = [MidtermComponent
    , FinalComponent
    , ModerationComponent
    , ReviewApprovalComponent
  ];
}
