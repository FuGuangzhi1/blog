import { NgModule } from '@angular/core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';

// 新增人：fgz
// 新增时间：2026-12-07 12:10
// 新增内容：登录页专用的 ng-zorro 模块集合。IndexModule 不再引入 40 个模块的 NzUIModule，
//           首屏只加载登录表单需要的组件，降低后台初始 bundle。
@NgModule({
  exports: [
    NzButtonModule,
    NzCheckboxModule,
    NzFormModule,
    NzIconModule,
    NzInputModule,
  ],
})
export class NzAuthModule {}
