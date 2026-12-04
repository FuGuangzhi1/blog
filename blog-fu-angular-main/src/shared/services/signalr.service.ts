import { Injectable } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr';
import { SignalROptions } from '../uilts/entities';


@Injectable({
  providedIn: 'root',
})
export class SignalrService {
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
        console.log('SignalR连接正在启动...');
        this.startPromise = this.connection.start().finally(() => {
          this.startPromise = undefined;
        });
        await this.startPromise;
      }
    } catch (e) {
      console.log(e);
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
      console.log('SignalR连接正在关闭...');
      await this.connection.stop();
    } else {
      console.log('SignalR已关闭');
    }
  }

  /**
   * 监听服务端推送的消息
   */
  public async on(
    methodName: string,
    callback: (...args: any[]) => void,
    retryFilter?: (error: Error) => boolean
  ): Promise<void> {
    if (!this.connection) {
      console.error('请先实例化SignalR');
      return;
    }
    try {
      await this.start();
      await this.connection.on(methodName, callback);
    } catch (error: any) {
      console.log(error);
      if (retryFilter) {
        retryFilter(error);
      }
    }
  }

  /**
   * 发送数据到服务端
   */
  public async invoke<T>(
    methodName: string,
    ...args: any[]
  ): Promise<T | null> {
    if (!this.connection) {
      console.error('请先实例化SignalR');
      throw '请先实例化SignalR';
    }
    await this.start();
    return this.connection.invoke<T>(methodName, ...args);
  }
}

