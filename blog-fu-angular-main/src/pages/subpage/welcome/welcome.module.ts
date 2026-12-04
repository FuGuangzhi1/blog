import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { WelcomeComponent } from './welcome.component';
import { WelcomeRoutes } from './welcome.routing';

// 修改人：fgz
// 修改时间：2026-12-04 11:28
// 修改内容：首页接入公共模块与 Ng-Zorro 组件，支持统计卡片与列表展示。
@NgModule({
  imports: [WelcomeRoutes, CoreModule, NzUIModule],
  declarations: [WelcomeComponent],
})
export class WelcomeModule {}
