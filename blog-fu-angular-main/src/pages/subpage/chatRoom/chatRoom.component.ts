import { Component, ElementRef, NgZone, OnDestroy, OnInit, ViewChild, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { ChatApiService } from 'src/shared/services/chat-api.service';
import { SignalrService } from 'src/shared/services/signalr.service';
import { SignalROptions } from 'src/shared/utils/entities';
import { environment } from 'src/environments/environment';
import { getAuthToken, getCurrentUser } from 'src/shared/utils/auth';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { NzBadgeComponent } from 'ng-zorro-antd/badge';
import { NzEmptyComponent } from 'ng-zorro-antd/empty';
import { NzTagComponent } from 'ng-zorro-antd/tag';
import { NzAvatarComponent } from 'ng-zorro-antd/avatar';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-04 12:00
// 新增内容：聊天室页。对应菜单“实时技术 - 聊天室”，左侧房间列表、右侧消息流，
//           历史消息走 chat/getRoomMessages，发送走 chat/sendRoomMessage，
//           新消息通过 SignalR 分组 room-{guidN} 实时推送。
interface ChatRoom {
  id: string;
  name?: string;
  description?: string;
  messageCount: number;
  lastMessage?: ChatMessage | null;
}

interface ChatMessage {
  id: string;
  roomID: string;
  sendUserID: string;
  sendUserName?: string;
  content?: string;
  createTime?: string;
}

@Component({
    selector: 'app-chatRoom',
    templateUrl: './chatRoom.component.html',
    styleUrls: ['./chatRoom.component.scss'],
    imports: [
        ɵNzTransitionPatchDirective,
        NzIconDirective,
        NzSpinComponent,
        NgFor,
        NzBadgeComponent,
        NgIf,
        NzEmptyComponent,
        NzTagComponent,
        NzAvatarComponent,
        NzSpaceCompactItemDirective,
        NzInputDirective,
        FormsModule,
        NzButtonComponent,
        NzWaveDirective,
        DatePipe,
        TranslatePipe,
    ],
})
export class ChatRoomComponent implements OnInit, OnDestroy {
  @ViewChild('messageList') private messageList?: ElementRef<HTMLElement>;

  private readonly chatApi = inject(ChatApiService);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  private readonly signalr = inject(SignalrService);
  private readonly zone = inject(NgZone);
  // 新增人：fgz
  // 新增时间：2026-12-08 10:30
  // 新增内容：消息请求序号，只采用最新一次请求的响应，避免快速切换房间时旧响应覆盖新数据。
  private messagesSeq = 0;
  // 新增人：fgz
  // 新增时间：2026-12-25 09:30
  // 新增内容：重连/关闭监听取消函数，组件销毁时释放，避免重复注册。
  private reconnectUnsubscribe?: () => void;
  private closeUnsubscribe?: () => void;

  public readonly currentUser = getCurrentUser();
  public rooms: ChatRoom[] = [];
  public selectedRoomId = '';
  public messages: ChatMessage[] = [];
  public content = '';
  public loading = false;
  public sending = false;
  public connected = false;

  public ngOnInit(): void {
    this.initSignalr();
    this.loadRooms();
  }

  public ngOnDestroy(): void {
    this.reconnectUnsubscribe?.();
    this.closeUnsubscribe?.();
    this.signalr.stop();
  }

  public get selectedRoom(): ChatRoom | undefined {
    return this.rooms.find((room) => room.id === this.selectedRoomId);
  }

  public loadRooms(): void {
    this.loading = true;
    this.chatApi
      .getRooms<ChatRoom>()
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          this.rooms = data ?? [];
          if (!this.selectedRoomId && this.rooms.length > 0) {
            this.selectRoom(this.rooms[0]);
          }
        },
        error: () => (this.rooms = []),
      });
  }

  public async selectRoom(room: ChatRoom): Promise<void> {
    if (!room || room.id === this.selectedRoomId) {
      return;
    }

    if (this.selectedRoomId) {
      await this.safeInvoke('RemoveFromGroup', this.currentUser?.id ?? '', this.roomGroup(this.selectedRoomId));
    }

    this.selectedRoomId = room.id;
    this.messages = [];
    this.loadMessages();
    // 修改人：fgz 修改时间：2026-12-08 13:30 修改内容：缺省显示名走 i18n 词典。
    // 修改人：fgz 修改时间：2026-12-25 09:30 修改内容：加组失败不抛出未处理异常，同时刷新实时连接状态。
    await this.safeInvoke('AddToGroup', this.currentUser?.name ?? this.i18n.t('chatRoom.defaultUser'), this.roomGroup(room.id));
  }

  public loadMessages(): void {
    if (!this.selectedRoomId) {
      return;
    }
    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：记录本次房间目标与递增序号，响应回来时只应用仍属于当前房间的最新请求。
    const roomId = this.selectedRoomId;
    const seq = ++this.messagesSeq;
    this.loading = true;
    this.chatApi
      .getRoomMessages<ChatMessage>(this.selectedRoomId, 1, 100)
      .pipe(
        finalize(() => {
          // 旧请求结束时不能关闭新请求的 loading
          if (seq === this.messagesSeq) {
            this.loading = false;
          }
        })
      )
      .subscribe({
        next: ({ data }) => {
          // 已切换到其他房间或已有更新的请求，直接丢弃旧响应
          if (seq !== this.messagesSeq || roomId !== this.selectedRoomId) {
            return;
          }
          this.messages = data ?? [];
          this.scrollToBottom();
        },
        error: () => {
          if (seq !== this.messagesSeq || roomId !== this.selectedRoomId) {
            return;
          }
          this.messages = [];
        },
      });
  }

  public send(): void {
    const text = this.content.trim();
    if (!text || !this.selectedRoomId) {
      return;
    }

    this.sending = true;
    this.chatApi
      .sendRoomMessage<ChatMessage>(this.selectedRoomId, text)
      .pipe(finalize(() => (this.sending = false)))
      .subscribe({
        next: ({ data }) => {
          this.content = '';
          if (data) {
            this.appendMessage(data);
          }
        },
        error: () => this.message.error(this.i18n.t('chatRoom.sendFailed')),
      });
  }

  public onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.send();
    }
  }

  public isMine(message: ChatMessage): boolean {
    return message.sendUserID === this.currentUser?.id;
  }

  private initSignalr(): void {
    const options: SignalROptions = {
      url: environment.baseURL + 'hub',
      httpConnectionOptions: {
        headers: { AccessToken: getAuthToken() },
        // 浏览器 WebSocket 握手只能通过 access_token 查询参数传令牌，后端已做兼容。
        accessTokenFactory: () => getAuthToken(),
      },
    };
    this.signalr.init(options);
    // SignalR 回调在 Angular zone 之外执行，必须回到 zone 内才能触发视图更新。
    this.signalr.on('ReceiveMessageJSON', (payload: string) =>
      this.zone.run(() => this.handleIncoming(payload))
    );
    this.signalr.on('ReceiveMessage', () => this.zone.run(() => undefined));

    // 新增人：fgz
    // 新增时间：2026-12-25 09:30
    // 新增内容：自动重连后重新加入当前聊天室分组，并同步在线状态；连接关闭时显示离线。
    if (typeof this.signalr.onReconnected === 'function') {
      this.reconnectUnsubscribe = this.signalr.onReconnected(() => {
        this.zone.run(() => {
          this.connected = this.signalr.isConnected;
          if (this.selectedRoomId) {
            void this.safeInvoke(
              'AddToGroup',
              this.currentUser?.name ?? this.i18n.t('chatRoom.defaultUser'),
              this.roomGroup(this.selectedRoomId)
            );
          }
        });
      });
    }
    if (typeof this.signalr.onClose === 'function') {
      this.closeUnsubscribe = this.signalr.onClose(() => {
        this.zone.run(() => (this.connected = false));
      });
    }

    if (this.currentUser?.id) {
      void this.safeInvoke('JoinUserGroup', this.currentUser.id);
    } else {
      this.signalr.start().then(() => this.zone.run(() => (this.connected = this.signalr.isConnected)));
    }
  }

  private async safeInvoke(methodName: string, ...args: unknown[]): Promise<boolean> {
    try {
      await this.signalr.invoke(methodName, ...args);
      this.zone.run(() => (this.connected = this.signalr.isConnected));
      return true;
    } catch {
      this.zone.run(() => (this.connected = false));
      return false;
    }
  }

  private handleIncoming(payload: string): void {
    try {
      const message = JSON.parse(payload) as ChatMessage;
      if (message.roomID !== this.selectedRoomId) {
        return;
      }
      this.appendMessage(message);
    } catch {
      // 非本页面的广播消息直接忽略
    }
  }

  private appendMessage(message: ChatMessage): void {
    if (this.messages.some((item) => item.id === message.id)) {
      return;
    }
    this.messages = [...this.messages, message];
    this.scrollToBottom();
  }

  private scrollToBottom(): void {
    setTimeout(() => {
      const element = this.messageList?.nativeElement;
      if (element) {
        element.scrollTop = element.scrollHeight;
      }
    });
  }

  /**
   * 与后端 HubGroups.Room 保持一致：Guid 的 N 格式（去掉连字符）。
   */
  private roomGroup(roomId: string): string {
    return `room-${roomId.replace(/-/g, '')}`;
  }
}
