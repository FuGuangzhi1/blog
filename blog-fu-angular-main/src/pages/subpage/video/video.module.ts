import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { VideoComponent } from './video.component';
import { VideoRoutes } from './video.routing';
@NgModule({
  imports: [CommonModule, VideoRoutes, NzUIModule],
  declarations: [VideoComponent],
})
export class VideoModule {}
