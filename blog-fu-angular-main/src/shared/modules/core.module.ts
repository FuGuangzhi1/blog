import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { ClickStopDirective } from '../directives/clickStop.directive';
import { LetDirective } from '../directives/Let.directive';
import { TranslatePipe } from '../i18n/translate.pipe';

// 修改人：fgz 修改时间：2026-12-04 01:28
// 修改内容：导出翻译管道，所有引入 CoreModule 的页面都能使用 {{ 'key' | t }}。
@NgModule({
  exports: [
    CommonModule, //ngif ngfor...
    FormsModule,
    ReactiveFormsModule,
    RouterModule,
    DragDropModule,
    NzDrawerModule,
    ClickStopDirective,
    LetDirective,
    TranslatePipe,
  ],
  declarations: [
    ClickStopDirective,
    LetDirective,
    TranslatePipe,
  ],
})
export class CoreModule {}
