// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：生活助手（待办与习惯打卡）前端类型定义。
export interface TodoItem {
  id: string;
  title?: string;
  note?: string;
  priority: number;
  dueDate?: string;
  isCompleted: boolean;
  completedTime?: string;
  createTime?: string;
}

export interface HabitItem {
  id: string;
  name?: string;
  color?: string;
  sort?: number;
  todayChecked: boolean;
  currentStreak: number;
  totalCheckins: number;
  last7Days: boolean[];
  createTime?: string;
}

export interface HabitToggleResult {
  checked: boolean;
  currentStreak: number;
  last7Days: boolean[];
}
