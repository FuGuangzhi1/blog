import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { PermissionsComponent } from './permissions.component';
import { PermissionsRoutes } from './permissions.routing';

// 修改人：fgz
// 修改时间：2026-12-04 11:50
// 修改内容：权限管理页接入公共模块与 Ng-Zorro 组件（树、标签页、弹窗、下拉选择）。
@NgModule({
  imports: [PermissionsRoutes, CoreModule, NzUIModule],
  declarations: [PermissionsComponent],
})
export class PermissionsModule {}
