import { Injectable } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot, TitleStrategy } from '@angular/router';
import { I18nService } from 'src/shared/i18n/i18n.service';

// 新增人：fgz
// 新增时间：2026-12-07 12:36
// 新增内容：后台页面标题策略。原来所有路由共用 index.html 的静态标题，
//           这里按 URL 前缀生成“页面名 | Blog.Fu”，便于多标签页与浏览器历史识别。
@Injectable({ providedIn: 'root' })
export class AppTitleStrategy extends TitleStrategy {
  // 修改人：fgz 修改时间：2026-12-08 13:30
  // 修改内容：标题改为 i18n key，按当前界面语言生成，避免切换语言后标题仍是中文。
  private static readonly Titles: ReadonlyArray<readonly [string, string]> = [
    ['/home/analytics', 'menu.analytics'],
    ['/home/dataLab', 'menu.dataLab'],
    ['/home/demo', 'menu.demo'],
    ['/home/aiSetting', 'menu.aiSetting'],
    ['/home/userManage', 'menu.userManage'],
    ['/home/permissions', 'menu.permissions'],
    ['/home/role', 'menu.role'],
    ['/home/article', 'menu.article'],
    ['/home/comment', 'menu.comment'],
    ['/home/diary', 'menu.diary'],
    ['/home/recycle', 'menu.recycle'],
    ['/home/dictionaryData', 'menu.dictionaryData'],
    ['/home/log', 'menu.log'],
    ['/home/welcome', 'menu.welcome'],
    ['/home', 'appTitle.admin'],
    ['/index', 'login.loginTab'],
  ];

  public constructor(
    private readonly documentTitle: Title,
    // 修改人：fgz 修改时间：2026-12-08 13:30 修改内容：改为构造函数注入，便于单测直接实例化。
    private readonly i18n: I18nService
  ) {
    super();
  }

  public override updateTitle(snapshot: RouterStateSnapshot): void {
    const path = snapshot.url.split('?')[0];
    const matched = AppTitleStrategy.Titles.find(
      ([prefix]) => path === prefix || path.startsWith(`${prefix}/`)
    );
    const pageTitle = this.i18n.t(matched?.[1] ?? 'appTitle.admin');
    this.documentTitle.setTitle(`${pageTitle} | Blog.Fu`);
  }
}
