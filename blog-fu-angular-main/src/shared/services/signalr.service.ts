import { Injectable, inject } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr';
import { SignalROptions } from '../uilts/entities';
import { I18nService } from '../i18n/i18n.service';


@Injectable({
  providedIn: 'root',
})
export class SignalrService {
  // 新增人：fgz 新增时间：2026-12-08 13:30 新增内容：抛给页面的错误按当前语言显示（控制台日志保持原文）。
  private readonly i18n = inject(I18nService);
  private connection?: HubConnection;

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
    // 创建SignalR连接
    this.connection = new HubConnectionBuilder()
      .withUrl(options.url, options.httpConnectionOptions)
      .configureLogging(options.logLevel ?? LogLevel.Warning)
      .withAutomaticReconnect(options.retryDelays ?? [0, 100, 10000])
      .build();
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
    if (!this.connection) {
      console.error('请先实例化SignalR');
      return;
    }
    if (this.connection.state === HubConnectionState.Connected) {
      console.warn('SignalR连接正在关闭...');
      await this.connection.stop();
    } else {
      console.warn('SignalR已关闭');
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
      await this.start();
      await this.connection.on(methodName, callback);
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

