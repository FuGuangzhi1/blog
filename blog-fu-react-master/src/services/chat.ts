import {
  ChatMessage,
  ChatRoom,
  ChatUser,
  PrivateMessage,
  UnreadCount,
} from "../types/chat";
import { apiRequest, buildQuery } from "./api";

// 新增人：fgz
// 新增时间：2026-12-25 09:30
// 新增内容：聊天室与好友私聊 HTTP 接口封装，实时消息由 chatHub 负责。
export function getRooms(): Promise<ChatRoom[]> {
  return apiRequest<ChatRoom[]>("chat/getRooms").then((result) =>
    Array.isArray(result.data) ? result.data : []
  );
}

export function getRoomMessages(
  roomID: string,
  page = 1,
  size = 100
): Promise<ChatMessage[]> {
  return apiRequest<ChatMessage[]>(
    `chat/getRoomMessages${buildQuery({ roomID, page, size })}`
  ).then((result) => (Array.isArray(result.data) ? result.data : []));
}

export function sendRoomMessage(
  roomID: string,
  content: string
): Promise<ChatMessage | undefined> {
  return apiRequest<ChatMessage>("chat/sendRoomMessage", {
    method: "POST",
    body: JSON.stringify({ roomID, content, contentType: 1 }),
  }).then((result) => result.data);
}

export function getChatUsers(keyword?: string): Promise<ChatUser[]> {
  return apiRequest<ChatUser[]>(`chat/getUsers${buildQuery({ keyword })}`).then(
    (result) => (Array.isArray(result.data) ? result.data : [])
  );
}

export function getUnreadCounts(): Promise<UnreadCount[]> {
  return apiRequest<UnreadCount[]>("chat/getUnreadCounts").then((result) =>
    Array.isArray(result.data) ? result.data : []
  );
}

export function getPrivateMessages(
  userID: string,
  page = 1,
  size = 100
): Promise<PrivateMessage[]> {
  return apiRequest<PrivateMessage[]>(
    `chat/getPrivateMessages${buildQuery({ userID, page, size })}`
  ).then((result) => (Array.isArray(result.data) ? result.data : []));
}

export function markPrivateMessagesRead(userID: string): Promise<number> {
  return apiRequest<{ count: number }>(
    `chat/markPrivateMessagesRead${buildQuery({ userID })}`,
    { method: "POST" }
  ).then((result) => result.data?.count ?? 0);
}

export function sendPrivateMessage(
  toUserID: string,
  content: string
): Promise<PrivateMessage | undefined> {
  return apiRequest<PrivateMessage>("chat/sendPrivateMessage", {
    method: "POST",
    body: JSON.stringify({ toUserID, content, contentType: true }),
  }).then((result) => result.data);
}
