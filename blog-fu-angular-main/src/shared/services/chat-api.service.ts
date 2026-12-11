import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { isError } from "../utils/httpContextToken";
import { ResponseResult } from "../utils/entities";

// 新增人：fgz
// 新增时间：2026-12-11 09:20
// 新增内容：聊天室/好友私信的 HTTP 服务，SignalR 实时连接仍由 SignalrService 负责。
@Injectable({ providedIn: "root" })
export class ChatApiService {
  private readonly http = inject(HttpClient);

  public getRooms<T>(): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>("chat/getRooms", { ...isError });
  }

  public getRoomMessages<T>(roomID: string, page = 1, size = 100): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>("chat/getRoomMessages", {
      params: { roomID, page, size },
      ...isError,
    });
  }

  public sendRoomMessage<T>(roomID: string, content: string): Observable<ResponseResult<T>> {
    return this.http.post<ResponseResult<T>>(
      "chat/sendRoomMessage",
      { roomID, content, contentType: 1 },
      { ...isError }
    );
  }

  public getUsers<T>(): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>("chat/getUsers", { ...isError });
  }

  public getUnreadCounts(): Observable<ResponseResult<Array<{ userID: string; count: number }>>> {
    return this.http.get<ResponseResult<Array<{ userID: string; count: number }>>>(
      "chat/getUnreadCounts",
      { ...isError }
    );
  }

  public getPrivateMessages<T>(userID: string, page = 1, size = 100): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>("chat/getPrivateMessages", {
      params: { userID, page, size },
      ...isError,
    });
  }

  public markPrivateMessagesRead(userID: string): Observable<ResponseResult<{ count: number }>> {
    return this.http.post<ResponseResult<{ count: number }>>(
      "chat/markPrivateMessagesRead",
      null,
      { params: { userID }, ...isError }
    );
  }

  public sendPrivateMessage<T>(toUserID: string, content: string): Observable<ResponseResult<T>> {
    return this.http.post<ResponseResult<T>>(
      "chat/sendPrivateMessage",
      { toUserID, content, contentType: true },
      { ...isError }
    );
  }
}
