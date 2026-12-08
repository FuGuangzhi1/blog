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

    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：补齐 TokenResult 必填字段，满足 tsc --noEmit 的严格类型检查。
    const user = saveAuth({
      accessToken: token,
      refreshToken: "",
      expiresIn: 0,
      longExpiresIn: 0,
    });

    expect(user).toMatchObject({ id: "u1", account: "fgz", nickName: "Fu" });
    expect(getAccessToken()).toBe(token);
    expect(getStoredUser()).toMatchObject({ id: "u1" });
    expect(window.localStorage.getItem("token")).toBeNull();
    expect(window.localStorage.getItem("refreshToken")).toBeNull();
  });

  it("clearAuth 同时清理内存令牌与本地用户信息", () => {
    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：补齐 TokenResult 必填字段，满足 tsc --noEmit 的严格类型检查。
    saveAuth({
      accessToken: fakeJwt({ User: JSON.stringify({ ID: "u1" }) }),
      refreshToken: "",
      expiresIn: 0,
      longExpiresIn: 0,
    });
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

  // 新增人：fgz 新增时间：2026-12-07 14:45 新增内容：覆盖标准 sub/unique_name/name claim 解析。
  it("parseUserFromToken 支持标准 JWT claim", () => {
    const token = fakeJwt({ sub: "u4", unique_name: "std", name: "Standard User" });
    expect(parseUserFromToken(token)).toMatchObject({
      id: "u4",
      account: "std",
      nickName: "Standard User",
    });
  });

  it("记住账号为空时删除本地记录", () => {
    setRememberedAccount("fgz");
    expect(getRememberedAccount()).toBe("fgz");
    setRememberedAccount("");
    expect(getRememberedAccount()).toBe("");
  });

  // 新增人：fgz
  // 新增时间：2026-12-07 11:46
  // 新增内容：localStorage 被手工改坏时不应让应用启动崩溃。
  it("getStoredUser 对损坏的用户 JSON 返回 null", () => {
    window.localStorage.setItem("authUser", "{broken");
    expect(getStoredUser()).toBeNull();
  });

  // 新增人：fgz 新增时间：2026-12-07 12:00 新增内容：合法缓存应能正常恢复，避免隐私模式/清缓存后误判。
  it("getStoredUser 对合法 JSON 返回用户信息", () => {
    window.localStorage.setItem(
      "authUser",
      JSON.stringify({ id: "u3", account: "cached", nickName: "缓存用户" })
    );
    expect(getStoredUser()).toMatchObject({ id: "u3", account: "cached" });
  });
});
