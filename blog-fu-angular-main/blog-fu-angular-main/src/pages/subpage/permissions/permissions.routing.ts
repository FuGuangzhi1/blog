import { Routes, RouterModule } from '@angular/router';
import { PermissionsComponent } from './permissions.component';
const routes: Routes = [
    { path: '', component: PermissionsComponent },
];

export const PermissionsRoutes = RouterModule.forChild(routes);
