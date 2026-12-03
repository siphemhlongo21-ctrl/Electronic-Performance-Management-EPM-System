import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../shared/shared.module';
import { AccountRoutingModule } from './account-routing.module';
import { RouterModule } from '@angular/router';

@NgModule({
  declarations: AccountRoutingModule.components,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    SharedModule,
    AccountRoutingModule
  ],
  exports: [RouterModule]
})
export class AccountModule { }
