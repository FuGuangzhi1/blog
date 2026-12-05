import { Component, HostListener, OnInit, effect, inject } from '@angular/core';
import { AnimationHomeRoute } from 'src/shared/uilts/animations';
import { GlobalService } from 'src/shared/services/global.service';
import { HomeService, Tab } from 'src/shared/services/home.service';
import { get } from 'src/shared/uilts/localStorage';
import { CacheService } from 'src/shared/services/cache.service';
import { LoginService } from 'src/shared/services/login.service';
import { I18nService, Lang } from 'src/shared/i18n/i18n.service';
import { GlobalConfigService } from 'src/shared/services/global-config.service';

@Component({
  standalone: false,
  selector: 'app-layout',
  templateUrl: './layout.component.html',
  styleUrls: ['./layout.component.scss'],
  animations: [AnimationHomeRoute],
})
export class LayoutComponent implements OnInit {
  protected homeService = inject(HomeService);
  protected globalService = inject(GlobalService);
  protected cacheService = inject(CacheService);
  protected loginService = inject(LoginService);
  protected i18n = inject(I18nService);
  protected globalConfig = inject(GlobalConfigService);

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
    this.onCollapsedChange(!this.homeService.isCollapsed);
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
    const tabMenu = get('tabMenu');
    if (tabMenu) {
      const { url } = this.homeService.router;
      this.homeService.tabs = JSON.parse(tabMenu);
      const { menuName, parentName } =
        this.homeService.tabs.find(
          (x) => x.path === url.replace('/home/', '')
        ) || {};
      this.homeService.navigationStairName = parentName ?? '';
      this.homeService.navigationFoxbaseName = menuName ?? '';
    }
  }
}
