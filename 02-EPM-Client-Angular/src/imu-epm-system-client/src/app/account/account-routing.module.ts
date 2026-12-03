import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";
import { RouterModule, Routes } from "@angular/router";
import { EpmAuthGuard } from "../core/guards/epm-auth.guard";
import { AccountComponent } from "./account.component";
import { ActivateComponent } from "./activate/activate.component";
import { ChangePasswordComponent } from "./change-password/change-password.component";
import { ExpiredPasswordComponent } from "./expired-password/expired-password.component";
import { ForgotPasswordComponent } from "./forgot-password/forgot-password.component";
import { LoginComponent } from "./Login/login.component";
import { RegisterComponent } from "./register/register.component";

const routes: Routes = [
  { path: '', redirectTo: 'signin', pathMatch: 'full' },
  { path: 'signin', component: AccountComponent },
  { path: 'activation', component: ActivateComponent },
  { path: 'forgotpassword', component: ForgotPasswordComponent },
  { path: 'expiredpassword', component: ExpiredPasswordComponent },
  { path: 'changepassword', component: ChangePasswordComponent, canActivate: [EpmAuthGuard] }
];

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class AccountRoutingModule {
  static components = [AccountComponent
    , ForgotPasswordComponent
    , ExpiredPasswordComponent
    , ChangePasswordComponent
    , LoginComponent
    , RegisterComponent
    , ActivateComponent
  ];
}
