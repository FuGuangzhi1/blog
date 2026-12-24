import { beforeEach, describe, expect, it, vi } from "vitest";
import { BASE_URL } from "./config/APIURL";
import { setAccessToken } from "./utils/authStorage";

// 新增人：fgz
// 新增时间：2026-12-25 09:30
// 新增内容：React SignalR 聊天客户端单测，覆盖连接配置、事件转发、加组/退组、重连回调与启动失败。
const signalrMock = vi.hoisted(() => {
  const state = {
    failStart: false,
    handlers: {} as Record<string, (...args: unknown[]) => void>,
    lastConnection: null as FakeConnection | null,
    url: "",
    options: null as Record<string, unknown> | null,
    reconnecting: null as (() => void) | null,
    reconnected: null as (() => void) | null,
    closed: null as (() => void) | null,
  };

  class FakeConnection {
    public state = "Disconnected";
    public start = vi.fn(async () => {
      if (state.failStart) {
        throw new Error("start failed");
      }
      this.state = "Connected";
    });
    public stop = vi.fn(async () => {
      this.state = "Disconnected";
    });
    public on = vi.fn((name: string, callback: (...args: unknown[]) => void) => {
      state.handlers[name] = callback;
    });
    public invoke = vi.fn(async (..._args: unknown[]) => undefined);
    public onreconnecting = vi.fn((callback: () => void) => {
      state.reconnecting = callback;
    });
    public onreconnected = vi.fn((callback: () => void) => {
      state.reconnected = callback;
    });
    public onclose = vi.fn((callback: () => void) => {
      state.closed = callback;
    });
  }

  class FakeBuilder {
    public withUrl(url: string, options: Record<string, unknown>) {
      state.url = url;
      state.options = options;
      return this;
    }
    public configureLogging() {
      return this;
    }
    public withAutomaticReconnect() {
      return this;
    }
    public build() {
      const connection = new FakeConnection();
      state.lastConnection = connection;
      return connection;
    }
  }

  return {
    state,
    builder: FakeBuilder,
    HubConnectionState: { Connected: "Connected", Disconnected: "Disconnected" },
    LogLevel: { Warning: 3 },
  };
});

vi.mock("@microsoft/signalr", () => ({
  HubConnectionBuilder: signalrMock.builder,
  HubConnectionState: signalrMock.HubConnectionState,
  LogLevel: signalrMock.LogLevel,
}));

import { ChatHubClient, roomGroup } from "./services/chatHub";

beforeEach(() => {
  signalrMock.state.failStart = false;
  signalrMock.state.handlers = {};
  signalrMock.state.lastConnection = null;
  signalrMock.state.reconnecting = null;
  signalrMock.state.reconnected = null;
  signalrMock.state.closed = null;
  setAccessToken(["chat", "token"].join("-"));
});

describe("ChatHubClient", () => {
  it("连接、转发消息事件并支持加组与重连回调", async () => {
    const client = new ChatHubClient();
    const handlers = {
      onRoomMessage: vi.fn(),
      onPrivateMessage: vi.fn(),
      onPrivateRead: vi.fn(),
      onStateChange: vi.fn(),
      onReconnected: vi.fn(),
    };

    await client.start(handlers);

    expect(signalrMock.state.url).toBe(`${BASE_URL}hub`);
    const factory = signalrMock.state.options?.accessTokenFactory as () => string;
    expect(factory()).toBe(["chat", "token"].join("-"));
    expect(signalrMock.state.options?.withCredentials).toBe(true);
    expect(client.connected).toBe(true);
    expect(handlers.onStateChange).toHaveBeenCalledWith(true);

    signalrMock.state.handlers.ReceiveMessageJSON("room-json");
    signalrMock.state.handlers.ReceivePrivateMessageJSON("private-json");
    signalrMock.state.handlers.ReceivePrivateMessagesReadJSON("read-json");
    expect(handlers.onRoomMessage).toHaveBeenCalledWith("room-json");
    expect(handlers.onPrivateMessage).toHaveBeenCalledWith("private-json");
    expect(handlers.onPrivateRead).toHaveBeenCalledWith("read-json");

    signalrMock.state.reconnecting?.();
    expect(handlers.onStateChange).toHaveBeenLastCalledWith(false);
    signalrMock.state.reconnected?.();
    expect(handlers.onStateChange).toHaveBeenLastCalledWith(true);
    expect(handlers.onReconnected).toHaveBeenCalled();
    signalrMock.state.closed?.();
    expect(handlers.onStateChange).toHaveBeenLastCalledWith(false);

    const connection = signalrMock.state.lastConnection!;
    await client.joinUserGroup("u1");
    await client.joinRoom("11111111-1111-1111-1111-111111111111", "我");
    await client.leaveRoom("11111111-1111-1111-1111-111111111111", "我");
    expect(connection.invoke).toHaveBeenCalledWith("JoinUserGroup", "u1");
    expect(connection.invoke).toHaveBeenCalledWith(
      "AddToGroup",
      "我",
      "room-11111111111111111111111111111111"
    );
    expect(connection.invoke).toHaveBeenCalledWith(
      "RemoveFromGroup",
      "我",
      "room-11111111111111111111111111111111"
    );

    connection.invoke.mockRejectedValueOnce(new Error("network"));
    await expect(client.leaveRoom("r", "我")).resolves.toBeUndefined();

    await client.stop();
    expect(connection.stop).toHaveBeenCalled();
    expect(client.connected).toBe(false);
    await client.joinRoom("r", "我");
    expect(connection.invoke).toHaveBeenCalledTimes(4);
    await client.stop();
    expect(roomGroup("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee")).toBe(
      "room-aaaaaaaabbbbccccddddeeeeeeeeeeee"
    );
  });

  it("启动失败时抛出错误并标记离线", async () => {
    const client = new ChatHubClient();
    signalrMock.state.failStart = true;
    const onStateChange = vi.fn();
    await expect(
      client.start({
        onRoomMessage: vi.fn(),
        onPrivateMessage: vi.fn(),
        onPrivateRead: vi.fn(),
        onStateChange,
      })
    ).rejects.toThrow("start failed");
    expect(onStateChange).toHaveBeenCalledWith(false);
    expect(client.connected).toBe(false);
    await client.stop();
  });
});
