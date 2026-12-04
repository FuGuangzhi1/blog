import { beforeEach, describe, expect, it } from 'vitest';
import { getAuthToken, getCurrentUser, setAuthToken } from './auth';

// 新增人：fgz
// 新增时间：2026-12-04 17:45
// 新增内容：构造仅用于解析测试的 JWT（签名不参与前端解析）。
function fakeJwt(payload: Record<string, unknown>): string {
  const encode = (value: Record<string, unknown>): string =>
    btoa(JSON.stringify(value)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
  return `${encode({ alg: 'none', typ: 'JWT' })}.${encode(payload)}.signature`;
}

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

  // 新增人：fgz
  // 新增时间：2026-12-04 17:45
  // 新增内容：覆盖从 JWT User 声明解析当前用户，以及声明损坏时不抛异常。
  it('能从 JWT 的 User 声明解析当前用户', () => {
    setAuthToken(fakeJwt({ User: JSON.stringify({ ID: 'user-1', Account: 'fgz', NickName: 'Fu' }) }));
    expect(getCurrentUser()).toMatchObject({
      id: 'user-1',
      account: 'fgz',
      nickName: 'Fu',
    });
  });

  it('User 声明不是合法 JSON 时返回 null', () => {
    setAuthToken(fakeJwt({ User: '{broken-json' }));
    expect(() => getCurrentUser()).not.toThrow();
    expect(getCurrentUser()).toBeNull();
  });
});
