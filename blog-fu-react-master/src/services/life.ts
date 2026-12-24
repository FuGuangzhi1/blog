import { HabitItem, HabitToggleResult, TodoItem } from "../types/life";
import { apiRequest, buildQuery } from "./api";

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：生活助手接口封装：待办 CRUD/完成切换与习惯打卡。
export function getTodoList(params?: {
  date?: string;
  status?: "open" | "done";
}): Promise<TodoItem[]> {
  return apiRequest<TodoItem[]>(`life/getTodoList${buildQuery(params ?? {})}`).then((result) =>
    Array.isArray(result.data) ? result.data : []
  );
}

export function addTodo(params: {
  title: string;
  note?: string;
  priority?: number;
  dueDate?: string;
}): Promise<{ id: string } | undefined> {
  return apiRequest<{ id: string }>("life/addTodo", {
    method: "POST",
    body: JSON.stringify({
      title: params.title,
      note: params.note,
      priority: params.priority,
      dueDate: params.dueDate || null,
    }),
  }).then((result) => result.data);
}

export function editTodo(params: {
  id: string;
  title: string;
  note?: string;
  priority?: number;
  dueDate?: string;
}): Promise<{ id: string } | undefined> {
  return apiRequest<{ id: string }>("life/editTodo", {
    method: "PUT",
    body: JSON.stringify({
      id: params.id,
      title: params.title,
      note: params.note,
      priority: params.priority,
      dueDate: params.dueDate || null,
    }),
  }).then((result) => result.data);
}

export function toggleTodo(id: string): Promise<{ isCompleted: boolean } | undefined> {
  return apiRequest<{ id: string; isCompleted: boolean }>(
    `life/toggleTodo${buildQuery({ id })}`,
    { method: "POST" }
  ).then((result) => result.data);
}

export function removeTodo(id: string): Promise<unknown> {
  return apiRequest(`life/removeTodo${buildQuery({ id })}`, { method: "DELETE" });
}

export function getHabitList(): Promise<HabitItem[]> {
  return apiRequest<HabitItem[]>("life/getHabitList").then((result) =>
    Array.isArray(result.data) ? result.data : []
  );
}

export function saveHabit(params: {
  id?: string;
  name: string;
  color?: string;
  sort?: number;
}): Promise<{ id: string } | undefined> {
  return apiRequest<{ id: string }>("life/saveHabit", {
    method: "POST",
    body: JSON.stringify({
      id: params.id,
      name: params.name,
      color: params.color,
      sort: params.sort ?? 0,
    }),
  }).then((result) => result.data);
}

export function removeHabit(id: string): Promise<unknown> {
  return apiRequest(`life/removeHabit${buildQuery({ id })}`, { method: "DELETE" });
}

export function toggleHabitCheckin(
  habitId: string,
  date?: string
): Promise<HabitToggleResult | undefined> {
  return apiRequest<HabitToggleResult>(
    `life/toggleHabitCheckin${buildQuery({ habitId, date })}`,
    { method: "POST" }
  ).then((result) => result.data);
}
