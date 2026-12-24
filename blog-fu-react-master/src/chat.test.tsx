import { act, fireEvent, render, screen, waitFor, within } from "@testing-library/react";
import type { ReactNode } from "react";
import { MemoryRouter } from "react-router-dom";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import Chat from "./components/chat/Chat";
import { I18nProvider } from "./i18n/I18nContext";
import { LayoutProvider } from "./layout/LayoutContext";
import { ThemeProvider } from "./theme/ThemeContext";
import { jsonResponse } from "./test/renderWithProviders";
import type { ChatHubHandlers } from "./services/chatHub";

// 新增人：fgz
// 新增时间：2026-12-25 09:30
// 新增内容：React 聊天页测试：房间/私聊加载、发送、实时收取、未读数、已读回执与重连。
vi.mock("./auth/AuthContext", () => ({
  AuthProvider: ({ children }: { children: ReactNode }) => <>{children}</>,
  useAuth: () => ({
    user: { id: "u1", account: "fgz", name: "我", nickName: "我", email: "", avatarUrl: "" },
    isAuthenticated: true,
    login: vi.fn(),
    logout: vi.fn(),
  }),
}));

const hubMock = vi.hoisted(() => ({
  start: vi.fn(),
  stop: vi.fn(),
  joinUserGroup: vi.fn(),
  joinRoom: vi.fn(),
  leaveRoom: vi.fn(),
  connected: true,
}));

vi.mock("./services/chatHub", () => ({ chatHub: hubMock }));

let handlers: ChatHubHandlers | null = null;

function mockFetch(handler: (url: string, init?: RequestInit) => unknown) {
  return vi.spyOn(globalThis, "fetch").mockImplementation(async (input, init) => {
    const url = String(input);
    const result = handler(url, init);
    if (result instanceof Response) {
      return result;
    }
    return jsonResponse(result);
  });
}

function renderChat() {
  return render(
    <ThemeProvider>
      <LayoutProvider>
        <I18nProvider>
          <MemoryRouter initialEntries={["/chat"]}>
            <Chat />
          </MemoryRouter>
        </I18nProvider>
      </LayoutProvider>
    </ThemeProvider>
  );
}

function defaultApi(url: string, init?: RequestInit): unknown {
  if (url.includes("chat/getRooms")) {
    return {
      data: [
        {
          id: "r1",
          name: "公共聊天室",
          description: "欢迎来到公共聊天室",
          messageCount: 1,
          lastMessage: { id: "m0", roomID: "r1", sendUserID: "u2", content: "旧消息" },
        },
        { id: "r2", name: "二号房", description: "备用房间", messageCount: 0 },
      ],
    };
  }
  if (url.includes("chat/getRoomMessages")) {
    return {
      data: [
        {
          id: "m1",
          roomID: "r1",
          sendUserID: "u2",
          sendUserName: "Alice",
          content: "历史消息",
          createTime: "2026-12-25T09:00:00",
        },
      ],
    };
  }
  if (url.includes("chat/sendRoomMessage")) {
    const body = JSON.parse(String(init?.body ?? "{}")) as { roomID: string; content: string };
    return {
      data: {
        id: "m2",
        roomID: body.roomID,
        sendUserID: "u1",
        sendUserName: "我",
        content: body.content,
        createTime: "2026-12-25T09:01:00",
      },
    };
  }
  if (url.includes("chat/getUsers")) {
    return {
      data: [
        { id: "u2", account: "alice", name: "Alice", nickName: "Alice", avatarUrl: "" },
        { id: "u3", account: "bob", name: "Bob", nickName: "Bob", avatarUrl: "" },
      ],
    };
  }
  if (url.includes("chat/getUnreadCounts")) {
    return { data: [{ userID: "u3", count: 2 }] };
  }
  if (url.includes("chat/getPrivateMessages")) {
    if (url.includes("userID=u2")) {
      return {
        data: [
          {
            id: "p1",
            fromUserID: "u2",
            toUserID: "u1",
            fromUserName: "Alice",
            content: "在吗",
            isRead: false,
            createTime: "2026-12-25T09:02:00",
          },
          {
            id: "p2",
            fromUserID: "u1",
            toUserID: "u2",
            fromUserName: "我",
            content: "在的",
            isRead: false,
            createTime: "2026-12-25T09:03:00",
          },
        ],
      };
    }
    return { data: [] };
  }
  if (url.includes("chat/markPrivateMessagesRead")) {
    return { data: { count: 1 } };
  }
  if (url.includes("chat/sendPrivateMessage")) {
    const body = JSON.parse(String(init?.body ?? "{}")) as { toUserID: string; content: string };
    return {
      data: {
        id: "p3",
        fromUserID: "u1",
        toUserID: body.toUserID,
        fromUserName: "我",
        toUserName: "Alice",
        content: body.content,
        isRead: false,
        createTime: "2026-12-25T09:04:00",
      },
    };
  }
  return { data: null };
}

