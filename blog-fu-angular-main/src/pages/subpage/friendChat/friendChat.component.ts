import { Component, ElementRef, NgZone, OnDestroy, OnInit, ViewChild, inject } from '@angular/core';
import { finalize } from 'rxjs';
import { ChatApiService } from 'src/shared/services/chat-api.service';
import { SignalrService } from 'src/shared/services/signalr.service';
import { SignalROptions } from 'src/shared/utils/entities';
import { environment } from 'src/environments/environment';
import { getAuthToken, getCurrentUser } from 'src/shared/utils/auth';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzInputGroupComponent, NzInputGroupWhitSuffixOrPrefixDirective, NzInputDirective } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { NzAvatarComponent } from 'ng-zorro-antd/avatar';
import { NzBadgeComponent } from 'ng-zorro-antd/badge';
import { NzEmptyComponent } from 'ng-zorro-antd/empty';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzWaveDirective } from 'ng-zorro-antd/core/wave';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-04 12:06
// 新增内容：好友聊天页。对应菜单“实时技术 - 好友聊天”，左侧用户列表、右侧会话，
//           历史消息走 chat/getPrivateMessages，发送走 chat/sendPrivateMessage，
//           新消息通过 SignalR 用户分组 user-{guidN} 实时推送。
interface ChatUser {
  id: string;
  account?: string;
  name?: string;
  nickName?: string;
  avatarUrl?: string;
  online?: boolean;
}

interface PrivateMessage {
  id: string;
  fromUserID: string;
  toUserID: string;
  fromUserName?: string;
  toUserName?: string;
  content?: string;
  isRead?: boolean;
  createTime?: string;
}

@Component({
    selector: 'app-friendChat',
    templateUrl: './friendChat.component.html',
    styleUrls: ['./friendChat.component.scss'],
    imports: [
        ɵNzTransitionPatchDirective,
        NzSpaceCompactItemDirective,
        NzInputGroupComponent,
        NzInputGroupWhitSuffixOrPrefixDirective,
        NzInputDirective,
        FormsModule,
        NzIconDirective,
        NzSpinComponent,
        NgFor,
        NzAvatarComponent,
        NgIf,
        NzBadgeComponent,
        NzEmptyComponent,
        NzButtonComponent,
        NzWaveDirective,
        DatePipe,
        TranslatePipe,
    ],
})
export class FriendChatComponent implements OnInit, OnDestroy {
  @ViewChild('messageList') private messageList?: ElementRef<HTMLElement>;

  private readonly chatApi = inject(ChatApiService);
  private readonly signalr = inject(SignalrService);
  private readonly zone = inject(NgZone);
  // 新增人：fgz
  // 新增时间：2026-12-08 10:30
  // 新增内容：消息请求序号，只采用最新一次请求的响应，避免快速切换会话时旧响应覆盖新数据。
  private messagesSeq = 0;
  // 新增人：fgz
  // 新增时间：2026-12-25 09:30
  // 新增内容：重连监听取消函数。
  private reconnectUnsubscribe?: () => void;

  public readonly currentUser = getCurrentUser();
  public users: ChatUser[] = [];
  public unreadMap: Record<string, number> = {};
  public selectedUserId = '';
  public messages: PrivateMessage[] = [];
  public keyword = '';
  public content = '';
  public loading = false;
  public sending = false;

  public ngOnInit(): void {
    this.initSignalr();
    this.loadUsers();
    this.loadUnread();
  }

  public ngOnDestroy(): void {
    this.reconnectUnsubscribe?.();
    this.signalr.stop();
  }

  public get selectedUser(): ChatUser | undefined {
    return this.users.find((user) => user.id === this.selectedUserId);
  }

  public get filteredUsers(): ChatUser[] {
    const keyword = this.keyword.trim().toLowerCase();
    if (!keyword) {
      return this.users;
    }
    return this.users.filter((user) =>
      [user.account, user.name, user.nickName]
        .filter(Boolean)
        .some((value) => value!.toLowerCase().includes(keyword))
    );
  }

  public loadUsers(): void {
    this.loading = true;
    this.chatApi
      .getUsers<ChatUser>()
      .pipe(finalize(() => (this.loading = false)))
      .subscribe({
        next: ({ data }) => {
          this.users = data ?? [];
          if (!this.selectedUserId && this.users.length > 0) {
            this.selectUser(this.users[0]);
          }
        },
        error: () => (this.users = []),
      });
  }

  public loadUnread(): void {
    this.chatApi
      .getUnreadCounts()
      .subscribe({
        next: ({ data }) => {
          const map: Record<string, number> = {};
          (data ?? []).forEach((item) => (map[item.userID] = item.count));
          this.unreadMap = map;
        },
        error: () => (this.unreadMap = {}),
      });
  }

