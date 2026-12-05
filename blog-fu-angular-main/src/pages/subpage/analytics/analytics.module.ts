import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { AnalyticsComponent } from './analytics.component';
import { AnalyticsRoutes } from './analytics.routing';

// 新增人：fgz 新增时间：2026-12-05 10:00
// 新增内容：数据洞察模块。
@NgModule({
  imports: [AnalyticsRoutes, CoreModule, NzUIModule],
  declarations: [AnalyticsComponent],
})
export class AnalyticsModule {}
