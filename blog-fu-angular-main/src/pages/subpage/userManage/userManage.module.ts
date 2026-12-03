import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { UserManageComponent } from './userManage.component';
import { UserManageRoutes } from './userManage.routing';

// 修改人：fgz
// 修改时间：2026-12-03 21:06
// 修改内容：页面改为 nz-table 实现，补上 CoreModule（ngModel/ngFor）与 NzUIModule（表格/输入框/气泡确认）。
@NgModule({
  imports: [
    UserManageRoutes,
    CoreModule,
    NzUIModule
  ],
  declarations: [UserManageComponent]
})
export class UserManageModule { }
