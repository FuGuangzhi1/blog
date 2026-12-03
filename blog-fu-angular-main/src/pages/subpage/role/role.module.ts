import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { RoleComponent } from './role.component';
import { RoleRoutes } from './role.routing';

// 修改人：fgz
// 修改时间：2026-12-03 21:13
// 修改内容：页面改为 nz-table + 弹窗表单，补上 CoreModule 与 NzUIModule。
@NgModule({
  imports: [
    RoleRoutes,
    CoreModule,
    NzUIModule
  ],
  declarations: [RoleComponent]
})
export class RoleModule { }
