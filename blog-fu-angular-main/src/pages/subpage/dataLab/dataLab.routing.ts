import { Routes, RouterModule } from '@angular/router';
import { DataLabComponent } from './dataLab.component';

const routes: Routes = [{ path: '', component: DataLabComponent }];

export const DataLabRoutes = RouterModule.forChild(routes);
