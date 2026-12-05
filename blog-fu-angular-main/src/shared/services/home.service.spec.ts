import '@angular/compiler';
import { describe, expect, it, vi } from 'vitest';
import type { HttpClient } from '@angular/common/http';
import type { ChildrenOutletContexts, Router } from '@angular/router';
import { EMPTY } from 'rxjs';
import { HomeService, Tab } from './home.service';

// 修改人：fgz 修改时间：2026-12-05 10:44
// 修改内容：纯逻辑测试不启动 Angular 测试环境，mock 掉 router 的运行时依赖。
vi.mock('@angular/router', () => ({
  Router: class {},
  ChildrenOutletContexts: class {},
  NavigationEnd: class {},
}));

// 新增人：fgz
// 新增时间：2026-12-05 10:40
// 新增内容：Tab 批量关闭逻辑单测，覆盖关闭其他/左侧/右侧/全部与关闭非当前页签。
function createService(routerUrl = '/home/welcome'): { service: HomeService; navigate: ReturnType<typeof vi.fn> } {
  const navigate = vi.fn().mockResolvedValue(true);
  const router = {
    url: routerUrl,
    events: EMPTY,
    navigate,
  } as unknown as Router;
  const service = new HomeService({} as HttpClient, router, {} as ChildrenOutletContexts);
  service.tabs = [
    { menuName: '首页', path: '/home/welcome', parentName: '首页' },
    { menuName: '文章管理', path: 'article', parentName: '个人管理' },
    { menuName: '评论管理', path: 'comment', parentName: '个人管理' },
  ];
  return { service, navigate };
}

function names(service: HomeService): string[] {
  return service.tabs.map((tab: Tab) => tab.menuName);
}

describe('HomeService tabs', () => {
  it('关闭其他时保留首页和当前页签', () => {
    const { service } = createService('/home/comment');
    service.closeOthers(service.tabs[2]);
    expect(names(service)).toEqual(['首页', '评论管理']);
  });

  it('关闭左侧时保留首页与当前页签', () => {
    const { service } = createService('/home/comment');
    service.closeLeft(service.tabs[2]);
    expect(names(service)).toEqual(['首页', '评论管理']);
  });

  it('关闭右侧时保留当前页签及其左侧', () => {
    const { service } = createService('/home/article');
    service.closeRight(service.tabs[1]);
    expect(names(service)).toEqual(['首页', '文章管理']);
  });

  it('关闭全部只保留首页', () => {
    const { service } = createService('/home/comment');
    service.closeAll();
    expect(names(service)).toEqual(['首页']);
  });

  it('关闭非当前页签不触发跳转', () => {
    const { service, navigate } = createService('/home/article');
    service.closeTab(2);
    expect(names(service)).toEqual(['首页', '文章管理']);
    expect(navigate).not.toHaveBeenCalled();
  });

  it('关闭当前页签后跳转到相邻页签', () => {
    const { service, navigate } = createService('/home/article');
    service.closeTab(1);
    expect(names(service)).toEqual(['首页', '评论管理']);
    expect(navigate).toHaveBeenCalledWith(['/home/comment']);
  });
});
