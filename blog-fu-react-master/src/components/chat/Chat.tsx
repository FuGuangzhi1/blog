import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { Avatar, Button, Empty, Input, Spin, message } from "antd";
import {
  ReloadOutlined,
  SearchOutlined,
  SendOutlined,
  TeamOutlined,
  UserOutlined,
} from "@ant-design/icons";
import { useAuth } from "../../auth/AuthContext";
import { useI18n } from "../../i18n/I18nContext";
import { usePageMeta } from "../../hooks/usePageMeta";
import { assetUrl } from "../../config/APIURL";
import {
  getChatUsers,
  getPrivateMessages,
  getRoomMessages,
  getRooms,
  getUnreadCounts,
  markPrivateMessagesRead,
  sendPrivateMessage,
  sendRoomMessage,
} from "../../services/chat";
import { chatHub } from "../../services/chatHub";
import {
  ChatMessage,
  ChatRoom,
  ChatUser,
  PrivateMessage,
  PrivateReadReceipt,
} from "../../types/chat";
import "./chat.scss";

// 新增人：fgz
// 新增时间：2026-12-25 09:30
// 新增内容：React 聊天页。支持公共聊天室与好友私聊，与 Angular 端共用后端 Chat/SignalR Hub，
//           两端可实时收发消息；包含未读数、已读回执、自动滚动与断线重连。
type ChatTab = "room" | "private";

