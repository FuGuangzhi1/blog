import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ChildrenOutletContexts, Router } from '@angular/router';
import { filter } from 'rxjs';
import { ResponseResult, STRING_EMPTY } from '../uilts/entities';
import { set } from '../uilts/localStorage';
import { isError } from '../uilts/httpContextToken';

// 修改人：fgz
// 修改时间：2026-12-04 15:40
// 修改内容：主题设置已迁移到 GlobalConfigService，移除旧主题抽屉相关的 visible/color/cut。
// 修改人：fgz
// 修改时间：2026-12-05 09:10
// 修改内容：Tab 支持批量关闭（关闭其他/左侧/右侧/全部）、中键关闭、关闭后持久化，
//           并修复关闭非当前 Tab 时错误跳转的问题。
@Injectable({
  providedIn: 'root',
})
export class HomeService {
  public isCollapsed: boolean = false;
  public logo: string = ' 博客后台管理';
  public navigationStairName: string = '首页';
  public navigationFoxbaseName: string = STRING_EMPTY;
  public menuData: Array<Menu> = [];
  public tabs: Array<Tab> = [
    { menuName: '首页', path: '/home/welcome', parentName: '首页' },
  ];
  private readonly homeTab: Tab = {
    menuName: '首页',
    path: '/home/welcome',
    parentName: '首页',
  };

  public constructor(
    private http: HttpClient,
    public router: Router,
    private contexts: ChildrenOutletContexts
  ) {
    // 新增人：fgz 新增时间：2026-12-05 09:30
    // 新增内容：直接打开 URL（刷新/收藏）时也同步生成 Tab，避免只显示首页一个页签。
    this.router.events
      .pipe(filter((event) => typeof (event as { urlAfterRedirects?: string }).urlAfterRedirects === 'string'))
      .subscribe(() => this.syncCurrentRoute());
  }

  public initData = (): void => {
    this.http.get<ResponseResult<Menu[]>>('Home/FindMenuDataById', { ...isError }).subscribe({
      next: (value) => {
        this.menuData = value.data ?? [];
        this.syncCurrentRoute();
      },
    });
  };

