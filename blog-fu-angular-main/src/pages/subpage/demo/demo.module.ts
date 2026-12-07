import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { DemoComponent } from './demo.component';
import { DemoRoutes } from './demo.routing';

// 新增人：fgz
// 新增时间：2026-12-08 10:35
// 新增内容：功能演示模块。作为新业务模块的目录模板：routing + component + scss + module。
@NgModule({
  imports: [CommonModule, DemoRoutes, CoreModule, NzUIModule],
  declarations: [DemoComponent],
})
export class DemoModule {}
