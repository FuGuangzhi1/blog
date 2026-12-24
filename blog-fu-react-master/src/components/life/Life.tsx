import { useCallback, useEffect, useState } from "react";
import {
  Button,
  Card,
  Checkbox,
  Empty,
  Input,
  Modal,
  Popconfirm,
  Select,
  Spin,
  Tag,
  message,
} from "antd";
import {
  CheckOutlined,
  DeleteOutlined,
  EditOutlined,
  PlusOutlined,
} from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { usePageMeta } from "../../hooks/usePageMeta";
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
} from "../../services/life";
import { HabitItem, TodoItem } from "../../types/life";
import "./life.scss";

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：生活助手页。提供个人待办清单（优先级/截止日/完成状态/编辑）与习惯每日打卡（连续天数/近 7 天）。
const HABIT_COLORS = ["#2563eb", "#10b981", "#f59e0b", "#ef4444", "#8b5cf6", "#ec4899"];

type TodoFilter = "all" | "open" | "done";

function formatDateOnly(value?: string): string {
  if (!value) {
    return "";
  }
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return "";
  }
  const pad = (num: number): string => String(num).padStart(2, "0");
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

function priorityColor(priority: number): string {
  if (priority >= 2) {
    return "red";
  }
  if (priority === 1) {
    return "orange";
  }
  return "default";
}

