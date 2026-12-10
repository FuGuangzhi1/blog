import { HttpClient, HttpResponse } from '@angular/common/http';
import { signal } from '@angular/core';
import { Injectable } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { debounceTime, finalize, map } from 'rxjs';
import { remove, set } from 'src/shared/utils/localStorage';
import { ResponseResult } from 'src/shared/utils/entities';
import { isError, isMessageAndError } from 'src/shared/utils/httpContextToken';
import { blobToDataURI } from '../utils';
import { AuthService } from './auth.service';
import { PermissionService } from './permission.service';
@Injectable({
  providedIn: 'root',
})
export class LoginService {
  public passwordVisible: boolean = false; //密码|文本
  public isLoginOK: boolean = false; //加载效果
  // 修改人：fgz 修改时间：2026-12-04 17:55
  // 修改内容：改为 signal，避免 FileReader 回调后不触发变更检测导致验证码一直不显示。
  public readonly imgData = signal('');
  // 修改人：fgz
  // 修改时间：2026-12-05 16:08
  // 修改内容：登录/退出时清理角色缓存，避免切换账号后仍沿用上一个用户的权限。
  public constructor(
    private http: HttpClient,
    private router: Router,
    private auth: AuthService,
    private permission: PermissionService
  ) {}

  // 修改人：fgz 修改时间：2026-12-05 17:51
  // 修改内容：登录表单与响应结构显式声明，移除 any；验证码请求按 Blob 响应处理。
  public submitForm = (loginData: LoginForm): void => {
    this.isLoginOK = true;
    this.http
      .post<ResponseResult<{ accessToken: string }>>(
        'account/loginNeedVerificationCode',
        loginData,
        { ...isMessageAndError }
      )
      .pipe(finalize(() => (this.isLoginOK = false)))
      .subscribe(({ data }) => {
        if (!data) return;
        // 修改人：fgz
        // 修改时间：2026-12-03 20:25
        // 修改内容：1) 原来把长期 refreshToken 当 accessToken 用，短令牌过期机制失效，改为分别保存；
        //           2) “记住我”原来把整个登录表单（含密码）escape 后写进 localStorage，等于明文存密码，
        //              改为只记住账号，密码永远不落盘。
        this.auth.setAccessToken(data.accessToken);
        this.permission.clear();
        window.localStorage.removeItem('token');
        window.localStorage.removeItem('refreshToken');
        set(
          'userInfo',
          loginData.rememberMe
            ? JSON.stringify({ emailOrAccount: loginData.emailOrAccount })
            : ''
        );
        this.router.navigate(['/home']);
      });
  };
  public getCode = (loginForm: FormGroup) => {
    this.http
      .get('account/getVerificationCodeV2', {
        responseType: 'blob',
        observe: 'response',
        ...isError,
      })
      .pipe(
        debounceTime(2 * 1000),
        map((r: HttpResponse<Blob>) => {
          loginForm.patchValue({
            verificationCodeKey: r.headers.get('codekey'),
          });
          return r.body;
        })
      )
      .subscribe((r) => {
        if (r) {
          blobToDataURI(r, (s) => this.imgData.set(s as string));
        }
      });
  };
  // 新增人：fgz
  // 新增时间：2026-12-03 20:40
  // 新增内容：补上退出登录：清理本地 token/用户信息并回到登录页（原来删了 token 也无法主动退出）。
  public logout = (): void => {
    remove('userInfo');
    this.permission.clear();
    this.auth.logout();
  };
}

/**
 * 登录表单字段（与 index.component 的 FormGroup 对应）
 */
export interface LoginForm {
  emailOrAccount?: string;
  password?: string;
  verificationCode?: string;
  verificationCodeKey?: string;
  rememberMe?: boolean;
}
