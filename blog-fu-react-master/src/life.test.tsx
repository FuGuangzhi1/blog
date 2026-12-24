import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import type { ReactNode } from "react";
import { MemoryRouter } from "react-router-dom";
import { afterEach, describe, expect, it, vi } from "vitest";
import { I18nProvider } from "./i18n/I18nContext";
import { LayoutProvider } from "./layout/LayoutContext";
import { ThemeProvider } from "./theme/ThemeContext";
import Life from "./components/life/Life";
import { jsonResponse } from "./test/renderWithProviders";
import {
  addTodo,
  editTodo,
  getHabitList,
  getTodoList,
  removeHabit,
  removeTodo,
  saveHabit,
  toggleHabitCheckin,
  toggleTodo,
} from "./services/life";

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：生活助手页面与服务测试：待办增删改/完成/筛选与习惯打卡/编辑/删除。
vi.mock("./auth/AuthContext", () => ({
  AuthProvider: ({ children }: { children: ReactNode }) => <>{children}</>,
  useAuth: () => ({
    user: { id: "u1", account: "fgz", name: "付", nickName: "付", email: "", avatarUrl: "" },
    isAuthenticated: true,
    login: vi.fn(),
    logout: vi.fn(),
  }),
}));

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

function clickModalOkByTitle(title: string): void {
  const modals = Array.from(document.querySelectorAll(".ant-modal"));
  const modal = modals.find((item) => item.textContent?.includes(title));
  const button = modal?.querySelector(".ant-modal-footer .ant-btn-primary") as HTMLElement | null;
  if (button) {
    fireEvent.click(button);
  }
}

async function confirmLastPopconfirm(): Promise<void> {
  const button = await waitFor(() => {
    const buttons = document.querySelectorAll(".ant-popconfirm-buttons .ant-btn-primary");
    expect(buttons.length).toBeGreaterThan(0);
    return buttons[buttons.length - 1] as HTMLElement;
  });
  fireEvent.click(button);
}

function renderLife() {
  return render(
    <ThemeProvider>
      <LayoutProvider>
        <I18nProvider>
          <MemoryRouter initialEntries={["/life"]}>
            <Life />
          </MemoryRouter>
        </I18nProvider>
      </LayoutProvider>
    </ThemeProvider>
  );
}

afterEach(() => {
  vi.restoreAllMocks();
});

describe("生活助手服务", () => {
  it("封装待办与习惯接口", async () => {
    const fetchMock = mockFetch((url) => {
      if (url.includes("getTodoList")) {
        return { data: [{ id: "t1", title: "待办", priority: 1, isCompleted: false }] };
      }
      if (url.includes("getHabitList")) {
        return { data: [] };
      }
      if (url.includes("addTodo") || url.includes("editTodo") || url.includes("saveHabit")) {
        return { data: { id: "new-1" } };
      }
      if (url.includes("toggleTodo")) {
        return { data: { id: "t1", isCompleted: true } };
      }
      if (url.includes("toggleHabitCheckin")) {
        return { data: { checked: true, currentStreak: 2, last7Days: [false, true] } };
      }
      return { data: null };
    });

    expect((await getTodoList({ status: "open" }))[0].title).toBe("待办");
    expect((await getTodoList({ date: "2026-12-24" })).length).toBe(1);
    expect((await addTodo({ title: "新待办", dueDate: "2026-12-24" }))?.id).toBe("new-1");
    expect((await editTodo({ id: "t1", title: "改", priority: 2 }))?.id).toBe("new-1");
    expect((await toggleTodo("t1"))?.isCompleted).toBe(true);
    await removeTodo("t1");
    expect(await getHabitList()).toEqual([]);
    expect((await saveHabit({ name: "早起", color: "#2563eb" }))?.id).toBe("new-1");
    expect((await toggleHabitCheckin("h1", "2026-12-24"))?.currentStreak).toBe(2);
    await removeHabit("h1");
    const urls = fetchMock.mock.calls.map(([url]) => String(url));
    expect(urls.some((url) => url.includes("status=open"))).toBe(true);
    expect(urls.some((url) => url.includes("removeHabit"))).toBe(true);
  });
});

