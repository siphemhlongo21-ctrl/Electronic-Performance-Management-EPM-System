import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";
import { RouterModule, Routes } from "@angular/router";
import { AuthenticationComponent } from "./authentication.component";
import { CallbackComponent } from "./callback/callback.component";
import { SigninComponent } from "./signin/signin.component";
import { WindowsAuthenticationComponent } from "./windows-authentication/windows-authentication.component";

const routes: Routes = [
  { path: '', component: AuthenticationComponent },
  { path: 'signin', component: SigninComponent },
  { path: 'winauth', component: WindowsAuthenticationComponent },
  { path: 'callback', component: CallbackComponent }
];

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class AuthenticationRoutingModule {
  static components = [AuthenticationComponent
    , WindowsAuthenticationComponent
    , SigninComponent
    , CallbackComponent
  ];
}
