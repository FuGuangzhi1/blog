import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { FriendChatComponent } from './friendChat.component';
import { FriendChatRoutes } from './friendChat.routing';

// 新增人：fgz
// 新增时间：2026-12-04 12:08
// 新增内容：好友聊天模块。
@NgModule({
  imports: [FriendChatRoutes, CoreModule, NzUIModule],
  declarations: [FriendChatComponent],
})
export class FriendChatModule {}
