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
  /**
   * 启动连接
   */
  public async start(): Promise<void> {
    try {
      if (!this.connection) {
        console.error('请先实例化SignalR');
        return;
      }
      if (this.connection.state === HubConnectionState.Disconnected) {
        console.log('SignalR连接正在启动...');
        await this.connection.start();
      } else {
        console.log('SignalR已连接');
      }
    } catch (e) {
      console.log(e)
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
      retryFilter && retryFilter(error);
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

