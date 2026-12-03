import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DynamicColumnWidthDirective } from '../directives/dynamic-column-width.directive';
import { IsTruePipe } from '../pipes/isTrue.pipe';
import { MyKeyValuePipe } from '../pipes/myKeyValue.pipe';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { ClickStopDirective } from '../directives/clickStop.directive';
import { LetDirective } from '../directives/Let.directive';

@NgModule({
  exports: [
    CommonModule, //ngif ngfor...
    FormsModule,
    ReactiveFormsModule,
    RouterModule,
    DragDropModule,
    NzDrawerModule,
    ClickStopDirective,
    DynamicColumnWidthDirective,
    LetDirective,
  ],
  declarations: [
    ClickStopDirective,
    DynamicColumnWidthDirective,
    LetDirective,
    MyKeyValuePipe,
    IsTruePipe,
  ],
})
export class CoreModule {}
