import { Component, OnInit, inject } from '@angular/core';
import { AnimationHomeRoute } from 'src/shared/uilts/animations';
import { GlobalService } from 'src/shared/services/global.service';
import { HomeService } from 'src/shared/services/home.service';
import { get } from 'src/shared/uilts/localStorage';
import { CacheService } from 'src/shared/services/cache.service';
import { LoginService } from 'src/shared/services/login.service';

@Component({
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

  // 新增人：fgz
  // 新增时间：2026-12-03 20:42
  // 新增内容：顶栏退出登录入口。
  public logout(): void {
    this.loginService.logout();
  }

  ngOnInit() {
    this.homeService.initData();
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
