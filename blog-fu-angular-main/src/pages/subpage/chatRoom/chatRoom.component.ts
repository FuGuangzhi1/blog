import { HttpClient } from '@angular/common/http';
import { Component, ElementRef, NgZone, OnDestroy, OnInit, ViewChild, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ResponseResult } from 'src/shared/uilts/entities';
import { isError } from 'src/shared/uilts/httpContextToken';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { SignalrService } from 'src/shared/services/signalr.service';
import { SignalROptions } from 'src/shared/uilts/entities';
import { environment } from 'src/environments/environment';
import { getAuthToken, getCurrentUser } from 'src/shared/uilts/auth';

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
  standalone: false,
  selector: 'app-chatRoom',
  templateUrl: './chatRoom.component.html',
  styleUrls: ['./chatRoom.component.scss'],
})
export class ChatRoomComponent implements OnInit, OnDestroy {
  @ViewChild('messageList') private messageList?: ElementRef<HTMLElement>;

  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);
  private readonly signalr = inject(SignalrService);
  private readonly zone = inject(NgZone);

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
    this.signalr.stop();
  }

  public get selectedRoom(): ChatRoom | undefined {
    return this.rooms.find((room) => room.id === this.selectedRoomId);
  }

  public loadRooms(): void {
    this.loading = true;
    this.http
      .get<ResponseResult<ChatRoom[]>>('chat/getRooms', { ...isError })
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
      await this.signalr.invoke('RemoveFromGroup', this.currentUser?.id ?? '', this.roomGroup(this.selectedRoomId));
    }

    this.selectedRoomId = room.id;
    this.messages = [];
    this.loadMessages();
    await this.signalr.invoke('AddToGroup', this.currentUser?.name ?? '用户', this.roomGroup(room.id));
  }

  public loadMessages(): void {
    if (!this.selectedRoomId) {
      return;
    }
    this.loading = true;
    this.http
      .get<ResponseResult<ChatMessage[]>>('chat/getRoomMessages', {
        params: { roomID: this.selectedRoomId, page: 1, size: 100 },
        ...isError,
      })
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          this.messages = data ?? [];
          this.scrollToBottom();
        },
        error: () => (this.messages = []),
      });
  }

  public send(): void {
    const text = this.content.trim();
    if (!text || !this.selectedRoomId) {
      return;
    }

    this.sending = true;
    this.http
      .post<ResponseResult<ChatMessage>>(
        'chat/sendRoomMessage',
        { roomID: this.selectedRoomId, content: text, contentType: 1 },
        { ...isError }
      )
      .pipe(finalize(() => (this.sending = false)))
      .subscribe({
        next: ({ data }) => {
          this.content = '';
          if (data) {
            this.appendMessage(data);
          }
        },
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

    if (this.currentUser?.id) {
      this.signalr
        .invoke('JoinUserGroup', this.currentUser.id)
        .then(() => this.zone.run(() => (this.connected = this.signalr.isConnected)))
        .catch(() => this.zone.run(() => (this.connected = false)));
    } else {
      this.signalr.start().then(() => this.zone.run(() => (this.connected = this.signalr.isConnected)));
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
