import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { PersonalInfoComponent } from './personalInfo.component';
import { PersonalInfoRoutes } from './personalInfo.routing';

// 修改人：fgz
// 修改时间：2026-12-04 11:40
// 修改内容：个人信息页接入公共模块与 Ng-Zorro 组件。
@NgModule({
  imports: [PersonalInfoRoutes, CoreModule, NzUIModule],
  declarations: [PersonalInfoComponent],
})
export class PersonalInfoModule {}
