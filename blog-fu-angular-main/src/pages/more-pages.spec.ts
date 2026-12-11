import { BreakpointObserver } from '@angular/cdk/layout';
import { HttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { FormBuilder, FormControl } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { DataLabComponent } from 'src/pages/subpage/dataLab/dataLab.component';
import { PermissionsComponent } from 'src/pages/subpage/permissions/permissions.component';
import { AnalyticsComponent } from 'src/pages/subpage/analytics/analytics.component';
import { VideoComponent } from 'src/pages/subpage/video/video.component';
import { IndexComponent } from 'src/pages/index/index.component';
import { LayoutComponent } from 'src/pages/layout/layout.component';
import { AnalyticsService } from 'src/shared/services/analytics.service';
import { CacheService } from 'src/shared/services/cache.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { GlobalService } from 'src/shared/services/global.service';
import { HomeService } from 'src/shared/services/home.service';
import { LoginService } from 'src/shared/services/login.service';
import { RegisterService } from 'src/shared/services/register.service';
import { VideoService } from 'src/shared/services/video.service';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 新增人：fgz
// 新增时间：2026-12-10 20:15
// 新增内容：权限、视频、分析、数据实验室、登录页与布局页的类级测试，覆盖主要交互方法。
function commonProviders() {
  return [
    { provide: NzMessageService, useValue: { success: vi.fn(), error: vi.fn(), warning: vi.fn() } },
    { provide: I18nService, useValue: { t: (key: string) => key, lang: () => 'zh', setLang: vi.fn() } },
    { provide: GlobalConfigService, useValue: { config: () => ({ pageSize: 10, sidebarCollapsed: false, themeMode: 'light' }), update: vi.fn(), setLang: vi.fn(), openSettings: vi.fn() } },
    FormBuilder,
  ];
}

function instantiate<T>(providers: unknown[], factory: () => T): T {
  TestBed.resetTestingModule();
  TestBed.configureTestingModule({ providers: providers as never[] });
  return TestBed.runInInjectionContext(factory);
}

describe('更多后台页面', () => {
  it('PermissionsComponent loads tree, edits and saves', () => {
    const http = {
      get: vi.fn((url: string) => {
        if (url.includes('getAllResources')) {
          return of({
            data: [{ id: 'res-1', resourceName: '文章', path: 'article', parentID: null, icon: 'file', sort: 1, level: 0 }],
          });
        }
        if (url.includes('role/queryAll')) {
          return of({ data: [{ id: 'role-1', roleName: '管理员' }] });
        }
        return of({ data: ['res-1'] });
      }),
      post: vi.fn(() => of({ data: true })),
      put: vi.fn(() => of({ data: true })),
      delete: vi.fn(() => of({ data: true })),
    };
    const component = instantiate(
      [{ provide: HttpClient, useValue: http }, ...commonProviders()],
      () => new PermissionsComponent()
    );

    component.ngOnInit();
    expect(component.resources.length).toBe(1);

    component.openAdd(null);
    component.form.resourceName = '';
    component.save();
    component.form.resourceName = '新资源';
    component.save();
    expect(http.post).toHaveBeenCalled();

    component.openEdit(component.resources[0]);
    component.save();
    expect(http.put).toHaveBeenCalled();

    component.remove(component.resources[0]);
    expect(http.delete).toHaveBeenCalled();

    component.selectedRoleId = 'role-1';
    component.saveRoleResources();
    expect(http.post).toHaveBeenCalledTimes(2);

    component.selectedRoleId = '';
    component.saveRoleResources();
    component.remove({ id: 'parent', resourceName: '父级', children: [{ id: 'child' }] } as never);
  });

  it('VideoComponent loads, filters and selects', () => {
    const videoService = {
      videos: [
        { id: 'v1', fileName: '猫.mp4', guidName: 'cat.mp4', url: '/cat.mp4' },
        { id: 'v2', fileName: '狗.mp4', guidName: 'dog.mp4', url: '/dog.mp4' },
      ],
      load: vi.fn(() => of([{ id: 'v1', fileName: '猫.mp4', guidName: 'cat.mp4', url: '/cat.mp4' }])),
    };
    const component = instantiate(
      [{ provide: HttpClient, useValue: { delete: vi.fn(() => of({ data: true })) } }, { provide: VideoService, useValue: videoService }, ...commonProviders()],
      () => new VideoComponent()
    );

    component.ngOnInit();
    expect(videoService.load).toHaveBeenCalled();
    component.keyword = '猫';
    expect(component.filteredVideos.length).toBe(1);
    component.keyword = '';
    expect(component.filteredVideos.length).toBe(2);
    component.play(component.filteredVideos[0]);
    expect(component.selected?.id).toBe('v1');
  });

  it('AnalyticsComponent loads overview and computes max', () => {
    const analyticsService = {
      getOverview: vi.fn(() => of({
        data: {
          generatedAt: '',
          kpis: { articles: 1, comments: 2, diaries: 3, users: 4, pictures: 5, totalHeat: 6, todayArticles: 1, todayComments: 1, weekComments: 2 },
          trend: [],
          topArticles: [],
          types: [{ name: '技术', value: 10 }, { name: '生活', value: 5 }],
        },
      })),
    };
    const component = instantiate(
      [{ provide: AnalyticsService, useValue: analyticsService }, ...commonProviders()],
      () => new AnalyticsComponent()
    );

    component.load(7);
    expect(component.loading).toBe(false);
    expect(component.maxTypeValue()).toBe(10);
    component.overview = null;
    expect(component.maxTypeValue()).toBe(1);
    component.onResize();
    component.ngOnDestroy();
  });

  it('DataLabComponent formats values and filters', () => {
    const component = instantiate(commonProviders(), () => new DataLabComponent());
    expect(component.valueLabel('unknown-value')).toBe('unknown-value');
    expect(component.maxBucket([{ name: 'a', count: 3 }, { name: 'b', count: 8 }])).toBe(8);
    expect(component.trackById(0, { id: 7 } as never)).toBe(7);
    component.keyword = 'x';
    component.applyFilters();
    expect(component.filtered.length).toBe(0);
    component.reset();
    expect(component.keyword).toBe('');
  });

  it('IndexComponent builds forms and delegates login/register', () => {
    const login = { submitForm: vi.fn(), getCode: vi.fn() };
    const register = { submitForm: vi.fn(), getCode: vi.fn() };
    const component = instantiate(
      [{ provide: LoginService, useValue: login }, { provide: RegisterService, useValue: register }, ...commonProviders()],
      () => new IndexComponent()
    );

    component.ngOnInit();
    expect(component.loginForm).toBeTruthy();
    expect(component.registerForm).toBeTruthy();

    component.switchLang('en');
    component.loginSubmitForm();
    expect(login.submitForm).not.toHaveBeenCalled();
    component.getImgCode();
    expect(login.getCode).toHaveBeenCalled();

    component.registerForm.controls['password'].setValue('a');
    const confirm = component.confirmValidator(new FormControl('a'));
    expect(confirm).toEqual({});
    expect(component.confirmValidator(new FormControl('b'))).toBeTruthy();
    expect(component.confirmValidator(new FormControl(''))).toEqual({ error: true, required: true });
  });

  it('LayoutComponent manages collapse, theme and tabs', () => {
    const homeService = {
      isCollapsed: false,
      tabs: [{ menuName: '首页', path: '/home/welcome', parentName: '首页' }],
      menuData: [],
      initData: vi.fn(),
      canCloseLeft: vi.fn(() => false),
      canCloseRight: vi.fn(() => false),
      canCloseOthers: vi.fn(() => false),
      canCloseAll: vi.fn(() => false),
      closeTab: vi.fn(),
      closeOthers: vi.fn(),
      closeLeft: vi.fn(),
      closeRight: vi.fn(),
      closeAll: vi.fn(),
    };
    const globalConfig = {
      config: () => ({ sidebarCollapsed: false, themeMode: 'light' }),
      update: vi.fn(),
      setLang: vi.fn(),
      openSettings: vi.fn(),
    };
    const component = instantiate(
      [
        { provide: HomeService, useValue: homeService },
        { provide: GlobalService, useValue: {} },
        { provide: CacheService, useValue: {} },
        { provide: LoginService, useValue: { logout: vi.fn() } },
        { provide: BreakpointObserver, useValue: { observe: () => of({ matches: false, breakpoints: {} }) } },
        { provide: I18nService, useValue: { t: (key: string) => key, lang: () => 'zh' } },
        { provide: GlobalConfigService, useValue: globalConfig },
      ],
      () => new LayoutComponent()
    );

    component.ngOnInit();
    expect(homeService.initData).toHaveBeenCalled();

    component.switchLang('de');
    expect(globalConfig.setLang).toHaveBeenCalledWith('de');
    component.onCollapsedChange(true);
    expect(homeService.isCollapsed).toBe(true);
    expect(globalConfig.update).toHaveBeenCalled();

    component.toggleTheme();
    expect(globalConfig.update).toHaveBeenCalledWith({ themeMode: 'dark' });
    component.openSettings();
    expect(globalConfig.openSettings).toHaveBeenCalled();

    component.closeMobileMenu();
    component.closeTabMenu();
    component.closeTabMenuByEsc();
  });
});
