import { Component, DestroyRef, HostListener, OnInit, effect, inject, signal } from '@angular/core';
import { BreakpointObserver } from '@angular/cdk/layout';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AnimationHomeRoute } from 'src/shared/utils/animations';
import { GlobalService } from 'src/shared/services/global.service';
import { HomeService, Tab } from 'src/shared/services/home.service';
import { get, safeJsonParse } from 'src/shared/utils/localStorage';
import { CacheService } from 'src/shared/services/cache.service';
import { LoginService } from 'src/shared/services/login.service';
import { I18nService, Lang } from 'src/shared/i18n/i18n.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';
import { NzLayoutComponent, NzSiderComponent, NzHeaderComponent, NzContentComponent, NzFooterComponent } from 'ng-zorro-antd/layout';
import { NgIf, NgFor, NgTemplateOutlet } from '@angular/common';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { NzMenuDirective, NzSubMenuComponent, NzMenuItemComponent } from 'ng-zorro-antd/menu';
import { ɵNzTransitionPatchDirective } from 'ng-zorro-antd/core/transition-patch';
import { RouterLinkActive, RouterLink, RouterOutlet } from '@angular/router';
import { NzDrawerComponent, NzDrawerContentDirective } from 'ng-zorro-antd/drawer';
import { NzIconDirective } from 'ng-zorro-antd/icon';
import { NzSpaceCompactItemDirective } from 'ng-zorro-antd/space';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzAvatarComponent } from 'ng-zorro-antd/avatar';
import { NzBreadCrumbComponent, NzBreadCrumbItemComponent } from 'ng-zorro-antd/breadcrumb';
import { NzTabsComponent, NzTabComponent, NzTabLinkTemplateDirective, NzTabLinkDirective } from 'ng-zorro-antd/tabs';
import { GlobalConfigComponent } from '../../shared/components/global-config/global-config.component';
import { AiAssistantComponent } from '../../shared/components/ai-assistant/ai-assistant.component';
import { LoadingComponent } from '../components/loading/loading.component';
import { TranslatePipe } from '../../shared/i18n/translate.pipe';

@Component({
    selector: 'app-layout',
    templateUrl: './layout.component.html',
    styleUrls: ['./layout.component.scss'],
    animations: [AnimationHomeRoute],
    imports: [
        NzLayoutComponent,
        NgIf,
        NzSpinComponent,
        NzMenuDirective,
        NgFor,
        ɵNzTransitionPatchDirective,
        NzSubMenuComponent,
        NzMenuItemComponent,
        RouterLinkActive,
        RouterLink,
        NzSiderComponent,
        NgTemplateOutlet,
        NzDrawerComponent,
        NzDrawerContentDirective,
        NzHeaderComponent,
        NzIconDirective,
        NzSpaceCompactItemDirective,
        NzButtonComponent,
        NzAvatarComponent,
        NzContentComponent,
        NzBreadCrumbComponent,
        NzBreadCrumbItemComponent,
        NzTabsComponent,
        NzTabComponent,
        NzTabLinkTemplateDirective,
        NzTabLinkDirective,
        RouterOutlet,
        NzFooterComponent,
        GlobalConfigComponent,
        AiAssistantComponent,
        LoadingComponent,
        TranslatePipe,
    ],
})
export class LayoutComponent implements OnInit {
  protected homeService = inject(HomeService);
  protected globalService = inject(GlobalService);
  protected cacheService = inject(CacheService);
  protected loginService = inject(LoginService);
  protected i18n = inject(I18nService);
  protected globalConfig = inject(GlobalConfigService);

  // 新增人：fgz
  // 新增时间：2026-12-05 15:58
  // 新增内容：后台窄屏适配。移动端不再使用固定 236px 侧栏，改为可开合的抽屉菜单，
  //           且移动端开合状态不写入全局 sidebarCollapsed 偏好。
  private readonly breakpointObserver = inject(BreakpointObserver);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly isMobile = signal(false);
  protected readonly mobileMenuOpen = signal(false);

  // 新增人：fgz 新增时间：2026-12-05 09:10
  // 新增内容：Tab 右键菜单状态与批量关闭入口。
  protected tabMenuVisible = false;
  protected tabMenuX = 0;
  protected tabMenuY = 0;
  protected tabMenuTab: Tab | null = null;
  protected tabMenuCanLeft = false;
  protected tabMenuCanRight = false;
  protected tabMenuCanOthers = false;
  protected tabMenuCanAll = false;

  // 新增人：fgz
  // 新增时间：2026-12-04 15:25
  // 新增内容：全局配置里切换“侧栏默认折叠”时，实时同步给布局的折叠状态。
  private readonly syncCollapsedEffect = effect(() => {
    this.homeService.isCollapsed = this.globalConfig.config().sidebarCollapsed;
  });

  // 新增人：fgz
  // 新增时间：2026-12-04 14:28
  // 新增内容：语言切换改为写入全局配置，由 GlobalConfigService 统一应用到 i18n 与本地存储。
  public switchLang(lang: Lang): void {
    this.globalConfig.setLang(lang);
  }

  /**
   * 侧栏折叠状态同步到全局配置
   */
  public onCollapsedChange(collapsed: boolean): void {
    this.homeService.isCollapsed = collapsed;
    this.globalConfig.update({ sidebarCollapsed: collapsed });
  }

