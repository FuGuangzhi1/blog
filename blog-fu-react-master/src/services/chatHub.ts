import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from "@microsoft/signalr";
import { BASE_URL } from "../config/APIURL";
import { getAccessToken } from "../utils/authStorage";

// 新增人：fgz
// 新增时间：2026-12-25 09:30
// 新增内容：React 端 SignalR 聊天连接客户端。与 Angular 端共用 /api/v1/hub，
//           监听房间消息、私聊消息与已读回执，并支持自动重连后重新加组。
export interface ChatHubHandlers {
  onRoomMessage: (payload: string) => void;
  onPrivateMessage: (payload: string) => void;
  onPrivateRead: (payload: string) => void;
  onStateChange?: (connected: boolean) => void;
  onReconnected?: () => void;
}

export function roomGroup(roomId: string): string {
  return `room-${roomId.replace(/-/g, "")}`;
}

export class ChatHubClient {
  private connection: HubConnection | null = null;
  private handlers: ChatHubHandlers | null = null;

  public get connected(): boolean {
    return this.connection?.state === HubConnectionState.Connected;
  }

  public async start(handlers: ChatHubHandlers): Promise<void> {
    await this.stop();
    this.handlers = handlers;
    const connection = new HubConnectionBuilder()
      .withUrl(`${BASE_URL}hub`, {
        accessTokenFactory: () => getAccessToken(),
        withCredentials: true,
      })
      .configureLogging(LogLevel.Warning)
      .withAutomaticReconnect([0, 2000, 5000, 10000])
      .build();

    connection.on("ReceiveMessageJSON", (payload: string) =>
      this.handlers?.onRoomMessage(payload)
    );
    connection.on("ReceivePrivateMessageJSON", (payload: string) =>
      this.handlers?.onPrivateMessage(payload)
    );
    connection.on("ReceivePrivateMessagesReadJSON", (payload: string) =>
      this.handlers?.onPrivateRead(payload)
    );
    connection.onreconnecting(() => this.handlers?.onStateChange?.(false));
    connection.onreconnected(() => {
      this.handlers?.onStateChange?.(true);
      this.handlers?.onReconnected?.();
    });
    connection.onclose(() => this.handlers?.onStateChange?.(false));

    this.connection = connection;
    try {
      await connection.start();
      this.handlers?.onStateChange?.(true);
    } catch (error) {
      this.handlers?.onStateChange?.(false);
      throw error;
    }
  }

  public async stop(): Promise<void> {
    const connection = this.connection;
    this.connection = null;
    this.handlers = null;
    if (!connection) {
      return;
    }
    try {
      await connection.stop();
    } catch {
      // 连接已断开时忽略停止错误
    }
  }

  public async joinUserGroup(userId: string): Promise<void> {
    await this.invoke("JoinUserGroup", userId);
  }

  public async joinRoom(roomId: string, userName: string): Promise<void> {
    await this.invoke("AddToGroup", userName, roomGroup(roomId));
  }

  public async leaveRoom(roomId: string, userName: string): Promise<void> {
    await this.invoke("RemoveFromGroup", userName, roomGroup(roomId));
  }

  private async invoke(methodName: string, ...args: unknown[]): Promise<void> {
    if (!this.connection || this.connection.state !== HubConnectionState.Connected) {
      return;
    }
    try {
      await this.connection.invoke(methodName, ...args);
    } catch {
      // 加组/退组失败不阻断页面，重连后会重新加入
    }
  }
}

export const chatHub = new ChatHubClient();
