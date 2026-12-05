import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { AiSettingComponent } from './aiSetting.component';
import { AiSettingRoutes } from './aiSetting.routing';

// 新增人：fgz 新增时间：2026-12-05 09:40
// 新增内容：AI 设置模块。
@NgModule({
  imports: [AiSettingRoutes, CoreModule, NzUIModule],
  declarations: [AiSettingComponent],
})
export class AiSettingModule {}
