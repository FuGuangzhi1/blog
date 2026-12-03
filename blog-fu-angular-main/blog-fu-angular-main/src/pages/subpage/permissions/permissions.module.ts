import { NgModule } from '@angular/core';
import { PermissionsComponent } from './permissions.component';
import { PermissionsRoutes } from './permissions.routing';

@NgModule({
  imports: [
    PermissionsRoutes
  ],
  declarations: [PermissionsComponent]
})
export class PermissionsModule { }
