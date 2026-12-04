import { Routes, RouterModule } from '@angular/router';
import { CommentComponent } from './comment.component';
const routes: Routes = [
    { path: '', component: CommentComponent },
];

export const CommentRoutes = RouterModule.forChild(routes);
