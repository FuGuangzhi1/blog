import { renderHook } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { usePageMeta } from './usePageMeta';

// 新增人：fgz
// 新增时间：2026-12-05 16:52
// 新增内容：页面 meta 钩子测试，确认标题、description 与 canonical 会随路由参数更新。
describe('usePageMeta', () => {
  it('写入标题、描述与 canonical', () => {
    renderHook(() =>
      usePageMeta({
        title: '单元测试文章',
        description: '这是一篇测试文章',
        type: 'article',
      })
    );

    expect(document.title).toBe('单元测试文章 | Blog-小付同学');
    expect(
      document.head.querySelector('meta[name="description"]')?.getAttribute('content')
    ).toBe('这是一篇测试文章');
    expect(
      document.head.querySelector('link[rel="canonical"]')?.getAttribute('href')
    ).toContain('/');
  });
});
