import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { CommentComponent } from './comment.component';
import { CommentRoutes } from './comment.routing';

// 新增人：fgz 新增时间：2026-12-04 00:14
// 新增内容：评论管理模块。
@NgModule({
  imports: [CommentRoutes, CoreModule, NzUIModule],
  declarations: [CommentComponent],
})
export class CommentModule { }