  /**
   * 根据当前 URL 同步面包屑与页签（刷新、收藏、直接输入 URL 也能正确显示）
   */
  public syncCurrentRoute(): void {
    const current = this.router.url.split('?')[0].replace(/\/$/, '');
    if (current === '/home/welcome' || current === '/home') {
      this.navigationStairName = '首页';
      this.navigationFoxbaseName = STRING_EMPTY;
      return;
    }
    if (!current.startsWith('/home/')) {
      return;
    }
    const path = current.replace(/^\/home\//, '');
    const children = this.menuData.flatMap((menu) => menu.children ?? []);
    const item = children.find((menu) => menu.path === path);
    if (!item) {
      return;
    }
    const parent = this.menuData.find((menu) => menu.menuId === item.parentId);
    this.navigationStairName = parent?.menuName ?? STRING_EMPTY;
    this.navigationFoxbaseName = item.menuName;
    if (this.tabs.some((tab) => tab.menuName === item.menuName)) {
      return;
    }
    this.tabs.push({
      menuName: item.menuName,
      path: item.path,
      parentName: parent?.menuName,
    });
    this.persist();
  }

  /**
   * 关闭指定 Tab；支持 nzClose 事件对象或索引
   */
  // 修改人：fgz 修改时间：2026-12-05 17:51
  // 修改内容：nzClose 事件对象类型显式声明为 { index }，去掉 any。
  public closeTab = (data: number | { index?: number }): void => {
    const index = typeof data === 'number' ? data : Number(data?.index);
    if (!Number.isInteger(index) || index < 0 || index >= this.tabs.length) {
      return;
    }
    const closing = this.tabs[index];
    if (!closing || this.isHome(closing) || this.tabs.length <= 1) {
      return;
    }

    const wasActive = this.isActive(closing);
    this.tabs = this.tabs.filter((_, i) => i !== index);
    this.persist();
    if (wasActive) {
      const fallback = this.tabs[Math.min(index, this.tabs.length - 1)];
      if (fallback) {
        this.activate(fallback);
      }
    }
  };

  /**
   * 按 Tab 对象关闭（中键点击用）
   */
  public closeTabByTab = (tab: Tab): void => {
    const index = this.tabs.findIndex((x) => x.menuName === tab.menuName);
    this.closeTab(index);
  };

  /**
   * 关闭其他 Tab，保留首页与当前 Tab
   */
  public closeOthers = (tab: Tab): void => {
    const next = this.isHome(tab) ? [this.homeTab] : [this.homeTab, tab];
    this.replaceTabs(next, tab);
  };

  /**
   * 关闭当前 Tab 左侧的 Tab（保留首页与当前 Tab）
   */
  public closeLeft = (tab: Tab): void => {
    const index = this.tabs.findIndex((x) => x.menuName === tab.menuName);
    if (index <= 0) {
      return;
    }
    const right = this.tabs.slice(index);
    const next = right.some((x) => this.isHome(x)) ? right : [this.homeTab, ...right];
    this.replaceTabs(next, tab);
  };

  /**
   * 关闭当前 Tab 右侧的 Tab（保留首页与当前 Tab）
   */
  public closeRight = (tab: Tab): void => {
    const index = this.tabs.findIndex((x) => x.menuName === tab.menuName);
    if (index < 0 || index >= this.tabs.length - 1) {
      return;
    }
    const left = this.tabs.slice(0, index + 1);
    const next = left.some((x) => this.isHome(x)) ? left : [this.homeTab, ...left];
    this.replaceTabs(next, tab);
  };

  /**
   * 关闭全部 Tab，只保留首页
   */
  public closeAll = (): void => {
    this.replaceTabs([this.homeTab], this.homeTab);
  };

  public canCloseLeft = (tab: Tab): boolean => {
    const index = this.tabs.findIndex((x) => x.menuName === tab.menuName);
    return index > 0 && this.tabs.slice(0, index).some((x) => !this.isHome(x));
  };

  public canCloseRight = (tab: Tab): boolean => {
    const index = this.tabs.findIndex((x) => x.menuName === tab.menuName);
    return index >= 0 && index < this.tabs.length - 1;
  };

  public canCloseOthers = (tab: Tab): boolean =>
    this.tabs.length > 1 && !(this.tabs.length === 1 && this.isHome(tab));

  public canCloseAll = (): boolean => this.tabs.length > 1;

  public toWelcome(): void {
    this.navigationStairName = '首页';
    this.navigationFoxbaseName = STRING_EMPTY;
    void this.router.navigate(['/home/welcome']);
    if (this.tabs.some((x) => this.isHome(x))) {
      return;
    }
    this.tabs = [this.homeTab, ...this.tabs];
    this.persist();
  }

  public getRouteAnimationData() {
    return this.contexts.getContext('primary')?.route?.snapshot?.data?.[
      'animation'
    ];
  }

  /**
   * 左侧菜单二级点击事件
   */
  public foxbase(menuData: Menu): void {
    this.navigationFoxbaseName = menuData.menuName;
    if (this.tabs.some((x) => x.menuName === menuData.menuName)) {
      return;
    }
    const { menuName } =
      this.menuData.find(({ menuId }) => menuId === menuData.parentId) || {};
    this.tabs.push({
      menuName: menuData.menuName,
      path: menuData.path,
      parentName: menuName,
    });
    this.navigationStairName = menuName ?? '';
    this.persist();
  }

  /**
   * Tab 点击事件
   */
  public navigationTip = (tab: Tab): void => {
    this.navigationStairName = tab.parentName ?? STRING_EMPTY;
    if (this.isHome(tab)) {
      this.navigationFoxbaseName = STRING_EMPTY;
    } else {
      this.navigationFoxbaseName = tab.menuName;
    }
  };

  private replaceTabs(next: Tab[], active?: Tab): void {
    const unique = next.filter(
      (tab, index) => !!tab && next.findIndex((x) => x.menuName === tab.menuName) === index
    );
    this.tabs = unique.length > 0 ? unique : [this.homeTab];
    this.persist();
    if (active) {
      this.activate(active);
    }
  }

  private activate(tab: Tab): void {
    this.navigationTip(tab);
    void this.router.navigate(this.routeFor(tab));
  }

  private routeFor(tab: Tab): string[] {
    return this.isHome(tab)
      ? ['/home/welcome']
      : [`/home/${tab.path.replace(/^\/home\//, '').replace(/^\//, '')}`];
  }

  private isActive(tab: Tab): boolean {
    const current = this.router.url.split('?')[0].replace(/\/$/, '');
    const target = this.isHome(tab)
      ? '/home/welcome'
      : `/home/${tab.path.replace(/^\/home\//, '').replace(/^\//, '')}`;
    return current === target;
  }

  private isHome(tab: Tab): boolean {
    return tab.menuName === '首页' || tab.path === '/home/welcome';
  }

  private persist(): void {
    set('tabMenu', JSON.stringify(this.tabs));
  }
}

export interface Menu {
  level: number | null;
  menuName: string;
  icon: string;
  path: string;
  parentId: string | null;
  menuId: string | null;
  children?: Array<Menu>;
}

export interface Tab {
  menuName: string;
  path: string;
  parentName?: string;
}
