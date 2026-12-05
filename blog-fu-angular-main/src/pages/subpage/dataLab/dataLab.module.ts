import { NgModule } from '@angular/core';
import { ScrollingModule } from '@angular/cdk/scrolling';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { DataLabComponent } from './dataLab.component';
import { DataLabRoutes } from './dataLab.routing';

// 新增人：fgz 新增时间：2026-12-05 10:00
// 新增内容：数据实验室模块，使用 CDK 虚拟滚动渲染 10 万行。
@NgModule({
  imports: [DataLabRoutes, CoreModule, NzUIModule, ScrollingModule],
  declarations: [DataLabComponent],
})
export class DataLabModule {}
