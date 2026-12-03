import { NgModule } from '@angular/core';
import { ChatComponent } from './chat.component';
import { ChatRoutes } from './chat.routing';

@NgModule({
  imports: [
    ChatRoutes
  ],
  declarations: [ChatComponent]
})
export class ChatModule { }