beforeEach(() => {
  handlers = null;
  hubMock.start.mockReset();
  hubMock.stop.mockReset();
  hubMock.joinUserGroup.mockReset();
  hubMock.joinRoom.mockReset();
  hubMock.leaveRoom.mockReset();
  hubMock.start.mockImplementation(async (next: ChatHubHandlers) => {
    handlers = next;
    next.onStateChange?.(true);
  });
  hubMock.stop.mockResolvedValue(undefined);
  hubMock.joinUserGroup.mockResolvedValue(undefined);
  hubMock.joinRoom.mockResolvedValue(undefined);
  hubMock.leaveRoom.mockResolvedValue(undefined);
});

afterEach(() => {
  vi.restoreAllMocks();
});

describe("React 聊天页", () => {
  it("聊天室收发消息、切换房间并接收实时广播", async () => {
    const fetchMock = mockFetch(defaultApi);
    renderChat();

    expect(await screen.findByText("历史消息")).toBeTruthy();
    expect(screen.getAllByText("公共聊天室").length).toBeGreaterThan(0);
    expect(screen.getByText("旧消息")).toBeTruthy();
    expect(await screen.findByText("实时连接")).toBeTruthy();
    await waitFor(() => {
      expect(hubMock.joinUserGroup).toHaveBeenCalledWith("u1");
      expect(hubMock.joinRoom).toHaveBeenCalledWith("r1", "我");
    });

    // 发送房间消息
    const input = screen.getByPlaceholderText("输入消息，Enter 发送，Shift+Enter 换行");
    fireEvent.change(input, { target: { value: "大家好" } });
    fireEvent.keyDown(input, { key: "Enter", code: "Enter", shiftKey: false });
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("sendRoomMessage"))).toBe(true);
    });
    expect(await screen.findByText("大家好")).toBeTruthy();

    // 接收另一端（例如 Angular）推送的新消息
    act(() => {
      handlers?.onRoomMessage(
        JSON.stringify({
          id: "m3",
          roomID: "r1",
          sendUserID: "u2",
          sendUserName: "Alice",
          content: "来自 Angular 的消息",
          createTime: "2026-12-25T09:05:00",
        })
      );
      handlers?.onRoomMessage(
        JSON.stringify({
          id: "m3",
          roomID: "r1",
          sendUserID: "u2",
          sendUserName: "Alice",
          content: "来自 Angular 的消息",
          createTime: "2026-12-25T09:05:00",
        })
      );
      handlers?.onRoomMessage(
        JSON.stringify({ id: "m9", roomID: "r2", sendUserID: "u2", content: "二号房消息" })
      );
      handlers?.onRoomMessage("not-json");
    });
    await waitFor(() =>
      expect(
        screen
          .getAllByText("来自 Angular 的消息")
          .filter((el) => el.classList.contains("chat-bubble")).length
      ).toBe(1)
    );

    // 切换到第二房间
    fireEvent.click(screen.getByText("二号房"));
    await waitFor(() => {
      expect(hubMock.leaveRoom).toHaveBeenCalledWith("r1", "我");
      expect(hubMock.joinRoom).toHaveBeenCalledWith("r2", "我");
    });

    // 重连后重新加入用户组与当前房间
    act(() => {
      handlers?.onReconnected?.();
    });
    await waitFor(() => {
      expect(hubMock.joinUserGroup).toHaveBeenLastCalledWith("u1");
      expect(hubMock.joinRoom).toHaveBeenLastCalledWith("r2", "我");
    });
  });

  it("好友私聊：联系人搜索、未读数、已读回执与私聊收发", async () => {
    const fetchMock = mockFetch(defaultApi);
    renderChat();
    expect(await screen.findByText("历史消息")).toBeTruthy();

    fireEvent.click(screen.getByRole("button", { name: /好友私聊/ }));
    expect(await screen.findByText("联系人")).toBeTruthy();
    expect(screen.getAllByText("Alice").length).toBeGreaterThan(0);
    expect(screen.getAllByText("Bob").length).toBeGreaterThan(0);
    expect(screen.getAllByText("2").length).toBeGreaterThan(0);

    // 搜索联系人
    const search = screen.getByPlaceholderText("搜索联系人");
    const side = screen.getByText("联系人").closest(".chat-side") as HTMLElement;
    fireEvent.change(search, { target: { value: "bob" } });
    expect(within(side).queryByText("Alice")).toBeNull();
    expect(within(side).getByText("Bob")).toBeTruthy();
    fireEvent.change(search, { target: { value: "" } });
    expect(within(side).getByText("Alice")).toBeTruthy();

    // 默认已选中第一个联系人并加载私聊记录
    expect(await screen.findByText("在吗")).toBeTruthy();
    expect(screen.getByText("在的")).toBeTruthy();
    expect(screen.getAllByText("未读").length).toBeGreaterThan(0);

    // 已读回执：对方阅读后自己的消息变为已读
    act(() => {
      handlers?.onPrivateRead(
        JSON.stringify({ fromUserID: "u1", toUserID: "u2", count: 1 })
      );
      handlers?.onPrivateRead("bad-json");
      handlers?.onPrivateRead(JSON.stringify({ fromUserID: "u9", toUserID: "u2", count: 1 }));
    });
    expect(screen.getAllByText("已读").length).toBeGreaterThan(0);

    // 收私聊消息（当前会话）
    act(() => {
      handlers?.onPrivateMessage(
        JSON.stringify({
          id: "p4",
          fromUserID: "u2",
          toUserID: "u1",
          fromUserName: "Alice",
          content: "新私聊",
          isRead: false,
          createTime: "2026-12-25T09:06:00",
        })
      );
      handlers?.onPrivateMessage("bad-json");
      handlers?.onPrivateMessage(
        JSON.stringify({ id: "x", fromUserID: "u8", toUserID: "u9", content: "无关" })
      );
    });
    expect(await screen.findByText("新私聊")).toBeTruthy();

    // 收非当前会话私聊：未读数 +1
    act(() => {
      handlers?.onPrivateMessage(
        JSON.stringify({
          id: "p5",
          fromUserID: "u3",
          toUserID: "u1",
          fromUserName: "Bob",
          content: "Bob 的新消息",
          isRead: false,
          createTime: "2026-12-25T09:07:00",
        })
      );
    });
    expect(screen.getAllByText("3").length).toBeGreaterThan(0);

    // 发送私聊
    const privateInput = screen.getByPlaceholderText("输入私聊消息，Enter 发送，Shift+Enter 换行");
    fireEvent.change(privateInput, { target: { value: "收到" } });
    fireEvent.click(screen.getByText("发送"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("sendPrivateMessage"))).toBe(true);
    });
    expect(await screen.findByText("收到")).toBeTruthy();

    // 切换到 Bob 会话
    fireEvent.click(screen.getByText("Bob"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("userID=u3"))).toBe(true);
    });

    // 在聊天室 tab 收到私聊消息时累计未读
    fireEvent.click(screen.getByRole("button", { name: "聊天室" }));
    act(() => {
      handlers?.onPrivateMessage(
        JSON.stringify({
          id: "p6",
          fromUserID: "u3",
          toUserID: "u1",
          fromUserName: "Bob",
          content: "又一条",
          isRead: false,
          createTime: "2026-12-25T09:08:00",
        })
      );
    });
  });

  it("接口失败与空数据时页面正常展示", async () => {
    const errorFetch = mockFetch(() => jsonResponse({ message: "boom" }, 500));
    const first = renderChat();
    expect(await screen.findByText("聊天")).toBeTruthy();
    await waitFor(() =>
      expect(errorFetch.mock.calls.some(([url]) => String(url).includes("getRooms"))).toBe(true)
    );
    first.unmount();
    errorFetch.mockRestore();

    mockFetch((url) => {
      if (url.includes("getRooms")) return { data: [] };
      if (url.includes("getUsers")) return { data: [] };
      if (url.includes("getUnreadCounts")) return jsonResponse({ message: "bad" }, 500);
      return { data: [] };
    });
    renderChat();
    await waitFor(() => expect(screen.getAllByText("聊天室").length).toBeGreaterThan(0));
    expect(await screen.findByText("暂无聊天室")).toBeTruthy();
    fireEvent.click(screen.getByRole("button", { name: /好友私聊/ }));
    await waitFor(() => expect(screen.getAllByText("暂无联系人").length).toBeGreaterThan(0));
  });

  it("SignalR 启动失败时保留页面并允许重试", async () => {
    vi.useFakeTimers();
    mockFetch((url) => {
      if (url.includes("getRooms")) return { data: [] };
      if (url.includes("getUsers")) return { data: [] };
      if (url.includes("getUnreadCounts")) return { data: [] };
      return { data: [] };
    });
    let calls = 0;
    hubMock.start.mockImplementation(async (next: ChatHubHandlers) => {
      calls += 1;
      if (calls === 1) {
        next.onStateChange?.(false);
        throw new Error("connect failed");
      }
      handlers = next;
      next.onStateChange?.(true);
    });
    renderChat();
    await act(async () => {
      await vi.advanceTimersByTimeAsync(1600);
    });
    expect(calls).toBeGreaterThanOrEqual(2);
    vi.useRealTimers();
  });
});
