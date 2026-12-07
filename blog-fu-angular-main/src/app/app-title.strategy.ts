import { Injectable } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot, TitleStrategy } from '@angular/router';

// 新增人：fgz
// 新增时间：2026-12-07 12:36
// 新增内容：后台页面标题策略。原来所有路由共用 index.html 的静态标题，
//           这里按 URL 前缀生成“页面名 | Blog.Fu”，便于多标签页与浏览器历史识别。
@Injectable({ providedIn: 'root' })
export class AppTitleStrategy extends TitleStrategy {
  private static readonly Titles: ReadonlyArray<readonly [string, string]> = [
    ['/home/analytics', '数据洞察'],
    ['/home/dataLab', '数据实验室'],
    ['/home/demo', '功能演示'],
    ['/home/aiSetting', 'AI 设置'],
    ['/home/userManage', '用户管理'],
    ['/home/permissions', '权限管理'],
    ['/home/role', '角色管理'],
    ['/home/article', '文章管理'],
    ['/home/comment', '评论管理'],
    ['/home/diary', '日记管理'],
    ['/home/recycle', '回收站'],
    ['/home/dictionaryData', '字典管理'],
    ['/home/log', '系统日志'],
    ['/home/welcome', '仪表盘'],
    ['/home', '后台管理'],
    ['/index', '登录'],
  ];

  public constructor(private readonly documentTitle: Title) {
    super();
  }

  public override updateTitle(snapshot: RouterStateSnapshot): void {
    const path = snapshot.url.split('?')[0];
    const matched = AppTitleStrategy.Titles.find(
      ([prefix]) => path === prefix || path.startsWith(`${prefix}/`)
    );
    this.documentTitle.setTitle(`${matched?.[1] ?? '后台管理'} | Blog.Fu`);
  }
}
