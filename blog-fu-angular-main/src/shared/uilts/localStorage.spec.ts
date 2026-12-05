import { describe, expect, it } from 'vitest';
import { safeJsonParse } from './localStorage';

// 新增人：fgz
// 新增时间：2026-12-05 16:12
// 新增内容：localStorage 安全解析测试，覆盖合法 JSON、损坏 JSON 与校验器拒绝三种情况。
describe('safeJsonParse', () => {
  it('解析合法 JSON', () => {
    expect(safeJsonParse<{ name: string }>('{"name":"blog"}')).toEqual({ name: 'blog' });
  });

  it('损坏的 JSON 返回 null', () => {
    expect(safeJsonParse('{broken')).toBeNull();
    expect(safeJsonParse('null')).toBeNull();
    expect(safeJsonParse('')).toBeNull();
  });

  it('结构校验失败返回 null', () => {
    const isTabs = (value: unknown): value is Array<{ path: string }> =>
      Array.isArray(value)
      && value.every((item) => typeof (item as { path?: unknown })?.path === 'string');

    expect(safeJsonParse('[{"path":"welcome"}]', isTabs)).toEqual([{ path: 'welcome' }]);
    expect(safeJsonParse('[{"name":"welcome"}]', isTabs)).toBeNull();
  });
});