  public selectUser(user: ChatUser): void {
    if (!user) {
      return;
    }
    this.selectedUserId = user.id;
    this.messages = [];
    this.loadMessages();
    this.markRead(user.id);
  }

  public loadMessages(): void {
    if (!this.selectedUserId) {
      return;
    }
    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：记录本次会话目标与递增序号，响应回来时只应用仍属于当前会话的最新请求。
    const userId = this.selectedUserId;
    const seq = ++this.messagesSeq;
    this.loading = true;
    this.chatApi
      .getPrivateMessages<PrivateMessage>(this.selectedUserId, 1, 100)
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
          // 已切换到其他会话或已有更新的请求，直接丢弃旧响应
          if (seq !== this.messagesSeq || userId !== this.selectedUserId) {
            return;
          }
          this.messages = data ?? [];
          this.scrollToBottom();
        },
        error: () => {
          if (seq !== this.messagesSeq || userId !== this.selectedUserId) {
            return;
          }
          this.messages = [];
        },
      });
  }

  public markRead(userId: string): void {
    this.chatApi
      .markPrivateMessagesRead(userId)
      .subscribe({
        next: () => {
          this.unreadMap = { ...this.unreadMap, [userId]: 0 };
          // 修改人：fgz
          // 修改时间：2026-12-25 09:30
          // 修改内容：本地已加载的对方消息同步标记已读。
          this.messages = this.messages.map((item) =>
            item.fromUserID === userId ? { ...item, isRead: true } : item
          );
        },
      });
  }

  public send(): void {
    const text = this.content.trim();
    if (!text || !this.selectedUserId) {
      return;
    }

    this.sending = true;
    this.chatApi
      .sendPrivateMessage<PrivateMessage>(this.selectedUserId, text)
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

  public isMine(message: PrivateMessage): boolean {
    return message.fromUserID === this.currentUser?.id;
  }

  public userLabel(user: ChatUser): string {
    return user.nickName || user.name || user.account || '-';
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
    this.signalr.on('ReceivePrivateMessageJSON', (payload: string) =>
      this.zone.run(() => this.handleIncoming(payload))
    );
    // 新增人：fgz
    // 新增时间：2026-12-25 09:30
    // 新增内容：监听已读回执，并注册自动重连后重新补登用户分组。
    this.signalr.on('ReceivePrivateMessagesReadJSON', (payload: string) =>
      this.zone.run(() => this.handleReadReceipt(payload))
    );
    this.signalr.on('ReceiveMessage', () => this.zone.run(() => undefined));

    if (typeof this.signalr.onReconnected === 'function') {
      this.reconnectUnsubscribe = this.signalr.onReconnected(() => {
        this.zone.run(() => {
          if (this.currentUser?.id) {
            void this.signalr.invoke('JoinUserGroup', this.currentUser.id).catch(() => undefined);
          }
        });
      });
    }

    if (this.currentUser?.id) {
      this.signalr
        .invoke('JoinUserGroup', this.currentUser.id)
        .catch(() => undefined);
    }
  }

  private handleReadReceipt(payload: string): void {
    try {
      const receipt = JSON.parse(payload) as { fromUserID?: string; toUserID?: string; count?: number };
      if (!receipt.fromUserID || !receipt.toUserID) {
        return;
      }
      this.messages = this.messages.map((item) =>
        item.fromUserID === receipt.fromUserID && item.toUserID === receipt.toUserID
          ? { ...item, isRead: true }
          : item
      );
    } catch {
      // 忽略非法回执
    }
  }

  private handleIncoming(payload: string): void {
    try {
      const message = JSON.parse(payload) as PrivateMessage;
      const currentUserId = this.currentUser?.id;
      if (!currentUserId) {
        return;
      }

      const related =
        message.fromUserID === currentUserId || message.toUserID === currentUserId;
      if (!related) {
        return;
      }

      const belongsToConversation =
        message.fromUserID === this.selectedUserId || message.toUserID === this.selectedUserId;
      if (belongsToConversation) {
        this.appendMessage(message);
        if (message.fromUserID === this.selectedUserId) {
          this.markRead(this.selectedUserId);
        }
      } else if (message.fromUserID !== currentUserId) {
        this.unreadMap = {
          ...this.unreadMap,
          [message.fromUserID]: (this.unreadMap[message.fromUserID] ?? 0) + 1,
        };
      }
    } catch {
      // 非本页面的广播消息直接忽略
    }
  }

  private appendMessage(message: PrivateMessage): void {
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
}