function formatDateTime(value?: string): string {
  if (!value) {
    return "";
  }
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return "";
  }
  const pad = (num: number): string => String(num).padStart(2, "0");
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())} ${pad(date.getHours())}:${pad(date.getMinutes())}`;
}

export default function Chat() {
  const { t } = useI18n();
  const { user } = useAuth();
  const tRef = useRef(t);
  tRef.current = t;

  const [activeTab, setActiveTab] = useState<ChatTab>("room");
  const [connected, setConnected] = useState(false);

  const [rooms, setRooms] = useState<ChatRoom[]>([]);
  const [selectedRoomId, setSelectedRoomId] = useState("");
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [content, setContent] = useState("");
  const [loadingRooms, setLoadingRooms] = useState(false);
  const [loadingMessages, setLoadingMessages] = useState(false);
  const [sending, setSending] = useState(false);

  const [users, setUsers] = useState<ChatUser[]>([]);
  const [usersLoading, setUsersLoading] = useState(false);
  const [keyword, setKeyword] = useState("");
  const [selectedUserId, setSelectedUserId] = useState("");
  const [privateMessages, setPrivateMessages] = useState<PrivateMessage[]>([]);
  const [privateContent, setPrivateContent] = useState("");
  const [privateLoading, setPrivateLoading] = useState(false);
  const [privateSending, setPrivateSending] = useState(false);
  const [unreadMap, setUnreadMap] = useState<Record<string, number>>({});

  const currentUserId = user?.id ?? "";
  const currentUserName =
    user?.nickName || user?.name || user?.account || t("chat.defaultUser");

  const selectedRoomRef = useRef("");
  const selectedUserRef = useRef("");
  const activeTabRef = useRef<ChatTab>("room");
  const userNameRef = useRef(currentUserName);
  const roomReqRef = useRef(0);
  const privateReqRef = useRef(0);
  const roomListRef = useRef<HTMLDivElement | null>(null);
  const privateListRef = useRef<HTMLDivElement | null>(null);

  usePageMeta({ title: t("chat.title"), description: t("chat.subtitle") });

  useEffect(() => {
    selectedRoomRef.current = selectedRoomId;
  }, [selectedRoomId]);

  useEffect(() => {
    selectedUserRef.current = selectedUserId;
  }, [selectedUserId]);

  useEffect(() => {
    activeTabRef.current = activeTab;
  }, [activeTab]);

  useEffect(() => {
    userNameRef.current = currentUserName;
  }, [currentUserName]);

  useEffect(() => {
    const element = roomListRef.current;
    if (element) {
      element.scrollTop = element.scrollHeight;
    }
  }, [messages]);

  useEffect(() => {
    const element = privateListRef.current;
    if (element) {
      element.scrollTop = element.scrollHeight;
    }
  }, [privateMessages]);

  const loadRoomMessages = useCallback(async (roomId: string): Promise<void> => {
    const seq = ++roomReqRef.current;
    setLoadingMessages(true);
    try {
      const items = await getRoomMessages(roomId, 1, 100);
      if (seq !== roomReqRef.current || selectedRoomRef.current !== roomId) {
        return;
      }
      setMessages(items);
    } catch (error) {
      if (seq === roomReqRef.current && selectedRoomRef.current === roomId) {
        message.error(error instanceof Error ? error.message : tRef.current("chat.loadError"));
      }
    } finally {
      if (seq === roomReqRef.current) {
        setLoadingMessages(false);
      }
    }
  }, []);

  const selectRoom = useCallback(
    (room: ChatRoom): void => {
      const previous = selectedRoomRef.current;
      if (previous === room.id) {
        return;
      }
      if (previous) {
        void chatHub.leaveRoom(previous, userNameRef.current);
      }
      selectedRoomRef.current = room.id;
      setSelectedRoomId(room.id);
      setMessages([]);
      void chatHub.joinRoom(room.id, userNameRef.current);
      void loadRoomMessages(room.id);
    },
    [loadRoomMessages]
  );

  const loadRooms = useCallback(async (): Promise<void> => {
    setLoadingRooms(true);
    try {
      const items = await getRooms();
      setRooms(items);
      if (items.length > 0 && !selectedRoomRef.current) {
        selectRoom(items[0]);
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : tRef.current("chat.loadError"));
      setRooms([]);
    } finally {
      setLoadingRooms(false);
    }
  }, [selectRoom]);

  const markRead = useCallback(async (userId: string): Promise<void> => {
    try {
      await markPrivateMessagesRead(userId);
    } catch {
      // 已读上报失败不打断聊天
    }
    setUnreadMap((prev) => ({ ...prev, [userId]: 0 }));
    setPrivateMessages((prev) =>
      prev.map((item) => (item.fromUserID === userId ? { ...item, isRead: true } : item))
    );
  }, []);

  const loadPrivateMessages = useCallback(async (userId: string): Promise<void> => {
    const seq = ++privateReqRef.current;
    setPrivateLoading(true);
    try {
      const items = await getPrivateMessages(userId, 1, 100);
      if (seq !== privateReqRef.current || selectedUserRef.current !== userId) {
        return;
      }
      setPrivateMessages(items);
    } catch (error) {
      if (seq === privateReqRef.current && selectedUserRef.current === userId) {
        message.error(error instanceof Error ? error.message : tRef.current("chat.loadError"));
      }
    } finally {
      if (seq === privateReqRef.current) {
        setPrivateLoading(false);
      }
    }
  }, []);

  const selectUser = useCallback(
    (target: ChatUser): void => {
      if (!target || selectedUserRef.current === target.id) {
        return;
      }
      selectedUserRef.current = target.id;
      setSelectedUserId(target.id);
      setPrivateMessages([]);
      void loadPrivateMessages(target.id);
      void markRead(target.id);
    },
    [loadPrivateMessages, markRead]
  );

  const loadUsers = useCallback(async (): Promise<void> => {
    setUsersLoading(true);
    try {
      const items = await getChatUsers();
      setUsers(items);
      if (items.length > 0 && !selectedUserRef.current) {
        selectUser(items[0]);
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : tRef.current("chat.loadError"));
      setUsers([]);
    } finally {
      setUsersLoading(false);
    }
  }, [selectUser]);

  const loadUnread = useCallback(async (): Promise<void> => {
    try {
      const items = await getUnreadCounts();
      const map: Record<string, number> = {};
      items.forEach((item) => {
        map[item.userID] = item.count;
      });
      setUnreadMap(map);
    } catch {
      // 未读数加载失败不影响聊天
    }
  }, []);

  useEffect(() => {
    if (activeTab === "private" && selectedUserId) {
      void markRead(selectedUserId);
    }
  }, [activeTab, selectedUserId, markRead]);

  const handleRoomIncoming = useCallback((payload: string): void => {
    try {
      const incoming = JSON.parse(payload) as ChatMessage;
      setRooms((prev) =>
        prev.map((room) =>
          room.id === incoming.roomID
            ? {
                ...room,
                lastMessage: incoming,
                messageCount: (room.messageCount ?? 0) + 1,
              }
            : room
        )
      );
      if (incoming.roomID !== selectedRoomRef.current) {
        return;
      }
      setMessages((prev) =>
        prev.some((item) => item.id === incoming.id) ? prev : [...prev, incoming]
      );
    } catch {
      // 非本页的广播消息直接忽略
    }
  }, []);

  const handlePrivateIncoming = useCallback(
    (payload: string): void => {
      try {
        const incoming = JSON.parse(payload) as PrivateMessage;
        if (incoming.fromUserID !== currentUserId && incoming.toUserID !== currentUserId) {
          return;
        }
        const selected = selectedUserRef.current;
        const belongsToConversation =
          incoming.fromUserID === selected || incoming.toUserID === selected;
        if (belongsToConversation) {
          setPrivateMessages((prev) =>
            prev.some((item) => item.id === incoming.id) ? prev : [...prev, incoming]
          );
          if (
            incoming.fromUserID === selected &&
            activeTabRef.current === "private"
          ) {
            void markRead(selected);
          } else if (incoming.fromUserID !== currentUserId) {
            setUnreadMap((prev) => ({
              ...prev,
              [incoming.fromUserID]: (prev[incoming.fromUserID] ?? 0) + 1,
            }));
          }
        } else if (incoming.fromUserID !== currentUserId) {
          setUnreadMap((prev) => ({
            ...prev,
            [incoming.fromUserID]: (prev[incoming.fromUserID] ?? 0) + 1,
          }));
        }
      } catch {
        // 忽略非法消息
      }
    },
    [currentUserId, markRead]
  );

  const handlePrivateReadReceipt = useCallback(
    (payload: string): void => {
      try {
        const receipt = JSON.parse(payload) as PrivateReadReceipt;
        if (receipt.fromUserID !== currentUserId) {
          return;
        }
        setPrivateMessages((prev) =>
          prev.map((item) =>
            item.fromUserID === receipt.fromUserID && item.toUserID === receipt.toUserID
              ? { ...item, isRead: true }
              : item
          )
        );
      } catch {
        // 忽略非法回执
      }
    },
    [currentUserId]
  );

  useEffect(() => {
    if (!currentUserId) {
      return undefined;
    }
    let disposed = false;
    let retryTimer: ReturnType<typeof setTimeout> | undefined;
    let attempts = 0;

    const connect = async (): Promise<void> => {
      try {
        await chatHub.start({
          onRoomMessage: handleRoomIncoming,
          onPrivateMessage: handlePrivateIncoming,
          onPrivateRead: handlePrivateReadReceipt,
          onStateChange: (next) => {
            if (!disposed) {
              setConnected(next);
            }
          },
          onReconnected: () => {
            void chatHub.joinUserGroup(currentUserId);
            if (selectedRoomRef.current) {
              void chatHub.joinRoom(selectedRoomRef.current, userNameRef.current);
            }
          },
        });
        if (disposed) {
          void chatHub.stop();
          return;
        }
        setConnected(true);
        await chatHub.joinUserGroup(currentUserId);
        if (selectedRoomRef.current) {
          await chatHub.joinRoom(selectedRoomRef.current, userNameRef.current);
        }
      } catch {
        if (!disposed && attempts < 5) {
          attempts += 1;
          retryTimer = setTimeout(() => void connect(), 1500);
        }
      }
    };

    void connect();
    return () => {
      disposed = true;
      if (retryTimer) {
        clearTimeout(retryTimer);
      }
      void chatHub.stop();
    };
  }, [currentUserId, handleRoomIncoming, handlePrivateIncoming, handlePrivateReadReceipt]);

  useEffect(() => {
    void loadRooms();
    void loadUsers();
    void loadUnread();
  }, [loadRooms, loadUsers, loadUnread]);

  const filteredUsers = useMemo(() => {
    const key = keyword.trim().toLowerCase();
    if (!key) {
      return users;
    }
    return users.filter((item) =>
      [item.account, item.name, item.nickName]
        .filter(Boolean)
        .some((value) => value!.toLowerCase().includes(key))
    );
  }, [users, keyword]);

  const selectedRoom = useMemo(
    () => rooms.find((room) => room.id === selectedRoomId),
    [rooms, selectedRoomId]
  );
  const selectedUser = useMemo(
    () => users.find((item) => item.id === selectedUserId),
    [users, selectedUserId]
  );
  const totalUnread = useMemo(
    () => Object.values(unreadMap).reduce((sum, count) => sum + count, 0),
    [unreadMap]
  );

  const handleSendRoom = async (): Promise<void> => {
    const text = content.trim();
    if (!text || !selectedRoomId || sending) {
      return;
    }
    setSending(true);
    try {
      const sent = await sendRoomMessage(selectedRoomId, text);
      setContent("");
      if (sent) {
        setMessages((prev) =>
          prev.some((item) => item.id === sent.id) ? prev : [...prev, sent]
        );
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("chat.sendFailed"));
    } finally {
      setSending(false);
    }
  };

  const handleSendPrivate = async (): Promise<void> => {
    const text = privateContent.trim();
    if (!text || !selectedUserId || privateSending) {
      return;
    }
    setPrivateSending(true);
    try {
      const sent = await sendPrivateMessage(selectedUserId, text);
      setPrivateContent("");
      if (sent) {
        setPrivateMessages((prev) =>
          prev.some((item) => item.id === sent.id) ? prev : [...prev, sent]
        );
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("chat.sendFailed"));
    } finally {
      setPrivateSending(false);
    }
  };

  const userLabel = (item: ChatUser): string =>
    item.nickName || item.name || item.account || "-";

  return (
    <div id="chat" className="chat-page">
      <div className="page-hero">
        <div>
          <span className="page-kicker">{t("chat.kicker")}</span>
          <h1>{t("chat.title")}</h1>
          <p>{t("chat.subtitle")}</p>
        </div>
      </div>

      <div className="chat-toolbar">
        <div className="chat-tabs">
          <button
            type="button"
            className={`chat-tab${activeTab === "room" ? " active" : ""}`}
            onClick={() => setActiveTab("room")}
          >
            {t("chat.tabRoom")}
          </button>
          <button
            type="button"
            className={`chat-tab${activeTab === "private" ? " active" : ""}`}
            onClick={() => setActiveTab("private")}
          >
            {t("chat.tabPrivate")}
            {totalUnread > 0 ? <span className="chat-unread-pill">{totalUnread > 99 ? "99+" : totalUnread}</span> : null}
          </button>
        </div>
        <span className={`chat-conn${connected ? " online" : ""}`}>
          <i aria-hidden="true" />
          {connected ? t("chat.connected") : t("chat.connecting")}
        </span>
      </div>

      {activeTab === "room" ? (
        <div className="chat-layout">
          <aside className="chat-side">
            <div className="chat-side-head">
              <span>
                <TeamOutlined /> {t("chat.rooms")}
              </span>
              <Button
                type="text"
                size="small"
                icon={<ReloadOutlined />}
                aria-label={t("chat.refresh")}
                onClick={() => void loadRooms()}
              />
            </div>
            <Spin spinning={loadingRooms && rooms.length === 0}>
              {rooms.length === 0 ? (
                <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description={t("chat.noRooms")} />
              ) : (
                <div className="chat-list">
                  {rooms.map((room) => (
                    <button
                      key={room.id}
                      type="button"
                      className={`chat-list-item${room.id === selectedRoomId ? " active" : ""}`}
                      onClick={() => selectRoom(room)}
                    >
                      <span className="chat-list-avatar">
                        <TeamOutlined />
                      </span>
                      <span className="chat-list-main">
                        <strong>{room.name || "-"}</strong>
                        <small>
                          {room.lastMessage?.content || room.description || t("chat.noMessage")}
                        </small>
                      </span>
                      {room.messageCount > 0 ? (
                        <span className="chat-count">
                          {room.messageCount > 99 ? "99+" : room.messageCount}
                        </span>
                      ) : null}
                    </button>
                  ))}
                </div>
              )}
            </Spin>
          </aside>

          <section className="chat-panel">
            <header className="chat-panel-head">
              <div>
                <strong>{selectedRoom?.name || t("chat.selectRoom")}</strong>
                {selectedRoom?.description ? <small>{selectedRoom.description}</small> : null}
              </div>
            </header>

            <div ref={roomListRef} className="chat-messages">
              <Spin spinning={loadingMessages}>
                {messages.length === 0 ? (
                  <Empty
                    image={Empty.PRESENTED_IMAGE_SIMPLE}
                    description={t("chat.noHistory")}
                  />
                ) : (
                  messages.map((item) => {
                    const mine = item.sendUserID === currentUserId;
                    return (
                      <div key={item.id} className={`chat-message${mine ? " mine" : ""}`}>
                        <Avatar size={30} icon={<UserOutlined />} />
                        <div className="chat-message-body">
                          <div className="chat-message-meta">
                            <span>{item.sendUserName || t("chat.anonymous")}</span>
                            <time>{formatDateTime(item.createTime)}</time>
                          </div>
                          <div className="chat-bubble">{item.content}</div>
                        </div>
                      </div>
                    );
                  })
                )}
              </Spin>
            </div>

            <footer className="chat-input">
              <Input.TextArea
                value={content}
                maxLength={500}
                showCount
                autoSize={{ minRows: 2, maxRows: 4 }}
                disabled={!selectedRoomId}
                placeholder={
                  selectedRoomId ? t("chat.inputPlaceholder") : t("chat.selectRoom")
                }
                onChange={(event) => setContent(event.target.value)}
                onPressEnter={(event) => {
                  if (!event.shiftKey) {
                    event.preventDefault();
                    void handleSendRoom();
                  }
                }}
              />
              <div className="chat-input-actions">
                <span>{t("chat.enterTip")}</span>
                <Button
                  type="primary"
                  icon={<SendOutlined />}
                  loading={sending}
                  disabled={!selectedRoomId || !content.trim()}
                  onClick={() => void handleSendRoom()}
                >
                  {t("chat.send")}
                </Button>
              </div>
            </footer>
          </section>
        </div>
      ) : (
        <div className="chat-layout">
          <aside className="chat-side">
            <div className="chat-side-head">
              <span>
                <UserOutlined /> {t("chat.contacts")}
              </span>
            </div>
            <div className="chat-search">
              <Input
                allowClear
                size="small"
                prefix={<SearchOutlined />}
                value={keyword}
                placeholder={t("chat.searchPlaceholder")}
                onChange={(event) => setKeyword(event.target.value)}
              />
            </div>
            <Spin spinning={usersLoading && users.length === 0}>
              {filteredUsers.length === 0 ? (
                <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description={t("chat.noUsers")} />
              ) : (
                <div className="chat-list">
                  {filteredUsers.map((item) => (
                    <button
                      key={item.id}
                      type="button"
                      className={`chat-list-item${item.id === selectedUserId ? " active" : ""}`}
                      onClick={() => selectUser(item)}
                    >
                      <Avatar
                        size={34}
                        src={assetUrl(item.avatarUrl) || undefined}
                        icon={<UserOutlined />}
                      />
                      <span className="chat-list-main">
                        <strong>{userLabel(item)}</strong>
                        <small>@{item.account || "-"}</small>
                      </span>
                      {unreadMap[item.id] ? (
                        <span className="chat-count">
                          {unreadMap[item.id] > 99 ? "99+" : unreadMap[item.id]}
                        </span>
                      ) : null}
                    </button>
                  ))}
                </div>
              )}
            </Spin>
          </aside>

          <section className="chat-panel">
            <header className="chat-panel-head">
              <div>
                <strong>{selectedUser ? userLabel(selectedUser) : t("chat.selectUser")}</strong>
                {selectedUser ? <small>@{selectedUser.account || "-"}</small> : null}
              </div>
            </header>

            <div ref={privateListRef} className="chat-messages">
              <Spin spinning={privateLoading}>
                {privateMessages.length === 0 ? (
                  <Empty
                    image={Empty.PRESENTED_IMAGE_SIMPLE}
                    description={t("chat.noHistory")}
                  />
                ) : (
                  privateMessages.map((item) => {
                    const mine = item.fromUserID === currentUserId;
                    const peerName = selectedUser ? userLabel(selectedUser) : "-";
                    return (
                      <div key={item.id} className={`chat-message${mine ? " mine" : ""}`}>
                        <Avatar size={30} icon={<UserOutlined />} />
                        <div className="chat-message-body">
                          <div className="chat-message-meta">
                            <span>
                              {mine
                                ? currentUserName
                                : item.fromUserName || peerName}
                            </span>
                            <time>{formatDateTime(item.createTime)}</time>
                            {mine ? (
                              <em className={`chat-read-state${item.isRead ? " read" : ""}`}>
                                {item.isRead ? t("chat.read") : t("chat.unread")}
                              </em>
                            ) : null}
                          </div>
                          <div className="chat-bubble">{item.content}</div>
                        </div>
                      </div>
                    );
                  })
                )}
              </Spin>
            </div>

            <footer className="chat-input">
              <Input.TextArea
                value={privateContent}
                maxLength={300}
                showCount
                autoSize={{ minRows: 2, maxRows: 4 }}
                disabled={!selectedUserId}
                placeholder={
                  selectedUserId ? t("chat.privateInputPlaceholder") : t("chat.selectUser")
                }
                onChange={(event) => setPrivateContent(event.target.value)}
                onPressEnter={(event) => {
                  if (!event.shiftKey) {
                    event.preventDefault();
                    void handleSendPrivate();
                  }
                }}
              />
              <div className="chat-input-actions">
                <span>{t("chat.enterTip")}</span>
                <Button
                  type="primary"
                  icon={<SendOutlined />}
                  loading={privateSending}
                  disabled={!selectedUserId || !privateContent.trim()}
                  onClick={() => void handleSendPrivate()}
                >
                  {t("chat.send")}
                </Button>
              </div>
            </footer>
          </section>
        </div>
      )}
    </div>
  );
}