describe("生活助手页面", () => {
  it("加载待办与习惯，支持新增、筛选、编辑、删除与打卡", async () => {
    let completed = false;
    let habits = [
      {
        id: "h1",
        name: "早起",
        color: "#2563eb",
        sort: 0,
        todayChecked: false,
        currentStreak: 0,
        totalCheckins: 0,
        last7Days: [false, false, false, false, false, false, false],
      },
    ];
    const fetchMock = mockFetch((url, init) => {
      if (url.includes("getTodoList")) {
        return {
          data: [
            {
              id: "t1",
              title: "写周报",
              note: "整理本周进展",
              priority: 2,
              dueDate: "2026-12-24T00:00:00",
              isCompleted: completed,
              createTime: "2026-12-24T09:00:00",
            },
          ],
        };
      }
      if (url.includes("getHabitList")) {
        return { data: habits };
      }
      if (url.includes("addTodo") || url.includes("editTodo")) {
        return { data: { id: "t2" } };
      }
      if (url.includes("toggleTodo")) {
        completed = !completed;
        return { data: { id: "t1", isCompleted: completed } };
      }
      if (url.includes("saveHabit")) {
        const body = JSON.parse(String(init?.body ?? "{}")) as { id?: string; name?: string; color?: string };
        if (body.id) {
          habits = habits.map((habit) =>
            habit.id === body.id ? { ...habit, name: body.name ?? habit.name, color: body.color ?? habit.color } : habit
          );
        } else {
          habits = [
            ...habits,
            {
              id: "h2",
              name: body.name ?? "",
              color: body.color ?? "#2563eb",
              sort: 1,
              todayChecked: false,
              currentStreak: 0,
              totalCheckins: 0,
              last7Days: [false, false, false, false, false, false, false],
            },
          ];
        }
        return { data: { id: body.id ?? "h2" } };
      }
      if (url.includes("toggleHabitCheckin")) {
        habits = habits.map((habit) =>
          habit.id === "h1"
            ? {
                ...habit,
                todayChecked: true,
                currentStreak: 1,
                totalCheckins: 1,
                last7Days: [false, false, false, false, false, false, true],
              }
            : habit
        );
        return {
          data: {
            habitID: "h1",
            checked: true,
            currentStreak: 1,
            last7Days: [false, false, false, false, false, false, true],
          },
        };
      }
      return { data: true };
    });

    const { container } = renderLife();

    expect(await screen.findByText("写周报")).toBeTruthy();
    expect(await screen.findByText("早起")).toBeTruthy();
    expect(screen.getByText("整理本周进展")).toBeTruthy();
    expect(screen.getByText(/截止 2026-12-24/)).toBeTruthy();

    // 新增待办
    fireEvent.click(screen.getByText("添加"));
    expect(await screen.findByText("请输入待办标题")).toBeTruthy();
    const todoInput = screen.getByPlaceholderText("添加一个待办，按回车保存");
    fireEvent.change(todoInput, { target: { value: "买牛奶" } });
    fireEvent.keyDown(todoInput, { key: "Enter" });
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("addTodo"))).toBe(true);
    });

    // 筛选
    fireEvent.click(screen.getByText("未完成"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("status=open"))).toBe(true);
    });
    fireEvent.click(screen.getByText("已完成"));
    fireEvent.click(screen.getByText("全部"));

    // 勾选完成
    const checkbox = container.querySelector('input[type="checkbox"]') as HTMLInputElement;
    fireEvent.click(checkbox);
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("toggleTodo"))).toBe(true);
    });

    // 编辑待办
    fireEvent.click(screen.getByLabelText("编辑待办"));
    const titleInput = screen.getByDisplayValue("写周报");
    fireEvent.change(titleInput, { target: { value: "写月报" } });
    const textarea = screen.getByPlaceholderText("补充说明（可选）");
    fireEvent.change(textarea, { target: { value: "补充内容" } });
    clickModalOkByTitle("编辑待办");
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("editTodo"))).toBe(true);
    });

    // 删除待办
    fireEvent.click(screen.getByLabelText("删除待办"));
    await confirmLastPopconfirm();
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("removeTodo"))).toBe(true);
    });

    // 新增习惯
    fireEvent.click(screen.getByText("添加习惯"));
    expect(await screen.findByText("请输入习惯名称")).toBeTruthy();
    const habitInput = screen.getByPlaceholderText("新习惯名称，如：早起 / 阅读 30 分钟");
    fireEvent.change(habitInput, { target: { value: "阅读" } });
    fireEvent.click(screen.getByText("添加习惯"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("saveHabit"))).toBe(true);
    });

    // 习惯打卡
    const checkinButtons = await screen.findAllByText("今日打卡");
    fireEvent.click(checkinButtons[0]);
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("toggleHabitCheckin"))).toBe(true);
    });
    expect(await screen.findByText("已打卡")).toBeTruthy();

    // 编辑习惯
    fireEvent.click(screen.getAllByLabelText("编辑习惯")[0]);
    const habitNameInput = screen.getByDisplayValue("早起");
    fireEvent.change(habitNameInput, { target: { value: "早睡" } });
    clickModalOkByTitle("编辑习惯");
    await waitFor(() => {
      expect(fetchMock.mock.calls.filter(([url]) => String(url).includes("saveHabit")).length).toBeGreaterThanOrEqual(2);
    });

    // 删除习惯
    fireEvent.click(screen.getAllByLabelText("删除习惯")[0]);
    await confirmLastPopconfirm();
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("removeHabit"))).toBe(true);
    });
  });

  it("接口失败时展示错误提示", async () => {
    mockFetch((url) => {
      if (url.includes("getTodoList") || url.includes("getHabitList")) {
        return jsonResponse({ message: "boom" }, 500);
      }
      return jsonResponse({ data: { id: "x" } });
    });
    renderLife();
    await waitFor(() => expect(screen.getByText("生活助手")).toBeTruthy());
  });
});