export default function Life() {
  const { t } = useI18n();
  const [todos, setTodos] = useState<TodoItem[]>([]);
  const [habits, setHabits] = useState<HabitItem[]>([]);
  const [todosLoading, setTodosLoading] = useState(false);
  const [habitsLoading, setHabitsLoading] = useState(false);
  const [todoFilter, setTodoFilter] = useState<TodoFilter>("all");

  const [newTodoTitle, setNewTodoTitle] = useState("");
  const [newTodoPriority, setNewTodoPriority] = useState(1);
  const [newTodoDue, setNewTodoDue] = useState("");
  const [editingTodo, setEditingTodo] = useState<TodoItem | null>(null);
  const [editForm, setEditForm] = useState({
    title: "",
    note: "",
    priority: 1,
    dueDate: "",
  });

  const [newHabitName, setNewHabitName] = useState("");
  const [newHabitColor, setNewHabitColor] = useState(HABIT_COLORS[0]);
  const [editingHabit, setEditingHabit] = useState<HabitItem | null>(null);
  const [habitForm, setHabitForm] = useState({ name: "", color: HABIT_COLORS[0] });

  usePageMeta({ title: t("life.title"), description: t("life.subtitle") });

  const priorityOptions = [
    { value: 0, label: t("life.priorityLow") },
    { value: 1, label: t("life.priorityMedium") },
    { value: 2, label: t("life.priorityHigh") },
  ];

  const loadTodos = useCallback(
    async (filter: TodoFilter = todoFilter): Promise<void> => {
      setTodosLoading(true);
      try {
        const items = await getTodoList(filter === "all" ? undefined : { status: filter });
        setTodos(items);
      } catch (error) {
        message.error(error instanceof Error ? error.message : t("life.loadError"));
      } finally {
        setTodosLoading(false);
      }
    },
    [todoFilter, t]
  );

  const loadHabits = useCallback(async (): Promise<void> => {
    setHabitsLoading(true);
    try {
      const items = await getHabitList();
      setHabits(items);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.loadError"));
    } finally {
      setHabitsLoading(false);
    }
  }, [t]);

  useEffect(() => {
    void loadTodos(todoFilter);
  }, [loadTodos, todoFilter]);

  useEffect(() => {
    void loadHabits();
  }, [loadHabits]);

  const handleAddTodo = async (): Promise<void> => {
    if (!newTodoTitle.trim()) {
      message.warning(t("life.todoTitleRequired"));
      return;
    }
    try {
      await addTodo({
        title: newTodoTitle.trim(),
        priority: newTodoPriority,
        dueDate: newTodoDue || undefined,
      });
      setNewTodoTitle("");
      setNewTodoDue("");
      message.success(t("life.todoAdded"));
      await loadTodos();
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.todoFailed"));
    }
  };

  const handleToggleTodo = async (id: string): Promise<void> => {
    try {
      await toggleTodo(id);
      await loadTodos();
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.todoFailed"));
    }
  };

  const handleRemoveTodo = async (id: string): Promise<void> => {
    try {
      await removeTodo(id);
      message.success(t("life.todoRemoved"));
      await loadTodos();
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.todoFailed"));
    }
  };

  const openEditTodo = (todo: TodoItem): void => {
    setEditingTodo(todo);
    setEditForm({
      title: todo.title ?? "",
      note: todo.note ?? "",
      priority: todo.priority ?? 1,
      dueDate: formatDateOnly(todo.dueDate),
    });
  };

  const handleEditTodo = async (): Promise<void> => {
    if (!editingTodo) {
      return;
    }
    if (!editForm.title.trim()) {
      message.warning(t("life.todoTitleRequired"));
      return;
    }
    try {
      await editTodo({
        id: editingTodo.id,
        title: editForm.title.trim(),
        note: editForm.note.trim(),
        priority: editForm.priority,
        dueDate: editForm.dueDate || undefined,
      });
      setEditingTodo(null);
      message.success(t("life.todoUpdated"));
      await loadTodos();
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.todoFailed"));
    }
  };

  const handleAddHabit = async (): Promise<void> => {
    if (!newHabitName.trim()) {
      message.warning(t("life.habitNameRequired"));
      return;
    }
    try {
      await saveHabit({
        name: newHabitName.trim(),
        color: newHabitColor,
        sort: habits.length,
      });
      setNewHabitName("");
      message.success(t("life.habitAdded"));
      await loadHabits();
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.habitFailed"));
    }
  };

  const handleToggleCheckin = async (habit: HabitItem): Promise<void> => {
    try {
      const result = await toggleHabitCheckin(habit.id);
      if (result) {
        setHabits((current) =>
          current.map((item) =>
            item.id === habit.id
              ? {
                  ...item,
                  todayChecked: result.checked,
                  currentStreak: result.currentStreak,
                  last7Days: result.last7Days,
                  totalCheckins: Math.max(0, item.totalCheckins + (result.checked ? 1 : -1)),
                }
              : item
          )
        );
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.habitFailed"));
    }
  };

  const openEditHabit = (habit: HabitItem): void => {
    setEditingHabit(habit);
    setHabitForm({ name: habit.name ?? "", color: habit.color || HABIT_COLORS[0] });
  };

  const handleEditHabit = async (): Promise<void> => {
    if (!editingHabit) {
      return;
    }
    if (!habitForm.name.trim()) {
      message.warning(t("life.habitNameRequired"));
      return;
    }
    try {
      await saveHabit({
        id: editingHabit.id,
        name: habitForm.name.trim(),
        color: habitForm.color,
        sort: editingHabit.sort ?? 0,
      });
      setEditingHabit(null);
      message.success(t("life.habitUpdated"));
      await loadHabits();
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.habitFailed"));
    }
  };

  const handleRemoveHabit = async (id: string): Promise<void> => {
    try {
      await removeHabit(id);
      message.success(t("life.habitRemoved"));
      await loadHabits();
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("life.habitFailed"));
    }
  };

  return (
    <div id="life" className="life-page">
      <div className="page-hero">
        <div>
          <span className="page-kicker">{t("life.kicker")}</span>
          <h1>{t("life.title")}</h1>
          <p>{t("life.subtitle")}</p>
        </div>
      </div>

      <div className="life-grid">
        <Card className="life-card todo-card" title={t("life.todosTitle")}>
          <div className="life-add-row">
            <Input
              value={newTodoTitle}
              maxLength={200}
              placeholder={t("life.todoPlaceholder")}
              onChange={(event) => setNewTodoTitle(event.target.value)}
              onPressEnter={() => void handleAddTodo()}
            />
            <Select
              value={newTodoPriority}
              options={priorityOptions}
              className="life-priority-select"
              onChange={(value) => setNewTodoPriority(value)}
            />
            <Input
              type="date"
              className="life-date-input"
              value={newTodoDue}
              aria-label={t("life.todoDueDate")}
              onChange={(event) => setNewTodoDue(event.target.value)}
            />
            <Button
              type="primary"
              icon={<PlusOutlined />}
              onClick={() => void handleAddTodo()}
            >
              {t("life.todoAdd")}
            </Button>
          </div>

          <div className="life-filter-row">
            {(["all", "open", "done"] as TodoFilter[]).map((filter) => (
              <button
                key={filter}
                type="button"
                className={`life-filter-chip${todoFilter === filter ? " active" : ""}`}
                onClick={() => setTodoFilter(filter)}
              >
                {filter === "all"
                  ? t("life.todoFilterAll")
                  : filter === "open"
                    ? t("life.todoFilterOpen")
                    : t("life.todoFilterDone")}
              </button>
            ))}
          </div>

          <Spin spinning={todosLoading}>
            {todos.length === 0 ? (
              <Empty
                image={Empty.PRESENTED_IMAGE_SIMPLE}
                description={t("life.todoEmpty")}
              />
            ) : (
              <div className="todo-list">
                {todos.map((todo) => (
                  <div
                    key={todo.id}
                    className={`todo-item${todo.isCompleted ? " completed" : ""}`}
                  >
                    <Checkbox
                      checked={todo.isCompleted}
                      onChange={() => void handleToggleTodo(todo.id)}
                    />
                    <div className="todo-main">
                      <div className="todo-title-row">
                        <span className="todo-title">{todo.title}</span>
                        <Tag color={priorityColor(todo.priority)}>
                          {todo.priority >= 2
                            ? t("life.priorityHigh")
                            : todo.priority === 1
                              ? t("life.priorityMedium")
                              : t("life.priorityLow")}
                        </Tag>
                        {todo.dueDate ? (
                          <span className="todo-due">
                            {t("life.todoDuePrefix")} {formatDateOnly(todo.dueDate)}
                          </span>
                        ) : null}
                      </div>
                      {todo.note ? <p className="todo-note">{todo.note}</p> : null}
                    </div>
                    <div className="todo-actions">
                      <Button
                        type="text"
                        size="small"
                        icon={<EditOutlined />}
                        aria-label={t("life.todoEditTitle")}
                        onClick={() => openEditTodo(todo)}
                      />
                      <Popconfirm
                        title={t("life.todoRemoveConfirm")}
                        okText={t("common.confirm")}
                        cancelText={t("common.cancel")}
                        onConfirm={() => void handleRemoveTodo(todo.id)}
                      >
                        <Button
                          type="text"
                          size="small"
                          danger
                          icon={<DeleteOutlined />}
                          aria-label={t("life.todoRemove")}
                        />
                      </Popconfirm>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </Spin>
        </Card>

        <Card className="life-card habit-card" title={t("life.habitsTitle")}>
          <div className="life-add-row">
            <Input
              value={newHabitName}
              maxLength={100}
              placeholder={t("life.habitPlaceholder")}
              onChange={(event) => setNewHabitName(event.target.value)}
              onPressEnter={() => void handleAddHabit()}
            />
            <div className="habit-colors" aria-label={t("life.habitColor")}>
              {HABIT_COLORS.map((color) => (
                <button
                  key={color}
                  type="button"
                  className={`habit-color-dot${newHabitColor === color ? " active" : ""}`}
                  style={{ backgroundColor: color }}
                  aria-label={color}
                  onClick={() => setNewHabitColor(color)}
                />
              ))}
            </div>
            <Button
              type="primary"
              icon={<PlusOutlined />}
              onClick={() => void handleAddHabit()}
            >
              {t("life.habitAdd")}
            </Button>
          </div>

          <Spin spinning={habitsLoading}>
            {habits.length === 0 ? (
              <Empty
                image={Empty.PRESENTED_IMAGE_SIMPLE}
                description={t("life.habitEmpty")}
              />
            ) : (
              <div className="habit-list">
                {habits.map((habit) => (
                  <div key={habit.id} className="habit-item">
                    <div className="habit-head">
                      <span
                        className="habit-dot"
                        style={{ backgroundColor: habit.color || HABIT_COLORS[0] }}
                      />
                      <strong className="habit-name">{habit.name}</strong>
                      <span className="habit-streak">
                        {t("life.habitStreak", undefined, { days: habit.currentStreak })}
                      </span>
                      <div className="habit-actions">
                        <Button
                          type="text"
                          size="small"
                          icon={<EditOutlined />}
                          aria-label={t("life.habitEditTitle")}
                          onClick={() => openEditHabit(habit)}
                        />
                        <Popconfirm
                          title={t("life.habitRemoveConfirm")}
                          okText={t("common.confirm")}
                          cancelText={t("common.cancel")}
                          onConfirm={() => void handleRemoveHabit(habit.id)}
                        >
                          <Button
                            type="text"
                            size="small"
                            danger
                            icon={<DeleteOutlined />}
                            aria-label={t("life.habitRemove")}
                          />
                        </Popconfirm>
                      </div>
                    </div>
                    <div className="habit-bottom">
                      <div className="habit-days" aria-label={t("life.habitLast7Days")}>
                        {(habit.last7Days ?? []).map((checked, index) => (
                          <span
                            key={index}
                            className={`habit-day${checked ? " checked" : ""}`}
                            style={checked ? { backgroundColor: habit.color || HABIT_COLORS[0] } : undefined}
                          />
                        ))}
                      </div>
                      <span className="habit-total">
                        {t("life.habitTotal", undefined, { count: habit.totalCheckins ?? 0 })}
                      </span>
                      <Button
                        size="small"
                        type={habit.todayChecked ? "default" : "primary"}
                        icon={<CheckOutlined />}
                        onClick={() => void handleToggleCheckin(habit)}
                      >
                        {habit.todayChecked ? t("life.habitChecked") : t("life.habitCheckin")}
                      </Button>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </Spin>
        </Card>
      </div>

      <Modal
        open={Boolean(editingTodo)}
        title={t("life.todoEditTitle")}
        okText={t("common.confirm")}
        cancelText={t("common.cancel")}
        onOk={() => void handleEditTodo()}
        onCancel={() => setEditingTodo(null)}
      >
        <div className="life-modal-field">
          <label>{t("life.todoTitleLabel")}</label>
          <Input
            value={editForm.title}
            maxLength={200}
            onChange={(event) => setEditForm((form) => ({ ...form, title: event.target.value }))}
          />
        </div>
        <div className="life-modal-field">
          <label>{t("life.todoNote")}</label>
          <Input.TextArea
            rows={3}
            maxLength={1000}
            value={editForm.note}
            placeholder={t("life.todoNotePlaceholder")}
            onChange={(event) => setEditForm((form) => ({ ...form, note: event.target.value }))}
          />
        </div>
        <div className="life-modal-row">
          <div className="life-modal-field">
            <label>{t("life.todoPriority")}</label>
            <Select
              value={editForm.priority}
              options={priorityOptions}
              style={{ width: "100%" }}
              onChange={(value) => setEditForm((form) => ({ ...form, priority: value }))}
            />
          </div>
          <div className="life-modal-field">
            <label>{t("life.todoDueDate")}</label>
            <Input
              type="date"
              value={editForm.dueDate}
              onChange={(event) => setEditForm((form) => ({ ...form, dueDate: event.target.value }))}
            />
          </div>
        </div>
      </Modal>

      <Modal
        open={Boolean(editingHabit)}
        title={t("life.habitEditTitle")}
        okText={t("common.confirm")}
        cancelText={t("common.cancel")}
        onOk={() => void handleEditHabit()}
        onCancel={() => setEditingHabit(null)}
      >
        <div className="life-modal-field">
          <label>{t("life.habitNameLabel")}</label>
          <Input
            value={habitForm.name}
            maxLength={100}
            onChange={(event) => setHabitForm((form) => ({ ...form, name: event.target.value }))}
          />
        </div>
        <div className="life-modal-field">
          <label>{t("life.habitColor")}</label>
          <div className="habit-colors">
            {HABIT_COLORS.map((color) => (
              <button
                key={color}
                type="button"
                className={`habit-color-dot${habitForm.color === color ? " active" : ""}`}
                style={{ backgroundColor: color }}
                aria-label={color}
                onClick={() => setHabitForm((form) => ({ ...form, color }))}
              />
            ))}
          </div>
        </div>
      </Modal>
    </div>
  );
}
