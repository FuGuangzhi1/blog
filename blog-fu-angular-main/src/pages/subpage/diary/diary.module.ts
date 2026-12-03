import { NgModule } from '@angular/core';
import { DiaryComponent } from './diary.component';
import {  DiaryRoutes } from './diary.routing';
@NgModule({
  imports: [
  DiaryRoutes
  ],
    declarations: [DiaryComponent]
})
export class DiaryModule { }
