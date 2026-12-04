import { beforeEach, describe, expect, it } from 'vitest';
import { getAuthToken, setAuthToken } from './auth';

// 新增人：fgz 新增时间：2026-12-04 20:50
// 新增内容：访问令牌内存存储单测，确保不再依赖 localStorage。
describe('auth token', () => {
  beforeEach(() => {
    window.localStorage.clear();
    setAuthToken('');
  });

  it('设置后能读取访问令牌', () => {
    setAuthToken('token-value');
    expect(getAuthToken()).toBe('token-value');
  });

  it('清空后不再返回旧令牌', () => {
    setAuthToken('token-value');
    setAuthToken('');
    expect(getAuthToken()).toBe('');
  });
});
