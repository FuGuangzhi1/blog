import { HttpContext, HttpErrorResponse, HttpEvent, HttpHandler, HttpRequest, HttpResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { Interceptor } from './baseService';
import { IS_ERROR, IS_ERROR_SILENT, IS_LOADING, IS_MESSAGE, IS_RETRY } from './httpContextToken';

// 新增人：fgz
// 新增时间：2026-12-10 19:48
// 新增内容：HTTP 拦截器单测：URL/鉴权头、401 刷新重试、统一错误提示、全局 loading 计数。
function createInterceptor() {
  const router = { navigate: vi.fn() };
  const message = { success: vi.fn(), error: vi.fn() };
  const globalService = { beginLoading: vi.fn(), endLoading: vi.fn() };
  const globalConfig = { config: () => ({ requestTimeout: 60 }) };
  const auth = {
    getToken: vi.fn(() => 'token-1'),
    refresh: vi.fn(() => of('token-2')),
  };
  const i18n = { lang: () => 'zh' as const };
  const interceptor = new Interceptor(
    router as never,
    message as never,
    globalService as never,
    globalConfig as never,
    auth as never,
    i18n as never
  );
  return { interceptor, router, message, globalService, auth };
}

function handlerReturning(event: HttpEvent<unknown>): HttpHandler {
  return { handle: () => of(event) };
}

describe('Interceptor', () => {
  it('adds base url, credentials, token and language headers', () => {
    const { interceptor } = createInterceptor();
    let captured: HttpRequest<unknown> | null = null;
    const handler: HttpHandler = {
      handle: (request) => {
        captured = request;
        return of(new HttpResponse({ body: { message: 'ok' } }));
      },
    };

    interceptor.intercept(new HttpRequest('GET', 'article/list'), handler).subscribe();

    expect(captured).not.toBeNull();
    expect(captured!.urlWithParams).toContain('article/list');
    expect(captured!.withCredentials).toBe(true);
    expect(captured!.headers.get('AccessToken')).toBe('token-1');
    expect(captured!.headers.get('language')).toBe('zh-CN');
  });

  it('refreshes token once on 401 and retries', () => {
    const { interceptor, auth } = createInterceptor();
    let calls = 0;
    const handler: HttpHandler = {
      handle: (request) => {
        calls += 1;
        if (calls === 1) {
          return throwError(() => new HttpErrorResponse({ status: 401 }));
        }
        expect(request.headers.get('AccessToken')).toBe('token-2');
        return of(new HttpResponse({ body: { message: 'retried' } }));
      },
    };
    const context = new HttpContext().set(IS_RETRY, false);

    interceptor.intercept(new HttpRequest('GET', 'article/list', { context }), handler).subscribe();

    expect(auth.refresh).toHaveBeenCalledTimes(1);
    expect(calls).toBe(2);
  });

  it('does not refresh for account endpoints', () => {
    const { interceptor, auth } = createInterceptor();
    const handler: HttpHandler = {
      handle: () => throwError(() => new HttpErrorResponse({ status: 401 })),
    };
    const context = new HttpContext().set(IS_ERROR, true);

    interceptor.intercept(new HttpRequest('POST', 'account/login', { context }), handler).subscribe({
      error: () => undefined,
    });

    expect(auth.refresh).not.toHaveBeenCalled();
  });

  it('shows unified error toast and skips it when silent', () => {
    const { interceptor, message } = createInterceptor();
    const failing: HttpHandler = {
      handle: () => throwError(() => new HttpErrorResponse({ status: 500, error: { message: 'boom' } })),
    };

    interceptor.intercept(
      new HttpRequest('GET', 'x', { context: new HttpContext().set(IS_ERROR, true) }),
      failing
    ).subscribe({ error: () => undefined });
    expect(message.error).toHaveBeenCalledWith('boom');

    message.error.mockClear();
    interceptor.intercept(
      new HttpRequest('GET', 'x', {
        context: new HttpContext().set(IS_ERROR, true).set(IS_ERROR_SILENT, true),
      }),
      failing
    ).subscribe({ error: () => undefined });
    expect(message.error).not.toHaveBeenCalled();
  });

  it('counts global loading begin/end', () => {
    const { interceptor, globalService } = createInterceptor();
    const handler = handlerReturning(new HttpResponse({ body: {} }));
    const context = new HttpContext().set(IS_LOADING, true);

    interceptor.intercept(new HttpRequest('GET', 'x', { context }), handler).subscribe({
      complete: () => undefined,
    });

    expect(globalService.beginLoading).toHaveBeenCalledTimes(1);
    expect(globalService.endLoading).toHaveBeenCalledTimes(1);
  });

  it('shows success message from response body', () => {
    const { interceptor, message } = createInterceptor();
    const handler = handlerReturning(new HttpResponse({ body: { message: '保存成功' } }));
    const context = new HttpContext().set(IS_MESSAGE, true);

    interceptor.intercept(new HttpRequest('GET', 'x', { context }), handler).subscribe();

    expect(message.success).toHaveBeenCalledWith('保存成功');
  });
});
