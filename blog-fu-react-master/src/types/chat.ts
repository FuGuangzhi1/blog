// 新增人：fgz
// 新增时间：2026-12-25 09:30
// 新增内容：聊天室、私聊消息与联系人类型定义。
export interface ChatMessage {
  id: string;
  roomID: string;
  sendUserID: string;
  sendUserName?: string;
  content?: string;
  fileURL?: string;
  contentType?: number;
  createTime?: string;
}

export interface ChatRoom {
  id: string;
  name?: string;
  description?: string;
  messageCount: number;
  lastMessage?: ChatMessage | null;
}

export interface ChatUser {
  id: string;
  account?: string;
  name?: string;
  nickName?: string;
  avatarUrl?: string;
  online?: boolean;
}

export interface PrivateMessage {
  id: string;
  fromUserID: string;
  toUserID: string;
  fromUserName?: string;
  toUserName?: string;
  content?: string;
  fileURL?: string;
  contentType?: boolean;
  isRead?: boolean;
  createTime?: string;
}

export interface UnreadCount {
  userID: string;
  count: number;
}

export interface PrivateReadReceipt {
  fromUserID: string;
  toUserID: string;
  count: number;
}
