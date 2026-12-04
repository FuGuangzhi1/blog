import { Routes, RouterModule } from '@angular/router';
import { PictureComponent } from './picture.component';

const routes: Routes = [{ path: '', component: PictureComponent }];

export const PictureRoutes = RouterModule.forChild(routes);
