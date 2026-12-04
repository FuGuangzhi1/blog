import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { PictureComponent } from './picture.component';
import { PictureRoutes } from './picture.routing';

// 新增人：fgz
// 新增时间：2026-12-04 11:58
// 新增内容：图库模块。
@NgModule({
  imports: [PictureRoutes, CoreModule, NzUIModule],
  declarations: [PictureComponent],
})
export class PictureModule {}
