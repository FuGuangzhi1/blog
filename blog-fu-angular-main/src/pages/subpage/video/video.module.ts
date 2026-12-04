import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { VideoComponent } from './video.component';
import { VideoRoutes } from './video.routing';
// 修改人：fgz 修改时间：2026-12-04 12:16 修改内容：补充 CoreModule，页面可使用翻译管道。
@NgModule({
  imports: [CommonModule, VideoRoutes, CoreModule, NzUIModule],
  declarations: [VideoComponent],
})
export class VideoModule {}
