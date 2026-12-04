import { NgModule } from '@angular/core';
import { CoreModule } from 'src/shared/modules/core.module';
import { NzUIModule } from 'src/shared/modules/nzUI.module';
import { ChatRoomComponent } from './chatRoom.component';
import { ChatRoomRoutes } from './chatRoom.routing';

// 新增人：fgz
// 新增时间：2026-12-04 12:03
// 新增内容：聊天室模块。
@NgModule({
  imports: [ChatRoomRoutes, CoreModule, NzUIModule],
  declarations: [ChatRoomComponent],
})
export class ChatRoomModule {}
