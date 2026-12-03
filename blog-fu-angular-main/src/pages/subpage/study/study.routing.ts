import { Routes, RouterModule } from '@angular/router';
import { StudyComponent } from './study.component';
const routes: Routes = [
    { path: '', component: StudyComponent },
];

export const StudyRoutes = RouterModule.forChild(routes);
