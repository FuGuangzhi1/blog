import '@angular/compiler';
import { describe, expect, it, vi } from 'vitest';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot } from '@angular/router';
import { AppTitleStrategy } from './app-title.strategy';

// 新增人：fgz
// 新增时间：2026-12-07 12:56
// 新增内容：页面标题策略单测，确认后台各页面不再共用静态标题。
function snapshot(url: string): RouterStateSnapshot {
  return { url } as RouterStateSnapshot;
}

describe('AppTitleStrategy', () => {
  it('按已知路由生成页面标题', () => {
    const title = { setTitle: vi.fn() } as unknown as Title;
    const strategy = new AppTitleStrategy(title);

    strategy.updateTitle(snapshot('/home/article?page=2'));

    expect(title.setTitle).toHaveBeenCalledWith('文章管理 | Blog.Fu');
  });

  it('未知路由回退到后台管理标题', () => {
    const title = { setTitle: vi.fn() } as unknown as Title;
    const strategy = new AppTitleStrategy(title);

    strategy.updateTitle(snapshot('/home/unknown-page'));

    expect(title.setTitle).toHaveBeenCalledWith('后台管理 | Blog.Fu');
  });

  it('登录页标题独立于后台外壳', () => {
    const title = { setTitle: vi.fn() } as unknown as Title;
    const strategy = new AppTitleStrategy(title);

    strategy.updateTitle(snapshot('/index'));

    expect(title.setTitle).toHaveBeenCalledWith('登录 | Blog.Fu');
  });
});
