import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { ArticleComponent } from './article.component';
import { ArticleRoutes } from './article.routing';

// 新增人：fgz 新增时间：2026-12-04 00:08
// 新增内容：文章管理模块。
@NgModule({
  imports: [ArticleRoutes, CoreModule, NzUIModule],
  declarations: [ArticleComponent],
})
export class ArticleModule { }
