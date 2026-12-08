import { Injectable } from '@angular/core';
import {
  HttpInterceptor,
  HttpHandler,
  HttpRequest,
  HttpEvent,
  HttpErrorResponse,
  HttpEventType,
} from '@angular/common/http';
import {
  Observable,
  timeout,
  // debounceTime,
  tap,
  finalize,
  ObservableInput,
  TimeoutError,
  timer,
  catchError,
  throwError,
  switchMap,
} from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Router } from '@angular/router';
import { ResponseResult } from './entities';
import { IS_ERROR, IS_ERROR_SILENT, IS_LOADING, IS_MESSAGE, IS_RETRY } from './httpContextToken';
import { GlobalService } from '../services/global.service';
import { GlobalConfigService } from '../services/global-config.service';
import { AuthService } from '../services/auth.service';
import { environment } from 'src/environments/environment';
import { I18nService } from '../i18n/i18n.service';

@Injectable()
export class Interceptor implements HttpInterceptor {
  constructor(
    private router: Router,
    private message: NzMessageService,
    private globalService: GlobalService,
    private globalConfig: GlobalConfigService,
    private auth: AuthService,
    private i18n: I18nService
  ) {}
  // 修改人：fgz
  // 修改时间：2026-12-05 17:52
  // 修改内容：拦截器泛型由 any 改为 unknown，响应体在读取 message 时显式断言为 ResponseResult。
  intercept = (
    request: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> => {
    request = request.clone({
      url: environment.baseURL + request.url,
      // 修改人：fgz 修改时间：2026-12-04 20:00
      // 修改内容：访问令牌只从内存读取，刷新令牌由 HttpOnly Cookie 自动携带，不再写 localStorage。
      withCredentials: true,
      setHeaders: {
        AccessToken: this.auth.getToken(),
        language: this.i18n.lang() === 'zh' ? 'zh-CN' : this.i18n.lang() === 'de' ? 'de-DE' : this.i18n.lang() === 'ja' ? 'ja-JP' : 'en',
      },
    });
    let requestResult: Observable<HttpEvent<unknown>> = next.handle(request).pipe(
      // 修改人：fgz 修改时间：2026-12-04 14:38 修改内容：请求超时时间改为全局配置项，默认仍为 60 秒。
      timeout((this.globalConfig.config().requestTimeout || 60) * 1000), //超时时间
    );

    const isAuthEndpoint = request.url.includes('account/login')
      || request.url.includes('account/refreshToken')
      || request.url.includes('account/logout');
    if (!isAuthEndpoint) {
      // 修改人：fgz 修改时间：2026-12-04 20:02
      // 修改内容：访问令牌过期时先调用刷新接口续期并重试一次，失败再交给统一错误处理。
      requestResult = requestResult.pipe(
        catchError((error: HttpErrorResponse) => {
          if (error.status === 401 && !request.context.get(IS_RETRY)) {
            return this.auth.refresh().pipe(
              switchMap((token) => next.handle(request.clone({
                setHeaders: { AccessToken: token },
                context: request.context.set(IS_RETRY, true),
              })))
            );
          }
          return throwError(() => error);
        })
      );
    }
    if (request.context.get(IS_ERROR) === true) {
      //是否统一错误处理
      requestResult = requestResult.pipe(
        // 修改人：fgz
        // 修改时间：2026-12-08 10:30
        // 修改内容：把请求上下文传给错误处理，页面可用 isErrorSilent 关闭统一 toast。
        catchError((errorInfo: HttpErrorResponse) => this.error(errorInfo, request))
      );
    }
    if (request.context.get(IS_LOADING) === true) {
      //是否加载中
      requestResult = requestResult.pipe(
        tap(this.loading),
        finalize(this.finaliy) //最后肯定会走的一个函数
      );
    }
    if (request.context.get(IS_MESSAGE) === true) {
      //是否成功提示
      requestResult = requestResult.pipe(tap(this.response)); //响应拦截
    }
    return requestResult;
  };
  loading = (): void => {
    this.globalService.isLoading = true;
  };
  //响应处理
  response = (result: HttpEvent<unknown>): void => {
    if (result.type == HttpEventType.Response) {
      if (result.body) {
        const body = result.body as ResponseResult<unknown>;
        const message: string | null = body.message;
        if (message) {
          this.message.success(message);
        }
      }
    }
  };
  // 修改人：fgz 修改时间：2026-12-08 13:30 修改内容：统一错误提示接入 i18n，跟随界面语言。
  //错误处理
  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：统一错误契约：每次失败只提示一次，并抛出带 message 的 Error（原来抛字符串，
  //           页面按 Error 读取 error.message 只能得到 undefined）；页面自行展示错误时
  //           可用 isErrorSilent 跳过这里的 toast，但仍会收到 Error。
  error = (
    errorInfo: HttpErrorResponse,
    request: HttpRequest<unknown>
  ): ObservableInput<never> => {
    console.error(errorInfo);
    let result: ResponseResult<unknown> | null = null;
    let errorMessage = errorInfo?.message ?? this.i18n.t('error.requestFailed');
    const silent = request.context.get(IS_ERROR_SILENT) === true;
    const notify = (text: string): void => {
      if (!silent) {
        this.message.error(text);
      }
    };
    // 处理下载文件错误
    if (errorInfo?.error && errorInfo?.error instanceof Blob) {
      const reader = new FileReader();
      reader.onload = () => {
        if (errorInfo?.error.size > 0) {
          result = JSON.parse(reader.result as string) as ResponseResult<unknown>;
          notify(result?.message ?? errorInfo?.message);
        } else {
          notify(errorInfo?.message);
        }
      };
      reader.readAsText(errorInfo?.error);
    } else if (errorInfo instanceof TimeoutError) {
      errorMessage = this.i18n.t('error.timeout');
      notify(errorMessage);
    } else if (errorInfo.status === 0) {
      errorMessage = this.i18n.t('error.network');
      notify(errorMessage);
    } else if (errorInfo.status === 404) {
      errorMessage = this.i18n.t('error.backendApi');
      notify(errorMessage);
    } else {
      // 修改人：fgz
      // 修改时间：2026-12-03 20:22
      // 修改内容：原来 401 只在“错误体带 message”时才跳登录，且不清 token，用户可以绕回后台；
      //           改为无条件清理本地会话并跳转。
      if (errorInfo.status === 401) {
        this.auth.clear();
        ['token', 'refreshToken', 'userInfo'].forEach((key) =>
          window.localStorage.removeItem(key)
        );
        // 401 表示会话失效，即使页面自行处理错误也要提示
        this.message.error(this.i18n.t('error.sessionExpired'));
        timer(0).subscribe(() => this.router.navigate(['/index']));
        // 修改人：fgz
        // 修改时间：2026-12-04 17:45
        // 修改内容：抛 Error 而不是字符串，订阅方的错误回调可以统一按 Error 处理。
        throw new Error(this.i18n.t('error.relogin'));
      }

      result = errorInfo.error as ResponseResult<unknown> | null;
      errorMessage = result?.message ?? errorInfo?.message ?? this.i18n.t('error.requestFailed');
      notify(errorMessage);
    }
    throw new Error(errorMessage);
  };
  //最后执行的函数
  finaliy = (): void => {
    this.globalService.isLoading = false;
  };
}
