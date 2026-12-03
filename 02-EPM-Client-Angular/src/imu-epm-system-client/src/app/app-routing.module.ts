import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

import { ManagerGuard } from './core/guards/manager.guard';
import { NotAuthorizedComponent } from './notauthorized/notauthorized.component';
import { DelegationComponent } from './delegation/delegation.component';
import { SignoutComponent } from './account/signout/signout.component';
import { NotificationComponent } from './notification/notification.component';
import { MeetingSchedulerComponent } from './scheduler/scheduler.component';
import { ViewPlanComponent } from './plan/view/view-plan.component';
import { ApprovalsComponent } from './approvals/approvals.component';
import { EpmAuthGuard } from './core/guards/epm-auth.guard';
import { MessageComponent } from './message/message.component';
import { NotFoundComponent } from './notfound/notFound.component';
import { AppComponent } from './app.component';
import { LabelControl } from './directives/controlName.directive';

const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'authentication', loadChildren: './authentication/authentication.module#AuthenticationModule' },
  { path: 'account', loadChildren: './account/account.module#AccountModule' },
  { path: 'dashboard', loadChildren: './dashboard/dashboard.module#DashboardModule'},
  { path: 'plan', loadChildren: './plan/plan.module#PlanModule'},
  { path: 'review', loadChildren: './review/review.module#ReviewModule'},
  { path: 'admin', loadChildren: './admin/admin.module#AdminModule'},
  { path: 'delegation', component: DelegationComponent, canActivate: [ManagerGuard, EpmAuthGuard] },
  { path: 'notauthorized', component: NotAuthorizedComponent },
  { path: 'approvals', component: ApprovalsComponent, canActivate: [EpmAuthGuard] },
  { path: 'schedule', component: MeetingSchedulerComponent, canActivate: [EpmAuthGuard] },
  { path: 'notifications', component: NotificationComponent, canActivate: [ManagerGuard, EpmAuthGuard] },
  { path: 'myplans', component: ViewPlanComponent, canActivate: [EpmAuthGuard] },
  { path: 'signout', component: SignoutComponent },
  { path: '**', redirectTo: '404' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {
  static components = [
    AppComponent,
    NotFoundComponent,
    NotAuthorizedComponent,
    DelegationComponent,
    MessageComponent,
    SignoutComponent,
    NotificationComponent,
    MeetingSchedulerComponent,
    ViewPlanComponent,
    ApprovalsComponent,
    LabelControl
  ];
}