  /**
   * 顶栏折叠按钮
   */
  public toggleCollapse(): void {
    // 修改人：fgz
    // 修改时间：2026-12-05 15:58
    // 修改内容：移动端点击顶栏菜单按钮改为开合抽屉，桌面端仍切换侧栏折叠。
    if (this.isMobile()) {
      this.mobileMenuOpen.update((open) => !open);
      return;
    }
    this.onCollapsedChange(!this.homeService.isCollapsed);
  }

  /**
   * 关闭移动端抽屉菜单
   */
  public closeMobileMenu(): void {
    this.mobileMenuOpen.set(false);
  }

  /**
   * 顶栏快速切换亮色/暗色
   */
  public toggleTheme(): void {
    const mode = this.globalConfig.config().themeMode;
    this.globalConfig.update({ themeMode: mode === 'dark' ? 'light' : 'dark' });
  }

  /**
   * 打开全局配置面板
   */
  public openSettings(): void {
    this.globalConfig.openSettings();
  }

  // 新增人：fgz
  // 新增时间：2026-12-05 09:10
  // 新增内容：Tab 右键菜单与批量关闭。菜单使用 fixed 定位，自动收进视口内。
  public openTabMenu(event: MouseEvent, tab: Tab): void {
    event.preventDefault();
    event.stopPropagation();
    const width = 188;
    const height = 238;
    this.tabMenuX = Math.max(8, Math.min(event.clientX, window.innerWidth - width - 8));
    this.tabMenuY = Math.max(8, Math.min(event.clientY, window.innerHeight - height - 8));
    this.tabMenuTab = tab;
    this.tabMenuCanLeft = this.homeService.canCloseLeft(tab);
    this.tabMenuCanRight = this.homeService.canCloseRight(tab);
    this.tabMenuCanOthers = this.homeService.canCloseOthers(tab);
    this.tabMenuCanAll = this.homeService.canCloseAll();
    this.tabMenuVisible = true;
  }

  public runTabAction(action: 'current' | 'others' | 'left' | 'right' | 'all'): void {
    const tab = this.tabMenuTab;
    this.tabMenuVisible = false;
    if (!tab && action !== 'all') {
      return;
    }
    switch (action) {
      case 'current':
        if (tab) this.homeService.closeTabByTab(tab);
        break;
      case 'others':
        if (tab) this.homeService.closeOthers(tab);
        break;
      case 'left':
        if (tab) this.homeService.closeLeft(tab);
        break;
      case 'right':
        if (tab) this.homeService.closeRight(tab);
        break;
      case 'all':
        this.homeService.closeAll();
        break;
    }
  }

  public onTabAuxClick(event: MouseEvent, tab: Tab): void {
    if (event.button === 1) {
      event.preventDefault();
      this.homeService.closeTabByTab(tab);
    }
  }

  @HostListener('document:click')
  public closeTabMenu(): void {
    this.tabMenuVisible = false;
  }

  @HostListener('document:keydown.escape')
  public closeTabMenuByEsc(): void {
    this.tabMenuVisible = false;
  }

  public menuLabel(path: string | undefined, name: string): string {
    const clean = (path ?? '')
      .replace('/home/', '')
      .replace(/^\//, '')
      .replace(/\/$/, '');
    if (!clean) {
      return this.nameLabel(name);
    }
    return this.i18n.t(`menu.${clean}`, '') || name;
  }

  public nameLabel(name: string): string {
    const keyMap: Record<string, string> = {
      首页: 'menu.welcome',
      个人管理: 'menu.personal',
      系统管理: 'menu.system',
      珍藏: 'menu.collection',
      实时技术: 'menu.realtime',
    };
    const key = keyMap[name];
    return key ? this.i18n.t(key, name) : name;
  }

  // 新增人：fgz
  // 新增时间：2026-12-03 20:42
  // 新增内容：顶栏退出登录入口。
  public logout(): void {
    this.loginService.logout();
  }

  ngOnInit() {
    this.homeService.initData();
    this.homeService.isCollapsed = this.globalConfig.config().sidebarCollapsed;

    // 新增人：fgz
    // 新增时间：2026-12-05 15:58
    // 新增内容：监听窄屏断点，切换移动端抽屉布局；恢复桌面宽度时自动关闭抽屉。
    this.breakpointObserver
      .observe('(max-width: 991.98px)')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => {
        this.isMobile.set(result.matches);
        if (!result.matches) {
          this.mobileMenuOpen.set(false);
        }
      });

    // 修改人：fgz
    // 修改时间：2026-12-05 15:58
    // 修改内容：tabMenu 直接 JSON.parse 在 localStorage 损坏时会中断布局初始化；
    //           改用 safeJsonParse 并校验数组结构，异常数据回退默认页签。
    const tabMenu = safeJsonParse<Tab[]>(get('tabMenu'), (value): value is Tab[] =>
      Array.isArray(value)
      && value.every((item) => typeof item === 'object'
        && item !== null
        && typeof (item as Tab).path === 'string'
        && typeof (item as Tab).menuName === 'string')
    );
    if (tabMenu) {
      const { url } = this.homeService.router;
      this.homeService.tabs = tabMenu;
      const { menuName, parentName } =
        this.homeService.tabs.find(
          (x) => x.path === url.replace('/home/', '')
        ) || {};
      this.homeService.navigationStairName = parentName ?? '';
      this.homeService.navigationFoxbaseName = menuName ?? '';
    } else if (get('tabMenu')) {
      console.warn('tabMenu 数据已损坏，已忽略本地页签缓存');
    }
  }
}
