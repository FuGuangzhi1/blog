import { Routes, RouterModule } from '@angular/router';
import { FriendChatComponent } from './friendChat.component';

const routes: Routes = [{ path: '', component: FriendChatComponent }];

export const FriendChatRoutes = RouterModule.forChild(routes);
