import { NgModule } from '@angular/core';
import { StudyComponent } from './study.component';
import {  StudyRoutes } from './study.routing';
@NgModule({
  imports: [
  StudyRoutes
  ],
    declarations: [StudyComponent]
})
export class StudyModule { }
