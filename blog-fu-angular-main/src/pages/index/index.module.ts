import { NgModule } from '@angular/core';
import { IndexComponent } from './index.component';
// 修改人：fgz 修改时间：2026-12-07 12:14 修改内容：登录页改用窄模块 NzAuthModule，避免首屏加载完整 NzUI。
import { NzAuthModule } from 'src/shared/modules/nzAuth.module';
import { CoreModule } from 'src/shared/modules/core.module';

@NgModule({
  imports: [
    NzAuthModule,
    CoreModule
  ],
  declarations: [IndexComponent]
})
export class IndexModule { }
