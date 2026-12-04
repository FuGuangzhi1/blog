import { Routes, RouterModule } from '@angular/router';
import { ChatRoomComponent } from './chatRoom.component';

const routes: Routes = [{ path: '', component: ChatRoomComponent }];

export const ChatRoomRoutes = RouterModule.forChild(routes);
