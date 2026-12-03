import { Routes, RouterModule } from '@angular/router';
import { VideoComponent } from './video.component';
const routes: Routes = [{ path: '', component: VideoComponent }];

export const VideoRoutes = RouterModule.forChild(routes);
