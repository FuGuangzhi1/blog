import { NgModule } from '@angular/core';
import { PersonalInfoComponent } from './personalInfo.component';
import { PersonalInfoRoutes } from './personalInfo.routing';

@NgModule({
  imports: [
    PersonalInfoRoutes
  ],
  declarations: [PersonalInfoComponent]
})
export class PersonalInfoModule { }
