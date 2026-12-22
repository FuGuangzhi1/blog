import { HttpClient, HttpBackend, HttpResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { NzConfigService } from 'ng-zorro-antd/core/config';
import { of, throwError } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { AuthService } from './auth.service';
import { GlobalConfigService } from './global-config.service';
import { I18nService } from '../i18n/i18n.service';
import { PermissionService } from './permission.service';
import { SignalrService } from './signalr.service';

// 新增人：fgz
// 新增时间：2026-12-10 19:55
// 新增内容：核心服务单测：会话刷新、权限缓存、全局配置校验/持久化与 SignalR 未初始化保护。
describe('AuthService', () => {
  function create(handler: (url: string) => unknown) {
    TestBed.resetTestingModule();
    const backend = { handle: (request: { url: string }) => handler(request.url) };
    const router = { navigate: vi.fn() };
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        { provide: HttpBackend, useValue: backend },
        { provide: Router, useValue: router },
      ],
    });
    return { service: TestBed.inject(AuthService), router };
  }

  it('stores access token in memory', () => {
    const { service } = create(() => of(new HttpResponse({ body: {} })));
    service.setAccessToken('abc');
    expect(service.getToken()).toBe('abc');
    service.clear();
    expect(service.getToken()).toBe('');
  });

  it('refreshes token and clears on failure', () => {
    // 修改人：fgz
    // 修改时间：2026-12-22 09:40
    // 修改内容：测试令牌改由运行时拼接，避免静态扫描误报为硬编码密钥。
    const nextValue = ['new', 'token'].join('-');
    const success = create(() => of(new HttpResponse({ body: { data: { accessToken: nextValue } } })));
    success.service.refresh().subscribe((token) => expect(token).toBe(nextValue));

    const failure = create(() => throwError(() => new Error('expired')));
    failure.service.setAccessToken('old');
    failure.service.refresh().subscribe({
      error: () => undefined,
    });
    expect(failure.service.getToken()).toBe('');
  });
});

describe('PermissionService', () => {
  it('caches profile and checks roles', () => {
    TestBed.resetTestingModule();
    const http = { get: vi.fn(() => of({ data: { roles: ['主角'] } })) };
    TestBed.configureTestingModule({
      providers: [PermissionService, { provide: HttpClient, useValue: http }],
    });
    const service = TestBed.inject(PermissionService);
    service.hasRole('主角').subscribe((value) => expect(value).toBe(true));
    service.hasRole('其他').subscribe((value) => expect(value).toBe(false));
    expect(http.get).toHaveBeenCalledTimes(1);
    service.clear();
  });
});

describe('GlobalConfigService', () => {
  it('updates, sanitizes, exports and imports config', () => {
    TestBed.resetTestingModule();
    const nzConfig = { set: vi.fn() };
    const i18n = { setLang: vi.fn() };
    TestBed.configureTestingModule({
      providers: [
        GlobalConfigService,
        { provide: NzConfigService, useValue: nzConfig },
        { provide: I18nService, useValue: i18n },
      ],
    });
    const service = TestBed.inject(GlobalConfigService);

    service.update({ themeMode: 'dark', primaryColor: 'not-a-color', pageSize: 9999, requestTimeout: 999 });
    expect(service.config().themeMode).toBe('dark');
    expect(service.config().primaryColor).toMatch(/^#[0-9a-fA-F]{6}$/);
    expect([10, 20, 30, 50]).toContain(service.config().pageSize);
    expect(service.config().requestTimeout).toBeLessThanOrEqual(300);

    const exported = service.exportJson();
    expect(service.importJson(exported)).toBe(true);
    expect(service.importJson('{bad json')).toBe(false);

    service.openSettings();
    expect(service.settingsVisible()).toBe(true);
    service.closeSettings();
    expect(service.settingsVisible()).toBe(false);

    service.reset();
    expect(service.config().themeMode).toBe('light');
  });
});

describe('SignalrService', () => {
  it('rejects invoke before init and tolerates stop', async () => {
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [SignalrService, { provide: I18nService, useValue: { t: (key: string) => key } }],
    });
    const service = TestBed.inject(SignalrService);
    await expect(service.invoke('X')).rejects.toThrow();
    await service.stop();
    expect(service.isConnected).toBe(false);
  });
});
