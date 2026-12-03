import { BrowserModule } from '@angular/platform-browser';
import { APP_INITIALIZER, NgModule } from '@angular/core';
import { HttpClientModule } from '@angular/common/http';
import { MyDatePickerModule } from 'mydatepicker';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LabelControl } from './directives/controlName.directive';
import { HttpService } from './services/http.service';
import { DataTablesModule } from 'angular-datatables';
import { ConfigLoaderService } from './services/config-loader-service';
import { CoreModule } from './core/core.module';
import { SharedModule } from './shared/shared.module';
import { NotificationService } from './notification/notification.service';
@NgModule({
  declarations: AppRoutingModule.components,
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule,
    MyDatePickerModule,
    DataTablesModule,
    BrowserAnimationsModule,
    CoreModule,
    SharedModule
  ],
  exports: [
    LabelControl
  ],
  providers: [
    HttpService,
    NotificationService,
    {
      provide: APP_INITIALIZER,
      useFactory: appInitializerFactory,
      deps: [ConfigLoaderService],
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }

export function appInitializerFactory(configsLoaderService: ConfigLoaderService) {
  return () => configsLoaderService.loadConfigs();
}
