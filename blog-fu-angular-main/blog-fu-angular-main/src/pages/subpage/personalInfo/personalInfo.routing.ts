import { Routes, RouterModule } from '@angular/router';
import { PersonalInfoComponent } from './personalInfo.component';
const routes: Routes = [
    { path: '', component: PersonalInfoComponent },
];

export const PersonalInfoRoutes = RouterModule.forChild(routes);
