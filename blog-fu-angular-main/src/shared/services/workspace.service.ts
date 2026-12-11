import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { isError } from "../utils/httpContextToken";
import { ResponseResult } from "../utils/entities";

// 新增人：fgz
// 新增时间：2026-12-11 09:20
// 新增内容：个人中心与首页看板的 HTTP 服务，页面组件不再直接注入 HttpClient。
@Injectable({ providedIn: "root" })
export class WorkspaceService {
  private readonly http = inject(HttpClient);

  public getProfile<T>(): Observable<ResponseResult<T>> {
    return this.http.get<ResponseResult<T>>("personal/getProfile", { ...isError });
  }

  public updateProfile(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>("personal/updateProfile", body, { ...isError });
  }

  public changePassword(body: { oldPassword: string; newPassword: string }): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>("personal/changePassword", body, { ...isError });
  }

  public getDashboardSummary<T>(): Observable<ResponseResult<T>> {
    return this.http.get<ResponseResult<T>>("dashboard/getSummary", { ...isError });
  }
}
