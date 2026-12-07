import { beforeEach, describe, expect, it } from "vitest";
import {
  clearAuth,
  getAccessToken,
  getRememberedAccount,
  getStoredUser,
  isTokenUsable,
  parseUserFromToken,
  saveAuth,
  setAccessToken,
  setRememberedAccount,
} from "./authStorage";

// 新增人：fgz
// 新增时间：2026-12-05 17:51
// 新增内容：登录态存储单测，覆盖 JWT 解析、过期判断、记住账号与清理逻辑。

function fakeJwt(payload: Record<string, unknown>): string {
  const encode = (value: Record<string, unknown>): string =>
    btoa(JSON.stringify(value)).replace(/\+/g, "-").replace(/\//g, "_").replace(/=+$/, "");
  return `${encode({ alg: "none", typ: "JWT" })}.${encode(payload)}.signature`;
}

describe("authStorage", () => {
  beforeEach(() => {
    window.localStorage.clear();
    setAccessToken("");
  });

  it("saveAuth 只持久化用户信息，不保存访问/刷新令牌", () => {
    const token = fakeJwt({
      User: JSON.stringify({ ID: "u1", Account: "fgz", NickName: "Fu" }),
    });

    const user = saveAuth({ accessToken: token });

    expect(user).toMatchObject({ id: "u1", account: "fgz", nickName: "Fu" });
    expect(getAccessToken()).toBe(token);
    expect(getStoredUser()).toMatchObject({ id: "u1" });
    expect(window.localStorage.getItem("token")).toBeNull();
    expect(window.localStorage.getItem("refreshToken")).toBeNull();
  });

  it("clearAuth 同时清理内存令牌与本地用户信息", () => {
    saveAuth({ accessToken: fakeJwt({ User: JSON.stringify({ ID: "u1" }) }) });
    setRememberedAccount("fgz");

    clearAuth();

    expect(getAccessToken()).toBe("");
    expect(getStoredUser()).toBeNull();
    expect(getRememberedAccount()).toBe("fgz");
  });

  it("isTokenUsable 正确判断过期与非法 token", () => {
    expect(isTokenUsable(fakeJwt({ exp: Math.floor(Date.now() / 1000) + 60 }))).toBe(true);
    expect(isTokenUsable(fakeJwt({ exp: Math.floor(Date.now() / 1000) - 60 }))).toBe(false);
    expect(isTokenUsable(fakeJwt({}))).toBe(true);
    expect(isTokenUsable("not-a-jwt")).toBe(false);
  });

  it("parseUserFromToken 兼容对象声明与损坏声明", () => {
    const token = fakeJwt({ User: { ID: "u2", Account: "tester", Email: "a@b.com" } });
    expect(parseUserFromToken(token)).toMatchObject({
      id: "u2",
      account: "tester",
      email: "a@b.com",
    });

    expect(parseUserFromToken(fakeJwt({ User: "{broken" }))).toBeNull();
    expect(parseUserFromToken("")).toBeNull();
  });

  it("记住账号为空时删除本地记录", () => {
    setRememberedAccount("fgz");
    expect(getRememberedAccount()).toBe("fgz");
    setRememberedAccount("");
    expect(getRememberedAccount()).toBe("");
  });
});
