import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { DiaryComponent } from './diary.component';
import { DiaryRoutes } from './diary.routing';

// 修改人：fgz 修改时间：2026-12-04 00:20
// 修改内容：日记页改为 nz-table + 弹窗表单，补上 CoreModule 与 NzUIModule。
@NgModule({
  imports: [DiaryRoutes, CoreModule, NzUIModule],
  declarations: [DiaryComponent],
})
export class DiaryModule { }
