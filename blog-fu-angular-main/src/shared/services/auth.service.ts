import { HttpBackend, HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import {
  Observable,
  catchError,
  finalize,
  map,
  of,
  shareReplay,
  tap,
  throwError,
} from 'rxjs';
import { ResponseResult } from '../uilts/entities';
import { setAuthToken } from '../uilts/auth';
import { environment } from '../../environments/environment';

// 新增人：fgz
// 新增时间：2026-12-04 19:50
// 新增内容：前端会话服务。访问令牌只保存在内存（不写 localStorage），刷新令牌由后端
//           HttpOnly Cookie 保存；页面刷新或 401 时调用 /account/refreshToken 自动续期。
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly backend = inject(HttpBackend);
  private readonly router = inject(Router);
  private readonly rawHttp = new HttpClient(this.backend);
  private readonly accessToken = signal('');
  private refreshing$: Observable<string> | null = null;

  public getToken(): string {
    return this.accessToken();
  }

  public setAccessToken(token: string): void {
    this.accessToken.set(token ?? '');
    setAuthToken(token ?? '');
  }

  public clear(): void {
    this.accessToken.set('');
    setAuthToken('');
  }

  /**
   * 使用 HttpOnly Cookie 刷新访问令牌；并发调用共享同一个请求。
   */
  public refresh(): Observable<string> {
    if (this.refreshing$) {
      return this.refreshing$;
    }

    this.refreshing$ = this.rawHttp
      .post<ResponseResult<{ accessToken: string; expiresIn: number }>>(
        this.apiUrl('account/refreshToken'),
        {},
        { withCredentials: true }
      )
      .pipe(
        map((result) => result.data?.accessToken ?? ''),
        // 修改人：fgz
        // 修改时间：2026-12-04 17:45
        // 修改内容：刷新成功后同步模块级令牌（setAuthToken）。原来只更新 signal，
        //           F5 或 401 自动续期后 getAuthToken() 仍为空，聊天/上传会丢失当前用户。
        tap((token) => this.setAccessToken(token)),
        catchError((error) => {
          this.clear();
          return throwError(() => error);
        }),
        finalize(() => {
          this.refreshing$ = null;
        }),
        shareReplay(1)
      );

    return this.refreshing$;
  }

  /**
   * 页面刷新后没有内存令牌，先尝试用 Cookie 恢复会话。
   */
  public ensureSession(): Observable<boolean> {
    if (this.accessToken()) {
      return of(true);
    }

    return this.refresh().pipe(
      map((token) => !!token),
      catchError(() => of(false))
    );
  }

  /**
   * 退出登录：撤销服务端刷新令牌并回到登录页。
   */
  public logout(): void {
    this.rawHttp
      .post(this.apiUrl('account/logout'), {}, { withCredentials: true })
      .subscribe({ error: () => undefined });
    this.clear();
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：退出时一并清掉 userInfo，避免登录页/布局继续显示上一个账号的缓存信息。
    ['token', 'refreshToken', 'userInfo'].forEach((key) =>
      window.localStorage.removeItem(key)
    );
    void this.router.navigate(['/index']);
  }

  private apiUrl(path: string): string {
    return environment.baseURL + path;
  }
}
