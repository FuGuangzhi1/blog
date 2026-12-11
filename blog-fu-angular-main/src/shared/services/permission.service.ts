import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, map, of, shareReplay } from 'rxjs';
import { ResponseResult } from '../utils/entities';
import { isError } from '../utils/httpContextToken';

// 新增人：fgz
// 新增时间：2026-12-05 16:05
// 新增内容：后台角色查询服务。缓存 personal/getProfile 的角色列表，供路由守卫判断是否管理员，
//           避免每次进入受保护页面都重复请求。登录/退出时调用 clear() 失效缓存。
interface UserProfileRoles {
  roles?: string[];
}

@Injectable({ providedIn: 'root' })
export class PermissionService {
  private readonly http = inject(HttpClient);
  private profile$: Observable<UserProfileRoles | null> | null = null;

  public getProfile(): Observable<UserProfileRoles | null> {
    if (!this.profile$) {
      this.profile$ = this.http
        .get<ResponseResult<UserProfileRoles>>('personal/getProfile', { ...isError })
        .pipe(
          map((response) => response?.data ?? null),
          catchError(() => of(null)),
          shareReplay({ bufferSize: 1, refCount: false })
        );
    }
    return this.profile$;
  }

  public hasRole(role: string): Observable<boolean> {
    return this.getProfile().pipe(
      map((profile) => profile?.roles?.includes(role) ?? false)
    );
  }

  public clear(): void {
    this.profile$ = null;
  }
}
