import { Routes, RouterModule } from '@angular/router';
import { RecycleComponent } from './recycle.component';

const routes: Routes = [{ path: '', component: RecycleComponent }];

export const RecycleRoutes = RouterModule.forChild(routes);
