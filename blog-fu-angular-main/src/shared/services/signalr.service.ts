import { Injectable, inject } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr';
import { SignalROptions } from '../utils/entities';
import { I18nService } from '../i18n/i18n.service';


@Injectable({
  providedIn: 'root',
})
export class SignalrService {
  // 新增人：fgz 新增时间：2026-12-08 13:30 新增内容：抛给页面的错误按当前语言显示（控制台日志保持原文）。
  private readonly i18n = inject(I18nService);
  private connection?: HubConnection;
  // 修改人：fgz
  // 修改时间：2026-12-10 17:41
  // 修改内容：增加连接引用计数与当前 URL，避免聊天页 A 销毁时停掉聊天页 B 刚建立的连接。
  private refCount = 0;
  private currentUrl = '';
  // 新增人：fgz
  // 新增时间：2026-12-25 09:30
  // 新增内容：连接重连/关闭回调集合，聊天页据此重连后重新加入房间分组并刷新在线状态。
  private reconnectListeners = new Set<() => void>();
  private closeListeners = new Set<() => void>();

  /**
   * 注册自动重连成功回调，返回取消订阅函数
   */
  public onReconnected(callback: () => void): () => void {
    this.reconnectListeners.add(callback);
    return () => {
      this.reconnectListeners.delete(callback);
    };
  }

  /**
   * 注册连接关闭回调，返回取消订阅函数
   */
  public onClose(callback: () => void): () => void {
    this.closeListeners.add(callback);
    return () => {
      this.closeListeners.delete(callback);
    };
  }

  // 新增人：fgz
  // 新增时间：2026-12-04 12:58
  // 新增内容：暴露真实连接状态，聊天页面据此显示“实时连接”，避免连接失败时仍然显示已连接。
  public get isConnected(): boolean {
    return this.connection?.state === HubConnectionState.Connected;
  }

  /**
   * 初始化
   */
  public init(options: SignalROptions) {
    if (this.connection && this.currentUrl === options.url) {
      this.refCount += 1;
      return;
    }

    this.connection?.stop().catch(() => undefined);
    this.refCount = 1;
    this.currentUrl = options.url;
    // 创建SignalR连接
    this.connection = new HubConnectionBuilder()
      .withUrl(options.url, options.httpConnectionOptions)
      .configureLogging(options.logLevel ?? LogLevel.Warning)
      .withAutomaticReconnect(options.retryDelays ?? [0, 100, 10000])
      .build();
    // 修改人：fgz
    // 修改时间：2026-12-25 09:30
    // 修改内容：连接自动重连成功或关闭时通知监听者，避免重连后丢失聊天室分组或在线状态过期。
    this.connection.onreconnected(() => {
      this.reconnectListeners.forEach((listener) => {
        try {
          listener();
        } catch (error: unknown) {
          console.warn(error);
        }
      });
    });
    this.connection.onclose(() => {
      this.closeListeners.forEach((listener) => {
        try {
          listener();
        } catch (error: unknown) {
          console.warn(error);
        }
      });
    });
  }
  // 新增人：fgz
  // 新增时间：2026-12-04 13:05
  // 新增内容：缓存启动中的 Promise。on() 与 invoke() 会并发调用 start()，原来第二个调用看到
  //           Connecting 状态就直接返回，随后 invoke 在未连接时发送消息会抛错。
  private startPromise?: Promise<void>;

  /**
   * 启动连接
   */
  public async start(): Promise<void> {
    try {
      if (!this.connection) {
        console.error('请先实例化SignalR');
        return;
      }
      if (this.connection.state === HubConnectionState.Connected) {
        return;
      }
      if (this.startPromise) {
        return await this.startPromise;
      }
      if (this.connection.state === HubConnectionState.Disconnected) {
        console.warn('SignalR连接正在启动...');
        this.startPromise = this.connection.start().finally(() => {
          this.startPromise = undefined;
        });
        await this.startPromise;
      }
    } catch (e) {
      // 修改人：fgz 修改时间：2026-12-05 17:51
      // 修改内容：catch 变量改为 unknown，统一用 console.warn 输出，符合 lint 规则。
      console.warn(e);
    }
  }

  /**
   * 停止连接
   */
  public async stop(): Promise<void> {
    // 修改人：fgz
    // 修改时间：2026-12-10 17:41
    // 修改内容：引用计数归零才真正断开；没有连接时静默返回，避免页面销毁时刷错误日志。
    this.refCount = Math.max(0, this.refCount - 1);
    if (this.refCount > 0 || !this.connection) {
      return;
    }

    try {
      await this.connection.stop();
    } catch (error: unknown) {
      console.warn(error);
    } finally {
      this.connection = undefined;
      this.currentUrl = '';
      this.startPromise = undefined;
      this.reconnectListeners.clear();
      this.closeListeners.clear();
    }
  }

  /**
   * 监听服务端推送的消息
   */
  public async on<Args extends unknown[]>(
    methodName: string,
    callback: (...args: Args) => void,
    retryFilter?: (error: Error) => boolean
  ): Promise<void> {
    if (!this.connection) {
      console.error('请先实例化SignalR');
      return;
    }
    try {
      // 修改人：fgz
      // 修改时间：2026-12-25 09:30
      // 修改内容：先注册服务端推送回调再启动连接，避免启动期间到达的首条消息丢失。
      this.connection.on(methodName, callback);
      await this.start();
    } catch (error: unknown) {
      console.warn(error);
      if (retryFilter) {
        retryFilter(error instanceof Error ? error : new Error(String(error)));
      }
    }
  }

  /**
   * 发送数据到服务端
   */
  public async invoke<T>(
    methodName: string,
    ...args: unknown[]
  ): Promise<T | null> {
    if (!this.connection) {
      console.error('请先实例化SignalR');
      throw new Error(this.i18n.t('error.signalrNotReady'));
    }
    await this.start();
    return this.connection.invoke<T>(methodName, ...args);
  }
}

