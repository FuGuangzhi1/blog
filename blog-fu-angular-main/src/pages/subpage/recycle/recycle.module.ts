import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { RecycleComponent } from './recycle.component';
import { RecycleRoutes } from './recycle.routing';

// 新增人：fgz 新增时间：2026-12-04 11:30
// 新增内容：回收站模块，按文章/评论/日记分页恢复软删除数据。
@NgModule({
  imports: [RecycleRoutes, CoreModule, NzUIModule],
  declarations: [RecycleComponent],
})
export class RecycleModule {}
