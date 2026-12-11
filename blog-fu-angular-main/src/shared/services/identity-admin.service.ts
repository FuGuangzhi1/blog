import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { isError } from "../utils/httpContextToken";
import { ResponseResult } from "../utils/entities";

// 新增人：fgz
// 新增时间：2026-12-11 09:20
// 新增内容：角色/用户/资源权限的后台 HTTP 服务，供用户管理、角色、权限页复用。
@Injectable({ providedIn: "root" })
export class IdentityAdminService {
  private readonly http = inject(HttpClient);

  public queryRoles<T>(): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>("role/queryAll", { ...isError });
  }

  public addRole(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>("role/add", body, { ...isError });
  }

  public editRole(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>("role/edit", body, { ...isError });
  }

  public removeRole(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`role/remove?id=${id}`, { ...isError });
  }

  public queryUsers<T>(): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>("user/queryAll", { ...isError });
  }

  public removeUser(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`user/remove?id=${id}`, { ...isError });
  }

  public getResources<T>(): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>("resource/getAllResources", { ...isError });
  }

  public addResource(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>("resource/add", body, { ...isError });
  }

  public editResource(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>("resource/edit", body, { ...isError });
  }

  public removeResource(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>("resource/remove", {
      params: { id },
      ...isError,
    });
  }

  public getRoleResourceIds(roleID: string): Observable<ResponseResult<string[]>> {
    return this.http.get<ResponseResult<string[]>>("roleResource/getRoleResourceIds", {
      params: { roleID },
      ...isError,
    });
  }

  public saveRoleResources(roleID: string, resourceIDs: string[]): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>(
      "roleResource/saveRoleResources",
      { roleID, resourceIDs },
      { ...isError }
    );
  }
}
